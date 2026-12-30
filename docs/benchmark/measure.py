"""Read-only comparison of Windows x64 player processes. No Spotify account data required."""

import argparse
import csv
import ctypes as ct
import os
from collections import defaultdict
import statistics
import time

names = {"stationlite.exe": "station", "chrome.exe": "chrome", "spotify.exe": "desktop"}


def snapshot():
    # Windows x64 SYSTEM_PROCESS_INFORMATION, CPU times in 100 ns units.
    import struct

    buf = ct.create_string_buffer(4 * 1024 * 1024)
    size = ct.c_ulong()
    nt = ct.windll.ntdll.NtQuerySystemInformation
    if nt(5, buf, len(buf), ct.byref(size)) != 0:
        buf = ct.create_string_buffer(size.value + 1048576)
        if nt(5, buf, len(buf), ct.byref(size)) != 0:
            raise RuntimeError("process snapshot")
    pos = 0
    procs = {}
    while True:
        step = struct.unpack_from("I", buf, pos)[0]
        length = struct.unpack_from("H", buf, pos + 56)[0]
        ptr, pid, parent = struct.unpack_from("Q8xQQ", buf, pos + 64)
        if length and not (
            ct.addressof(buf) <= ptr <= ct.addressof(buf) + len(buf) - length
        ):
            raise RuntimeError("Unexpected Windows process record")
        name = ct.wstring_at(ptr, length // 2).lower() if length else ""
        cpu = sum(struct.unpack_from("QQ", buf, pos + 40)) / 1e7
        private = struct.unpack_from("Q", buf, pos + 200)[0]
        procs[pid] = (name, parent, cpu, private)
        if not step:
            break
        pos += step
    return procs


def sample():
    data = defaultdict(dict)
    procs = snapshot()
    for pid, (name, parent, cpu, private) in procs.items():
        key = names.get(name)
        if name == "msedgewebview2.exe":
            for _ in range(12):
                if parent not in procs:
                    break
                n, parent = procs[parent][:2]
                if n == "stationlite.exe":
                    key = "station"
                    break
        if key:
            data[key][pid] = [cpu, private]
    return data


def measure(player, seconds, output, exclude_extensions=False):
    cores = os.cpu_count()
    extensions = {}
    if exclude_extensions:
        import psutil

    def selected():
        current = sample().get(player, {})
        if not exclude_extensions:
            return current
        for pid in list(extensions):
            if pid not in current:
                del extensions[pid]
        for pid in current:
            if pid not in extensions:
                try:
                    extensions[pid] = (
                        "--extension-process" in psutil.Process(pid).cmdline()
                    )
                except psutil.NoSuchProcess:
                    continue
                except psutil.AccessDenied:
                    raise SystemExit("Unable to classify a Chrome process.")
        return {pid: v for pid, v in current.items() if extensions.get(pid) is False}

    prev = selected()
    if not prev:
        raise SystemExit("Player not found. Start it before running this command.")
    with open(output, "x", encoding="utf-8", newline="") as stream:
        writer = csv.writer(stream)
        writer.writerow(["second", "elapsed_s", "cpu_pct", "private_mib", "processes"])
        start = last = time.perf_counter()
        times = []
        sizes = []
        for i in range(1, seconds + 1):
            time.sleep(max(0, start + i - time.perf_counter()))
            current = selected()
            now = time.perf_counter()
            if not current:
                raise SystemExit("Player closed during measurement.")
            cpu = sum(
                max(0, values[0] - prev[pid][0])
                for pid, values in current.items()
                if pid in prev
            )
            mib = sum(values[1] for values in current.values()) / 1048576
            dt = now - last
            times.append(cpu)
            sizes.append(mib)
            writer.writerow(
                [
                    i,
                    round(dt, 5),
                    round(100 * cpu / cores / dt, 5),
                    round(mib, 2),
                    len(current),
                ]
            )
            prev, last = current, now
    print(
        f"CPU {100 * sum(times) / cores / (last - start):.3f}%  "
        f"Private memory {statistics.mean(sizes):.2f} MiB"
    )


if __name__ == "__main__":
    if os.name != "nt" or ct.sizeof(ct.c_void_p) != 8:
        raise SystemExit("Run on Windows with 64-bit Python.")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("player", choices=sorted(names.values()))
    parser.add_argument("output", help="New CSV file")
    parser.add_argument("--seconds", type=int, default=180)
    parser.add_argument(
        "--exclude-extensions",
        action="store_true",
        help="Exclude Chrome processes marked --extension-process (requires psutil).",
    )
    args = parser.parse_args()
    if args.seconds < 1:
        parser.error("--seconds must be positive")
    if args.exclude_extensions and args.player != "chrome":
        parser.error("--exclude-extensions is only supported with chrome")
    measure(args.player, args.seconds, args.output, args.exclude_extensions)

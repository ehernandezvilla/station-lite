const panel = document.querySelector("#consent");
if (panel && location.protocol === "https:" && location.origin === new URL(document.querySelector("link[rel=canonical]").href).origin) setup(panel);

function setup(panel) {
  const id = panel.dataset.id;
  const key = "station.analytics.v1";
  const settings = document.querySelector("#privacy");
  let consent;
  try { consent = localStorage.getItem(key); } catch {}
  settings.hidden = false;
  panel.hidden = consent === "yes" || consent === "no";
  settings.onclick = () => {
    panel.hidden = false;
    panel.querySelector("button").focus();
  };

  function gtag() { window.dataLayer.push(arguments); }
  function start() {
    window.dataLayer ||= [];
    gtag("consent", "default", {
      analytics_storage: "granted", ad_storage: "denied",
      ad_user_data: "denied", ad_personalization: "denied"
    });
    gtag("js", new Date());
    gtag("config", id, {allow_google_signals: false, allow_ad_personalization_signals: false});
    const tag = document.createElement("script");
    tag.async = true;
    tag.src = "https://www.googletagmanager.com/gtag/js?id=" + id;
    document.head.append(tag);
  }
  if (consent === "yes") start();

  panel.querySelectorAll("button").forEach(button => button.onclick = () => {
    const previous = consent;
    consent = button.dataset.choice;
    try { localStorage.setItem(key, consent); } catch {}
    panel.hidden = true;
    if (previous === consent) return;
    if (consent === "yes") start();
    else if (previous === "yes") {
      window["ga-disable-" + id] = true;
      for (const cookie of document.cookie.split(";")) {
        const name = cookie.trim().split("=")[0];
        if (name !== "_ga" && name !== "_ga_" + id.slice(2)) continue;
        for (const domain of ["", "; Domain=" + location.hostname.replace(/^www\./, "")]) {
          document.cookie = name + "=; Max-Age=0; Path=/" + domain;
        }
      }
      location.reload();
    }
  });

  document.addEventListener("click", event => {
    if (consent !== "yes") return;
    const target = event.target.closest("a,.switch button");
    if (!target) return;
    const send = (name, params = {}) => gtag("event", name, params);
    if (target.matches(".switch button")) {
      if (target.getAttribute("aria-pressed") !== "true") send("skin_change", {skin:target.textContent.trim()});
    } else if (target.matches(".languages a")) {
      if (!target.hasAttribute("aria-current")) send("language_change", {target_language:target.lang});
    } else if (target.matches(".actions a")) {
      send(target.matches(".primary") ? "download_installer" : "download_portable");
    } else if (target.hostname === "github.com") send("github_click");
    else if (target.hostname === "www.bakslash.com") send("bakslash_click");
    else if (target.hostname === "ehernandezvilla.dev") send("portfolio_click");
  }, true);
}


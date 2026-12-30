using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;
partial class Station{
 Dictionary<int,long> sample(out long bytes){
  var ids=new List<int>{Process.GetCurrentProcess().Id};
  if(audioView!=null)foreach(var i in audioView.CoreWebView2.Environment.GetProcessInfos())ids.Add(i.ProcessId);
  var cpu=new Dictionary<int,long>();bytes=0;
  foreach(var id in ids)try{using(var p=Process.GetProcessById(id)){cpu[id]=p.TotalProcessorTime.Ticks;bytes+=p.PrivateMemorySize64;}}catch(ArgumentException){}
  return cpu;
 }
 async Task measure(string mode){
  long mem;var before=sample(out mem);
  var watch=Stopwatch.StartNew();await Task.Delay(5000);var after=sample(out mem);
  long sum=0;foreach(var p in after)if(before.ContainsKey(p.Key))sum+=p.Value-before[p.Key];
  Console.WriteLine("{0}: {1} processes; {2} MiB private; {3:F1} ms CPU / {4} ms",mode,after.Count,mem/1048576,sum/10000.0,watch.ElapsedMilliseconds);
 }
 async Task benchmark(){
  try{
   await home();
   await measure("library");
   if(!streaming){Console.WriteLine("requires consent");return;}
   var sw=Stopwatch.StartNew();await local();Console.WriteLine("ready ms "+sw.ElapsedMilliseconds);
   await Task.Delay(3500);
   var d=await api("me/player/devices");
   Console.WriteLine("Connect device registered: "+Array.Exists(rows(d,"devices"),o=>s(o,"id")==pc));
   await measure("audio idle");
  }catch(Exception e){Console.WriteLine(e.GetType().Name+" "+status.Text);}
  finally{Close();}
 }
}

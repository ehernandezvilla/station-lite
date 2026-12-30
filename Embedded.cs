using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

partial class Station {
 WebView2 audioView;
 void releaseView(){
  var v=audioView;audioView=null;pc="";
  if(v!=null)v.Dispose();
 }
 async Task openPlayer(string url,string origin){
  releaseView();
  var options=new CoreWebView2EnvironmentOptions("--autoplay-policy=no-user-gesture-required");
  var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(dir,"WebView"),options);
  if(IsDisposed)return;
  var v=audioView=new WebView2{Width=2,Height=2,TabStop=false};
  Controls.Add(v);v.SendToBack();
  await v.EnsureCoreWebView2Async(env);
  var core=v.CoreWebView2;
  core.IsMuted=false;
  core.Settings.AreDevToolsEnabled=false;
  core.Settings.AreDefaultContextMenusEnabled=false;
  core.Settings.AreHostObjectsAllowed=false;
  core.NewWindowRequested+=(s,e)=>e.Handled=true;
  core.NavigationStarting+=(s,e)=>{if(!e.Uri.StartsWith(origin+"/",StringComparison.Ordinal))e.Cancel=true;};
  core.ProcessFailed+=(s,e)=>{
   if(v==audioView&&(e.ProcessFailedKind==CoreWebView2ProcessFailedKind.BrowserProcessExited||e.ProcessFailedKind==CoreWebView2ProcessFailedKind.RenderProcessExited)){
    pc="";starting.TrySetResult(false);status.Text=T("Reintenta la salida Este PC");
   }
  };
  core.Navigate(url);
 }
}

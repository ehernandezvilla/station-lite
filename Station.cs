using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Net;
using System.Net.Http;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Web;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Threading.Tasks;
using J=System.Collections.Generic.Dictionary<string,object>;

partial class Station : Form {
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"StationLite");
 static string session=Path.Combine(dir,"integrated-session.bin"), theme=Path.Combine(dir,"aurora");
 static HttpClient http=new HttpClient{Timeout=TimeSpan.FromSeconds(50)};
 static JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=8000000};
 static string esc(string s){return Uri.EscapeDataString(s);}
 static string b64(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
 static string random(){byte[] b=new byte[48];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);return b64(b);}
 static object get(object o,string k){var j=o as J;return j!=null&&j.ContainsKey(k)?j[k]:null;}
 static string s(object o,string k){return Convert.ToString(get(o,k));}
 static object[] rows(object o,string k){return get(o,k) as object[]??new object[0];}
 static string artists(object o){return string.Join(", ",Array.ConvertAll(rows(o,"artists"),a=>s(a,"name")));}
 string client,access,refresh,uri="",cover="";
 DateTime expires,retry;
 const string redirect="http://127.0.0.1:8787/callback";
 async Task token(Dictionary<string,string> data){
  data["client_id"]=client;
  using(var r=await http.PostAsync("https://accounts.spotify.com/api/token",new FormUrlEncodedContent(data))){
   if(!r.IsSuccessStatusCode){
    if(r.StatusCode==HttpStatusCode.BadRequest && data["grant_type"]=="refresh_token"){refresh=null;access=null;File.Delete(session);}
    throw new Exception(T("Acceso rechazado · HTTP ")+(int)r.StatusCode);
   }
   var j=json.DeserializeObject(await r.Content.ReadAsStringAsync());
   if(get(j,"scope")!=null){streaming=canStream(s(j,"scope"));followAllowed=s(j,"scope").Split(' ').Contains("user-follow-read");}
   access=s(j,"access_token");expires=DateTime.UtcNow.AddSeconds(Convert.ToInt32(get(j,"expires_in"))-90);
   if(get(j,"refresh_token")!=null){
    refresh=s(j,"refresh_token");
    File.WriteAllBytes(session,ProtectedData.Protect(Encoding.UTF8.GetBytes(refresh),null,DataProtectionScope.CurrentUser));
   }
  }
 }
 const string audioScopes="streaming user-read-private user-read-email";
 static bool canStream(string granted){
  var scopes=granted.Split(' ');
  return audioScopes.Split(' ').All(x=>scopes.Contains(x));
 }
 async Task login(bool audio=false){
  string v=random(),state=random(),challenge;
  using(var h=SHA256.Create())challenge=b64(h.ComputeHash(Encoding.ASCII.GetBytes(v)));
  using(var l=new HttpListener()){
   l.Prefixes.Add("http://127.0.0.1:8787/");
   try{l.Start();}catch(HttpListenerException){throw new Exception(T("Puerto 8787 ocupado o bloqueado."));}
   connect.Text=T("Esperando");status.Text=T("Autoriza Spotify en el navegador…");
   Process.Start("https://accounts.spotify.com/authorize?response_type=code&client_id="+esc(client)+"&redirect_uri="+esc(redirect)+"&code_challenge_method=S256&code_challenge="+challenge+"&state="+state+(audio?"&show_dialog=true":"")+"&scope="+esc((audio?audioScopes+" ":"")+"user-read-playback-state user-modify-playback-state user-library-read user-library-modify playlist-read-private user-follow-read user-read-recently-played"));
   var timeout=Task.Delay(150000);
   while(true){
    var req=l.GetContextAsync();
    if(await Task.WhenAny(req,timeout)==timeout)throw new Exception(T("Autorización vencida."));
    var c=await req;var q=c.Request.QueryString;
    if(c.Request.Url.AbsolutePath!="/callback"||q["state"]!=state){c.Response.StatusCode=400;c.Response.Close();continue;}
    bool success=false;
    try{
    Show();WindowState=FormWindowState.Normal;Activate();
    status.Text=T("Verificando acceso con Spotify…");
    connect.Text=T("Verificando");
    if(q["code"]==null)throw new Exception(T("Autorización cancelada."));
    await token(new Dictionary<string,string>{{"grant_type","authorization_code"},{"code",q["code"]},{"redirect_uri",redirect},{"code_verifier",v}});
    if(audio&&!streaming)throw new Exception(T("Spotify no concedió los permisos de audio."));
    success=true;
    }finally{
     try{
      c.Response.ContentType="text/html; charset=utf-8";
      c.Response.Headers["Cache-Control"]="no-store";
      string result=success?T("Cuenta conectada"):T("No se completó la conexión");
      string detail=success?T("Vuelve a Station Lite. Elige Este PC para activar el audio local."):T("Vuelve a Station Lite para ver el error y reintentar.");
      c.Response.Close(Encoding.UTF8.GetBytes("<!doctype html><meta charset=utf-8><title>Station Lite</title><script>history.replaceState(null,'','/callback')</script><body style='background:#0c1416;color:#94f9c3;font:18px Segoe UI;padding:10%'><strong>STATION LITE</strong><h1>"+result+"</h1><p style='color:white'>"+detail+T("</p>Puedes cerrar esta pestaña.")),false);
     }catch(HttpListenerException){}catch(IOException){}
    }
    return;
   }
  }
 }
 async Task<object> api(string path,string verb="GET",object body=null){
  if(refresh==null)throw new Exception(T("Pulsa Conectar."));
  if(DateTime.UtcNow<retry)throw new Exception(T("Límite de Spotify. Espera un momento."));
  await ensureToken();
  using(var req=new HttpRequestMessage(new HttpMethod(verb),"https://api.spotify.com/v1/"+path)){
   req.Headers.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",access);
   if(body!=null)req.Content=new StringContent(json.Serialize(body),Encoding.UTF8,"application/json");
   using(var r=await http.SendAsync(req)){
    int n=(int)r.StatusCode;
    if(n==401)expires=DateTime.MinValue;
    if((n==403||n==404)&&path.StartsWith("playlists/"))throw new Exception(T("Lista no disponible. Prueba con doble clic."));
    if(n==404&&verb=="GET"&&!path.StartsWith("me/player"))throw new Exception(T("Contenido no disponible."));
    if(n==429)retry=DateTime.UtcNow.Add(r.Headers.RetryAfter==null?TimeSpan.FromMinutes(1):r.Headers.RetryAfter.Delta??TimeSpan.FromMinutes(1));
    if(!r.IsSuccessStatusCode)throw new Exception(n==404?T("Vuelve a activar la salida."):n==403?T("Spotify restringe esta acción (403)."):"Spotify · HTTP "+n);
    return parseApiResult(verb,r.Content==null?null:await r.Content.ReadAsStringAsync());
   }
  }
 }
 static object parseApiResult(string verb,string raw){
  // Playback commands can return a plain-text acknowledgement.
  return verb!="GET"||string.IsNullOrWhiteSpace(raw)?null:json.DeserializeObject(raw);
 }
 bool aura=File.Exists(theme),busy,playing;
 int pos,duration,volume;
 Label title,artist,status,time;
 Button connect,play;
 TextBox search;
 ListBox list;
 PictureBox art;
 Panel seek;
 NotifyIcon tray;
 Timer tick=new Timer{Interval=1000};
 int elapsed;
 List<string> ids=new List<string>();
 Color accent,panel;
 static Color color(string hex){return ColorTranslator.FromHtml("#"+hex);}
 T add<T>(T c,int x,int y,int w,int h,string text="") where T:Control{
  c.SetBounds(x,y,w,h);c.Text=text;c.BackColor=panel;c.ForeColor=accent;Controls.Add(c);return c;
 }
 Button brand;
 void updateBrand(){
  brand.Text=aura?"AURORA":"STATION";
  brand.FlatStyle=FlatStyle.Flat;
  brand.BackColor=panel;brand.ForeColor=accent;
  string hint=(english?"Switch to ":"Cambiar a ")+(aura?"Station (Winamp)":"Aurora");
  brand.AccessibleDescription=hint;
  modeTips.SetToolTip(brand,hint);
 }
 void drawBrand(object sender,PaintEventArgs e){
  int y=brand.Height/2,x=brand.Width-30;
  using(var pen=new Pen(accent,1.6f)){
   for(int i=0;i<4;i++){
    int h=i==1?14:i==2?10:6;
    e.Graphics.DrawLine(pen,16+i*3,y+6,16+i*3,y+6-h);
   }
   e.Graphics.DrawLine(pen,x,y-3,x+12,y-3);
   e.Graphics.DrawLine(pen,x+12,y-3,x+9,y-6);
   e.Graphics.DrawLine(pen,x,y+3,x+12,y+3);
   e.Graphics.DrawLine(pen,x,y+3,x+3,y+6);
  }
 }
 [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
 static extern int DwmSetWindowAttribute(IntPtr hwnd,int attr,ref int value,int size);
 void paintCaption(){
  if(!IsHandleCreated||SystemInformation.HighContrast)return;
  int dark=1,bg=ColorTranslator.ToWin32(BackColor),ink=ColorTranslator.ToWin32(accent);
  int border=ColorTranslator.ToWin32(color(aura?"31474a":"484860"));
  DwmSetWindowAttribute(Handle,20,ref dark,4);
  DwmSetWindowAttribute(Handle,34,ref border,4);
  DwmSetWindowAttribute(Handle,35,ref bg,4);
  DwmSetWindowAttribute(Handle,36,ref ink,4);
 }
 protected override void OnHandleCreated(EventArgs e){
  base.OnHandleCreated(e);
  if(brand!=null)paintCaption();
 }
 void styleButton(Button b){
  b.Tag=null;
  int w=b.Width;
  b.Region=null;
  b.BackColor=panel;b.ForeColor=accent;
  b.FlatStyle=aura?FlatStyle.Flat:FlatStyle.Standard;
  b.FlatAppearance.BorderSize=0;
  b.FlatAppearance.MouseOverBackColor=color("31474a");
  if(!aura){b.BackColor=color("c4c5ce");b.ForeColor=color("171724");}
  else {
   using(var p=new System.Drawing.Drawing2D.GraphicsPath()){
    p.AddArc(0,0,26,30,90,180);p.AddArc(w-26,0,26,30,270,180);p.CloseFigure();b.Region=new Region(p);
   }
  }

 }
 void switchSkin(bool save){
  bool opened=ClientSize.Height>compact;
  int oldY=seek.Top;
  if(save){if(aura)File.Delete(theme);else File.WriteAllText(theme,"1");}
  aura=!aura;
  SuspendLayout();
  try{
   int size=aura?136:68,x=size+20,y=size+56;
   int delta=y-oldY;
   var oldFont=Font;var oldTitle=title.Font;
   Font=new Font(aura?"Segoe UI":"Consolas",9,FontStyle.Bold);
   title.Font=new Font(Font.FontFamily,aura?14:10,FontStyle.Bold);
   oldTitle.Dispose();oldFont.Dispose();
   BackColor=color(aura?"0c1416":"27273b");panel=color(aura?"19272a":"090e10");accent=color(aura?"94f9c3":"66ff57");
   foreach(Control c in Controls){
    if(c==audioView)continue;
    if(c.Top>=oldY)c.Top+=delta;
    if(c is Button)styleButton((Button)c);
    else{c.BackColor=panel;c.ForeColor=accent;}
   }
   art.SetBounds(10,48,size,size);
   title.SetBounds(x,48,410-x,size-44);
   artist.SetBounds(x,y-52,410-x,22);
   time.SetBounds(x,y-30,410-x,22);
   updateBrand();
   compact+=delta;expand(opened);paintCaption();
   if(Visible&&Bottom>Screen.FromControl(this).WorkingArea.Bottom)Top=Math.Max(Screen.FromControl(this).WorkingArea.Top,Screen.FromControl(this).WorkingArea.Bottom-Height);
  }finally{ResumeLayout(true);Invalidate(true);}
 }
 Button button(string t,int x,int y,int w,Action f){
  var b=add(new Button(),x,y,w,30,t);
  styleButton(b);
  b.Click+=(o,e)=>f();return b;
 }
 async void run(Func<Task> f){
  if(busy)return;
  busy=true;
  try{await f();}catch(Exception e){status.Text=e is TaskCanceledException?T("Spotify tardó demasiado. Reintenta."):e is HttpRequestException?T("Error de red al contactar Spotify."):e.Message;
   if(refresh==null&&Visible&&connect.Text!=T("Conectar"))MessageBox.Show(this,status.Text,T("No se pudo conectar"));}
  finally{busy=false;connect.Text=refresh==null?T("Conectar"):T("Salir cuenta");}
 }
 void command(string path,string verb="PUT",object data=null){
  run(async()=>{if(output=="")await local();
   if(output=="")throw new Exception(T("No se pudo iniciar Este PC."));
   string target=output;
   if(path=="/play"&&target==pc&&!playing){
    status.Text=T("Comprobando salida local…");
    bool found=false;
    for(int n=0;n<5;n++){
     var devices=await api("me/player/devices");
     if(Array.Exists(rows(devices,"devices"),d=>s(d,"id")==target&&!Convert.ToBoolean(get(d,"is_restricted")))){found=true;break;}
     await Task.Delay(600);
    }
    if(!found){pc="";throw new Exception(T("Spotify no registró Este PC. Reintenta."));}
   }
   await api("me/player"+path+(path.Contains("?")?"&":"?")+"device_id="+esc(target),verb,data);status.Text=T("Enviado a Spotify");await Task.Delay(path=="/play"?1100:400);await poll();
   if(path=="/play"&&target==pc&&!playing)status.Text=T("Esperando reproducción en Este PC…");});
 }
 static string clock(int ms){return (ms/60000)+":"+(ms/1000%60).ToString("00");}
 void display(){time.Text=clock(pos)+" / "+clock(duration);seek.Invalidate();}
 async void artwork(string url){
  cover=url;var old=art.Image;art.Image=null;if(old!=null)old.Dispose();
  if(!url.StartsWith("https://i.scdn.co/"))return;
  try{using(var stream=new MemoryStream(await http.GetByteArrayAsync(url)))
   using(var img=Image.FromStream(stream))if(url==cover&&!IsDisposed)art.Image=new Bitmap(img);
  }catch(HttpRequestException){}catch(TaskCanceledException){}catch(ArgumentException){}
 }
 string pc="",phone="";
 bool streaming;
 HttpListener server;
 string output {get{return phone!=""?phone:pc;}}
 const string page=@"<!doctype html><meta charset=utf-8><title>Station Lite · Este PC</title>
<style>body{background:#0c1416;color:#94f9c3;font:18px Segoe UI;padding:4px}p{color:white}button{padding:12px;background:#94f9c3;border:0;border-radius:22px}</style>
<p id=msg>Conectando Spotify…</p><button hidden disabled>Activar audio</button>
<script>
const key=location.hash.slice(1);history.replaceState(null,'','/');
const send=(path,data='')=>fetch('/'+path,{method:'POST',headers:{'X-Station':key},body:data}).then(r=>{if(!r.ok)throw Error();return r.text()});
const msg=document.querySelector('p'),btn=document.querySelector('button');
window.onSpotifyWebPlaybackSDKReady=()=>{
 const player=new Spotify.Player({name:'Station Lite · Este PC',getOAuthToken:cb=>send('token').then(cb).catch(()=>msg.textContent='Abre de nuevo Este PC desde Station Lite.'),volume:0.45});
 for(const event of ['initialization_error','authentication_error','account_error','playback_error'])player.addListener(event,e=>{msg.textContent=e.message;send(event=='authentication_error'?'auth':event=='playback_error'?'playerror':'off').catch(()=>{})});
 player.addListener('ready',async e=>{
 await send('ready',e.device_id);
 msg.textContent='Este PC está listo. Puedes minimizar esta ventana mientras escuchas.';
 });
 player.addListener('autoplay_failed',()=>{
 send('activate');msg.textContent='Pulsa el botón para permitir audio.';
 btn.hidden=false;btn.disabled=false;
 btn.onclick=async()=>{await player.activateElement();await player.resume();await send('activated');btn.hidden=true;msg.textContent='Audio activado. Puedes minimizar esta ventana.'};
 });
 player.addListener('not_ready',()=>{send('off');msg.textContent='Equipo desconectado.'});
 window.addEventListener('pagehide',()=>{player.disconnect();fetch('/off',{method:'POST',headers:{'X-Station':key},keepalive:true})});
 const timer=setInterval(()=>send('ping').catch(()=>{clearInterval(timer);player.disconnect();msg.textContent='Station Lite se cerró. Puedes cerrar esta ventana.'}),15000);
 player.connect();
};
</script><script src='https://sdk.scdn.co/spotify-player.js' onerror='document.querySelector(`p`).textContent=`No se pudo cargar Spotify.`'></script>";
 TaskCompletionSource<bool> starting;
 async Task local(){
  phone="";
  if(pc!=""){status.Text=T("Salida · Este PC");return;}
  if(refresh==null)throw new Exception(T("Pulsa Conectar."));
  if(!streaming){status.Text=T("Autoriza el audio en Spotify…");await login(true);}
  if(!streaming)throw new Exception(T("Falta permiso de reproducción."));
  if(server!=null)server.Close();
  var l=new HttpListener();server=l;
  string origin="http://127.0.0.1:18788",key=random();
  l.Prefixes.Add(origin+"/");l.Start();
  status.Text=T("Conectando Este PC…");
  starting=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
  serve(l,origin,key);
  await openPlayer(origin+"/#"+key,origin);
  var ready=starting.Task;
  if(await Task.WhenAny(ready,Task.Delay(45000))!=ready||!await ready){
   if(server==l){server=null;l.Close();}
   releaseView();
   throw new Exception(streaming?T("No se pudo activar Este PC. Reintenta."):T("Spotify rechazó el acceso. Vuelve a autorizar."));
  }
 }
 async void serve(HttpListener l,string origin,string key){
  while(l==server){
   try{
    var c=await l.GetContextAsync();var r=c.Request;var res=c.Response;
    res.Headers["Cache-Control"]="no-store";res.Headers["Referrer-Policy"]="no-referrer";
    res.Headers["X-Frame-Options"]="DENY";
    string path=r.Url.AbsolutePath,answer="";bool? completed=null;
    if(r.HttpMethod=="GET"&&path=="/"){res.ContentType="text/html; charset=utf-8";answer=playerPage();}
    else if(r.HttpMethod!="POST"||r.Headers["Origin"]!=origin||r.Headers["X-Station"]!=key){res.StatusCode=403;}
    else if(path=="/ping"){answer="ok";}
    else if(path=="/activate"&&audioView!=null){
     audioView.SetBounds(10,46,400,166);audioView.BringToFront();status.Text=T("Pulsa Activar audio");
    }else if(path=="/activated"&&audioView!=null){
     audioView.SetBounds(0,0,2,2);audioView.SendToBack();
    }else if(path=="/playerror"){status.Text=T("Spotify no pudo reproducir el audio");}
    else if(path=="/token"){
     try{await ensureToken();answer=access;}catch{res.StatusCode=503;}
    }else if(path=="/ready"&&r.ContentLength64>0&&r.ContentLength64<=128){
     string id=await new StreamReader(r.InputStream).ReadToEndAsync();
     if(System.Text.RegularExpressions.Regex.IsMatch(id,@"^[a-zA-Z0-9_-]+$")&&l==server){
      if(phone==""){pc=id;status.Text=T("Este PC listo");elapsed=10;completed=true;}
     }
    }else if((path=="/off"||path=="/auth")&&l==server){
     if(path=="/auth")streaming=false;
     pc="";completed=false;status.Text=streaming?T("Audio local cerrado"):T("Spotify pide nueva autorización");
    }
    else res.StatusCode=404;
    res.Close(Encoding.UTF8.GetBytes(answer),false);
    if(completed.HasValue&&l==server)starting.TrySetResult(completed.Value);
   }catch(ObjectDisposedException){return;}catch(HttpListenerException){if(l!=server)return;}catch(IOException){}
   catch(Exception e){
    if(e.HResult!=unchecked((int)0x80070006))throw;
    if(l==server){pc="";starting.TrySetResult(false);status.Text=T("Conexión de audio cerrada");}
    return;
   }
  }
 }
 Task renew;
 async Task ensureToken(){
  if(DateTime.UtcNow<expires)return;
  if(renew==null||renew.IsCompleted)renew=token(new Dictionary<string,string>{{"grant_type","refresh_token"},{"refresh_token",refresh}});
  await renew;
 }
 async Task home(){
  expand(true);status.Text=T("Cargando tu biblioteca…");
  resetPages();ids.Clear();list.Items.Clear();
  foreach(var path in new[]{"me/tracks?limit=10","me/playlists?limit=10"}){
   try{
    var j=await api(path);
    foreach(var row in rows(j,"items")){
     var t=get(row,"track")??get(row,"item")??row;
     string id=s(t,"uri");if(id=="")continue;
     ids.Add(id);list.Items.Add((id.StartsWith("spotify:playlist:")?T("Lista · "):"♥  ")+s(t,"name")+"  "+artists(t));
    }
   }catch(Exception e){list.Items.Add((path.Contains("tracks")?T("Favoritos · "):T("Listas · "))+e.Message);ids.Add("");}
  }
  if(ids.Count==0)list.Items.Add(T("Sin favoritos ni listas. Busca una canción."));
  await poll();
  if(output=="")artist.Text=ids.Count(i=>i.StartsWith("spotify:track:"))+T(" canciones · ")+ids.Count(i=>i.StartsWith("spotify:playlist:"))+" playlists";
 }
 async Task poll(){
  elapsed=0;
  if(output==""){render(null);return;}
  var j=await api("me/player?additional_types=track,episode");
  render(s(get(j,"device"),"id")==output?j:null);
 }
 async Task devices(){
  var d=await api("me/player/devices");
  resetPages();ids.Clear();list.Items.Clear();
  foreach(var row in rows(d,"devices")){
   if(s(row,"id")==""||Convert.ToBoolean(get(row,"is_restricted"))||s(row,"type")!="Smartphone")continue;
   ids.Add("device:"+s(row,"id"));list.Items.Add(T("Móvil · ")+s(row,"name"));
  }
  expand(true);status.Text=ids.Count>0?T("Doble clic para elegir celular"):T("Sin móviles disponibles");
 }
 void render(object j){
  var item=get(j,"item");var device=get(j,"device");
  uri=s(item,"uri");playing=Convert.ToBoolean(get(j,"is_playing"));
  pos=Convert.ToInt32(get(j,"progress_ms"));duration=Convert.ToInt32(get(item,"duration_ms"));
  volume=Convert.ToInt32(get(device,"volume_percent"));
  title.Text=item==null?T("Cuenta conectada"):s(item,"name");
  artist.Text=item==null?T("Elige música de tu biblioteca"):artists(item)+"  "+s(get(item,"show"),"name");
  shuffle=Convert.ToBoolean(get(j,"shuffle_state"));
  repeat=s(j,"repeat_state");
  if(repeat!="track"&&repeat!="context")repeat="off";
  refreshModes();
  status.Text=device==null?(output==""?T("Este PC · doble clic para escuchar"):phone==""?T("Este PC listo · elige música"):T("Móvil listo · elige música")):s(device,"name")+"   /   VOL "+volume+"%";
  play.Text=playing?"II":"▶";display();
  var images=rows(get(item,"album")??item,"images");
  string url=images.Length==0?"":s(images[Math.Min(1,images.Length-1)],"url");
  albumUrl=url;
  updateVisualizer();
 }
 bool shuffle;
 string repeat="off";
 Button mixButton,loopButton,libraryButton;
 readonly ToolTip modeTips=new ToolTip();
 void markMode(Button b,bool on,string hint){
  if(!object.Equals(b.Tag,on)){
   if(on){
    b.FlatStyle=FlatStyle.Flat;
    b.BackColor=accent;b.ForeColor=panel;
    b.FlatAppearance.MouseOverBackColor=ControlPaint.Light(accent);
    b.FlatAppearance.MouseDownBackColor=ControlPaint.Dark(accent,.1f);
   }else{
    styleButton(b);
    b.FlatAppearance.MouseDownBackColor=Color.Empty;
   }
   b.Tag=on;
  }
  if(b.AccessibleDescription!=hint){b.AccessibleDescription=hint;modeTips.SetToolTip(b,hint);}
 }
 void refreshModes(){
  loopButton.Text=repeat=="track"?"Loop 1":"Loop";
  markMode(mixButton,shuffle,english?(shuffle?"Shuffle on":"Shuffle off"):(shuffle?"Aleatorio activado":"Aleatorio desactivado"));
  markMode(loopButton,repeat!="off",english?(repeat=="track"?"Repeat one":repeat=="context"?"Repeat all":"Repeat off"):(repeat=="track"?"Repetir canción":repeat=="context"?"Repetir todo":"Repetición desactivada"));
  bool open=ClientSize.Height>compact;
  markMode(libraryButton,open,english?(open?"Close library":"Open library"):(open?"Cerrar biblioteca":"Abrir biblioteca"));
 }
 void drawMode(object sender,PaintEventArgs e){
  var b=(Button)sender;
  if(object.Equals(b.Tag,true)){
   using(var brush=new SolidBrush(panel))e.Graphics.FillRectangle(brush,b.Width/2-7,b.Height-6,14,2);
  }
 }
 static string[] playbackTracks(List<string> items,int start){
  if(!items[start].StartsWith("spotify:track:"))return new[]{items[start]};
  return items.Skip(start).Where(id=>id.StartsWith("spotify:track:")).ToArray();
 }
 void activate(bool queue){
  if(list.SelectedIndex<0||list.SelectedIndex>=ids.Count)return;
  string id=ids[list.SelectedIndex];
  if(id=="")return;
  if(id.StartsWith("device:")){if(!queue&&!busy){phone=id.Substring(7);run(home);}}
  else if(id.StartsWith("spotify:playlist:")){if(!queue)command("/play","PUT",new{context_uri=id});}
  else if(id.StartsWith("spotify:artist:")||id.StartsWith("spotify:album:")||id.StartsWith("spotify:show:")||id.StartsWith("spotify:audiobook:")||id.StartsWith("spotify:chapter:")){
   if(!queue)openSelected();
  }
  else if(queue)command("/queue?uri="+esc(id),"POST");
  else if(contextUri!=""&&id.StartsWith("spotify:track:"))command("/play","PUT",new{context_uri=contextUri,offset=new{uri=id}});
  else command("/play","PUT",new{uris=playbackTracks(ids,list.SelectedIndex)});
 }
 Button favorite;
 void drawHeart(object sender,PaintEventArgs e){
  var g=e.Graphics;
  var state=g.Save();
  g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
  g.TranslateTransform(favorite.ClientSize.Width/2f,favorite.ClientSize.Height/2f);
  float scale=0.8f*Math.Min(favorite.ClientSize.Width/38f,favorite.ClientSize.Height/30f);
  g.ScaleTransform(scale,scale);
  using(var path=new System.Drawing.Drawing2D.GraphicsPath())
  using(var fill=new SolidBrush(aura?Color.FromArgb(255,70,85):Color.FromArgb(202,15,44))){
   path.AddBezier(0,-4,-3,-10,-10,-8,-10,-2.5f);
   path.AddBezier(-10,-2.5f,-10,1,-6,4,0,9);
   path.AddBezier(0,9,6,4,10,1,10,-2.5f);
   path.AddBezier(10,-2.5f,10,-8,3,-10,0,-4);
   g.FillPath(fill,path);
  }
  g.Restore(state);
 }
 void like(){
  if(!uri.StartsWith("spotify:track:"))return;
  run(async()=>{
   string q="?uris="+esc(uri);
   bool liked=(bool)((object[])await api("me/library/contains"+q))[0];
   await api("me/library"+q,liked?"DELETE":"PUT");status.Text=liked?T("Quitado de favoritos"):T("Guardado en favoritos");
  });
 }
 int compact;
 void expand(bool open){ClientSize=new Size(420,compact+(open?212:0));refreshModes();}
 void restore(){Show();WindowState=FormWindowState.Normal;Activate();if(refresh!=null&&output!="")run(poll);}
 Station(bool test,bool second){
  if(test)aura=second;
  if(!test){Directory.CreateDirectory(dir);english=File.Exists(languagePath)&&File.ReadAllText(languagePath).Trim()=="en";}
  string config=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"client.local");
  string local=Path.Combine(dir,"client.local");
  if(!File.Exists(config))config=local;
  client=File.Exists(config)?File.ReadAllText(config).Trim():"";
  if(!test&&!System.Text.RegularExpressions.Regex.IsMatch(client,"^[a-zA-Z0-9]{32}$")){
   using(var setup=new Form{Text=T("Station Lite · Configurar Spotify"),ClientSize=new Size(430,160),StartPosition=FormStartPosition.CenterScreen}){
    var input=new TextBox{Left=12,Top=78,Width=405,MaxLength=32};
    var ok=new Button{Text=T("Guardar"),Left=320,Top=114,Width=96,DialogResult=DialogResult.OK,Enabled=false};
    input.TextChanged+=(a,b)=>ok.Enabled=System.Text.RegularExpressions.Regex.IsMatch(input.Text,"^[a-zA-Z0-9]{32}$");
    setup.Controls.AddRange(new Control[]{new Label{Left=12,Top=12,Width=405,Height=62,Text=T("Registra esta redirección en Spotify Dashboard:\r\n")+redirect+T("\r\nPega el Client ID público de tu app. Nunca el Client Secret.")},input,ok});
    if(setup.ShowDialog()!=DialogResult.OK)Environment.Exit(0);
    client=input.Text;File.WriteAllText(local,client);
   }
  }
  if(!test&&File.Exists(session))try{refresh=Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(session),null,DataProtectionScope.CurrentUser));}catch(CryptographicException){}
  Text="Station Lite";using(var b=new Bitmap(32,32)){
   using(var g=Graphics.FromImage(b)){
    g.Clear(color("0c1416"));
    using(var brush=new SolidBrush(color("94f9c3")))
     for(int i=0;i<4;i++)g.FillRectangle(brush,5+i*6, new[]{13,5,10,16}[i],4,new[]{14,22,17,11}[i]);
   }
   Icon=Icon.FromHandle(b.GetHicon());
  }FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;
  Font=new Font(aura?"Segoe UI":"Consolas",9,FontStyle.Bold);
  BackColor=color(aura?"0c1416":"27273b");panel=color(aura?"19272a":"090e10");accent=color(aura?"94f9c3":"66ff57");
  brand=button("",10,9,150,()=>switchSkin(!test));
  brand.Cursor=Cursors.Hand;brand.Paint+=drawBrand;updateBrand();
  language=button(english?"ES":"EN",165,9,50,()=>changeLanguage(!test));
  language.AccessibleName=english?"Cambiar a español":"Switch to English";
  connect=button(refresh==null?T("Conectar"):T("Salir cuenta"),220,9,114,()=>{
   if(busy)return;if(refresh==null)run(async()=>{
    await login(true);
    connect.Text=T("Conectado");await home();});
   else if(MessageBox.Show(T("¿Cerrar la sesión local?"),"Spotify",MessageBoxButtons.YesNo)==DialogResult.Yes){File.Delete(session);reload=true;Close();}
  });
  button(T("Ocultar"),339,9,71,Hide);
  int size=aura?136:68,x=size+20,y=size+56;
  art=add(new PictureBox{SizeMode=PictureBoxSizeMode.Zoom},10,48,size,size);
  art.Paint+=drawLevels;
  art.Click+=(o,e)=>{
   if(pc==""||phone!=""){status.Text=T("Las ondas requieren Este PC.");return;}
   waves=!waves;updateVisualizer();
  };
  VisibleChanged+=(o,e)=>{if(waves)updateVisualizer();};
  FormClosed+=(o,e)=>{stopLevels();if(levelsTimer!=null)levelsTimer.Dispose();};
  title=add(new Label{AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft},x,48,410-x,size-44,"Spotify Connect");
  title.Font=new Font(Font.FontFamily,aura?14:10,FontStyle.Bold);
  artist=add(new Label{AutoEllipsis=true},x,y-52,410-x,22,T("Control remoto"));
  time=add(new Label(),x,y-30,410-x,22,"0:00 / 0:00");
  seek=add(new Panel(),10,y,400,10);
  seek.Paint+=(o,e)=>{using(var brush=new SolidBrush(accent))e.Graphics.FillRectangle(brush,0,0,(int)(400.0*pos/Math.Max(1,duration)),10);};
  seek.MouseDown+=(o,e)=>command("/seek?position_ms="+(long)duration*e.X/400);
  y+=17;
  button("|◀",10,y,50,()=>command("/previous","POST"));
  play=button("▶",64,y,60,()=>{command(playing?"/pause":"/play");});
  button("▶|",128,y,50,()=>command("/next","POST"));
  mixButton=button("Mix",182,y,42,()=>command("/shuffle?state="+(shuffle?"false":"true")));
  loopButton=button("Loop",228,y,56,()=>command("/repeat?state="+(repeat=="off"?"context":repeat=="context"?"track":"off")));
  favorite=button("",288,y,38,like);
  favorite.AccessibleName=T("Favoritos");
  favorite.Paint+=drawHeart;
  button("−",330,y,38,()=>command("/volume?volume_percent="+Math.Max(0,volume-5)));
  button("+",372,y,38,()=>command("/volume?volume_percent="+Math.Min(100,volume+5)));
  y+=36;
  status=add(new Label{TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true},10,y,306,30,T("Conecta tu cuenta de Spotify"));
  libraryButton=button(T("Biblioteca"),320,y,90,()=>{if(ClientSize.Height==compact)run(home);else expand(false);});
  foreach(var b in new[]{mixButton,loopButton,libraryButton})b.Paint+=drawMode;
  Disposed+=(o,e)=>modeTips.Dispose();
  compact=y+40;y=compact;
  libraryControls(y);y+=35;
  list=add(new ListBox{IntegralHeight=false},10,y+36,400,130);
  list.DoubleClick+=(o,e)=>activate(false);
  list.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter)activate(false);};
  expand(false);
  paintCaption();
  if(test)return;
  var menu=new ContextMenuStrip();
  menu.Items.Add(T("Mostrar"),null,(o,e)=>restore());
  menu.Items.Add(T("Pausar"),null,(o,e)=>command("/pause"));
  menu.Items.Add(T("Reanudar"),null,(o,e)=>command("/play"));
  menu.Items.Add(T("Siguiente"),null,(o,e)=>command("/next","POST"));
  Text=T("Station Lite · Integrado");
  menu.Items.Add(T("Cerrar audio del PC"),null,(o,e)=>{
   if(busy||audioView==null)return;
   var previous=server;server=null;releaseView();if(previous!=null)previous.Close();
   status.Text=T("Audio local cerrado");
  });
  menu.Items.Add(T("Salir"),null,(o,e)=>Close());
  tray=new NotifyIcon{Icon=Icon,Text=Text,Visible=true,ContextMenuStrip=menu};
  tray.DoubleClick+=(o,e)=>restore();
  Resize+=(o,e)=>{if(WindowState==FormWindowState.Minimized)Hide();};
  FormClosed+=(o,e)=>tray.Dispose();
  VisibleChanged+=(o,e)=>tick.Enabled=Visible;
  FormClosed+=(o,e)=>{tick.Dispose();
   releaseView();
   var old=server;server=null;if(old!=null)old.Close();};
  tick.Tick+=(o,e)=>{if(playing){pos=Math.Min(duration,pos+1000);display();}if(output!=""&&++elapsed>= (playing?7:8)&&refresh!=null&&!busy&&DateTime.UtcNow>=retry)run(poll);};
#if BENCH
  Opacity=0;ShowInTaskbar=false;Shown+=async(o,e)=>await benchmark();
#else
  Shown+=(o,e)=>{if(refresh!=null){status.Text=T("Restaurando sesión…");run(home);}};
#endif
 }
 bool reload;
 [STAThread] static void Main(string[] args){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  ServicePointManager.Expect100Continue=false;
  // Optional per-user setting for networks with unreachable IPv6 routes.
  if(File.Exists(Path.Combine(dir,"ipv4.local"))){
   foreach(var host in new[]{"accounts.spotify.com","api.spotify.com","i.scdn.co"}){
    ServicePointManager.FindServicePoint(new Uri("https://"+host+"/")).BindIPEndPointDelegate=(point,remote,count)=>{
     if(remote.AddressFamily==System.Net.Sockets.AddressFamily.InterNetworkV6)throw new NotSupportedException();
     return null;
    };
   }
  }
  Application.EnableVisualStyles();
  bool test=args.Length>0&&args[0]=="--test";
  bool first;
  const string instance=@"Local\StationLite.Integrated";
  using(var signal=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,test?null:instance,out first)){
   if(!test&&!first){signal.Set();return;}
   while(true)
  using(var f=new Station(test,args.Length>1)){
   if(test){
    if(parseApiResult("PUT","abc_123")!=null)Environment.Exit(22);
    f.testLibrary();
    var tracks=new List<string>{"spotify:track:a","spotify:track:b","","spotify:playlist:p","spotify:track:c"};
    if(!playbackTracks(tracks,1).SequenceEqual(new[]{"spotify:track:b","spotify:track:c"}))Environment.Exit(24);
    if(!playbackTracks(tracks,4).SequenceEqual(new[]{"spotify:track:c"}))Environment.Exit(25);
    if(!Convert.ToBoolean(get(parseApiResult("GET","{\"shuffle_state\":true}"),"shuffle_state")))Environment.Exit(23);
    if(canStream("streaming")||canStream("streaming user-read-private")||!canStream("user-read-email streaming user-read-private"))Environment.Exit(8);
    f.render(json.DeserializeObject(@"{""is_playing"":true,""item"":{""name"":""Demo"",""duration_ms"":90000,""artists"":[{""name"":""Test""}]},""progress_ms"":42000,""device"":{""volume_percent"":55}}"));
    if(f.title.Text!="Demo"||f.volume!=55||!f.playing||f.time.Text!="0:42 / 1:30")Environment.Exit(2);
    f.render(new J{{"shuffle_state",true},{"repeat_state","context"}});
    if(f.mixButton.BackColor!=f.accent||f.loopButton.BackColor!=f.accent||f.loopButton.Text!="Loop")Environment.Exit(32);
    f.render(new J{{"shuffle_state",false},{"repeat_state","track"}});
    if(f.mixButton.BackColor==f.accent||f.loopButton.Text!="Loop 1")Environment.Exit(33);
    f.render(null);
    if(f.loopButton.BackColor==f.accent||f.loopButton.Text!="Loop")Environment.Exit(34);
    if(f.playing||f.duration!=0)Environment.Exit(3);
    if(!f.status.Text.StartsWith(f.T("Este PC")))Environment.Exit(4);
    f.pc="desktop";if(f.output!="desktop")Environment.Exit(5);
    f.phone="mobile";if(f.output!="mobile")Environment.Exit(6);
    f.phone="";if(f.output!="desktop")Environment.Exit(7);
    f.changeLanguage(false);if(f.connect.Text!="Connect"||f.language.Text!="ES")Environment.Exit(20);
    f.expand(true);
    if(f.libraryButton.BackColor!=f.accent)Environment.Exit(35);
    f.list.Items.Add("sample");f.list.SelectedIndex=0;int startHeight=f.Height;
    for(int i=0;i<8;i++){f.switchSkin(false);if(f.list.SelectedIndex!=0||f.output!="desktop"||f.list.Bottom>f.ClientSize.Height||f.seek.Top!=f.art.Bottom+8)Environment.Exit(11);}
    f.changeLanguage(false);if(f.connect.Text!="Conectar"||f.list.SelectedIndex!=0)Environment.Exit(21);
    if(f.Height!=startHeight||f.reload)Environment.Exit(12);
    using(var bmp=new Bitmap(f.Width,f.Height))f.DrawToBitmap(bmp,f.ClientRectangle);return;}
   using(var wake=new Timer{Interval=500}){
    wake.Tick+=(o,e)=>{if(signal.WaitOne(0))f.restore();};
    wake.Start();Application.Run(f);
   }
   if(!f.reload)return;
  }
  }
 }
}

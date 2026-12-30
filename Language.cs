using System;
using System.IO;
using System.Windows.Forms;

partial class Station {
 bool english;
 Button language;
 static string languagePath {get{return Path.Combine(dir,"language.local");}}
 static readonly string[][] labels={
  new[]{"Acceso rechazado · HTTP ","Access denied · HTTP "},
  new[]{"Puerto 8787 ocupado o bloqueado.","Port 8787 is busy or blocked."},
  new[]{"Esperando","Waiting"},
  new[]{"Autoriza Spotify en el navegador…","Authorize Spotify in your browser…"},
  new[]{"Autorización vencida.","Authorization timed out."},
  new[]{"Verificando acceso con Spotify…","Verifying access with Spotify…"},
  new[]{"Verificando","Verifying"},
  new[]{"Autorización cancelada.","Authorization cancelled."},
  new[]{"Spotify no concedió los permisos de audio.","Spotify did not grant playback access."},
  new[]{"Cuenta conectada","Account connected"},
  new[]{"No se completó la conexión","Connection failed"},
  new[]{"Vuelve a Station Lite. Elige Este PC para activar el audio local.","Return to Station Lite. Select This PC to enable local audio."},
  new[]{"Vuelve a Station Lite para ver el error y reintentar.","Return to Station Lite to see the error and try again."},
  new[]{"</p>Puedes cerrar esta pestaña.","</p>You can close this tab."},
  new[]{"Pulsa Conectar.","Click Connect."},
  new[]{"Límite de Spotify. Espera un momento.","Spotify rate limit. Try again shortly."},
  new[]{"Vuelve a activar la salida.","Reconnect the output device."},
  new[]{"Spotify restringe esta acción (403).","Spotify restricted this action (403)."},
  new[]{"Spotify tardó demasiado. Reintenta.","Spotify timed out. Try again."},
  new[]{"Error de red al contactar Spotify.","Network error connecting to Spotify."},
  new[]{"Conectar","Connect"},
  new[]{"No se pudo conectar","Connection failed"},
  new[]{"Salir cuenta","Sign out"},
  new[]{"No se pudo iniciar Este PC.","Could not start This PC."},
  new[]{"Comprobando salida local…","Checking local audio…"},
  new[]{"Spotify no registró Este PC. Reintenta.","This PC is unavailable. Try again."},
  new[]{"Enviado a Spotify","Sent to Spotify"},
  new[]{"Esperando reproducción en Este PC…","Waiting for playback on This PC…"},
  new[]{"Salida · Este PC","Output · This PC"},
  new[]{"Autoriza el audio en Spotify…","Authorize playback on Spotify…"},
  new[]{"Falta permiso de reproducción.","Playback permission required."},
  new[]{"Conectando Este PC…","Connecting This PC…"},
  new[]{"No se pudo activar Este PC. Reintenta.","Could not activate This PC. Try again."},
  new[]{"Spotify rechazó el acceso. Vuelve a autorizar.","Access denied. Authorize Spotify again."},
  new[]{"Pulsa Activar audio","Click Enable audio"},
  new[]{"Spotify no pudo reproducir el audio","Spotify could not play audio"},
  new[]{"Este PC listo","This PC is ready"},
  new[]{"Audio local cerrado","Local audio closed"},
  new[]{"Spotify pide nueva autorización","Authorize Spotify again"},
  new[]{"Conexión de audio cerrada","Audio connection closed"},
  new[]{"Cargando tu biblioteca…","Loading your library…"},
  new[]{"Lista · ","Playlist · "},
  new[]{"Favoritos · ","Liked songs · "},
  new[]{"Listas · ","Playlists · "},
  new[]{"Sin favoritos ni listas. Busca una canción.","No liked songs or playlists. Search for a song."},
  new[]{" canciones · "," songs · "},
  new[]{"Móvil · ","Phone · "},
  new[]{"Doble clic para elegir celular","Double-click to select a phone"},
  new[]{"Sin móviles disponibles","No phones available"},
  new[]{"Elige música de tu biblioteca","Choose music from your library"},
  new[]{"Este PC · doble clic para escuchar","This PC · double-click to play"},
  new[]{"Este PC listo · elige música","This PC ready · choose music"},
  new[]{"Móvil listo · elige música","Phone ready · choose music"},
  new[]{" resultados · doble clic para activar"," results · double-click to play"},
  new[]{"Quitado de favoritos","Removed from liked songs"},
  new[]{"Guardado en favoritos","Saved to liked songs"},
  new[]{"Station Lite · Configurar Spotify","Station Lite · Spotify setup"},
  new[]{"Guardar","Save"},
  new[]{"Registra esta redirección en Spotify Dashboard:\r\n","Register this redirect in Spotify Dashboard:\r\n"},
  new[]{"\r\nPega el Client ID público de tu app. Nunca el Client Secret.","\r\nPaste your public Client ID. Never enter the Client Secret."},
  new[]{"Conectado","Connected"},
  new[]{"¿Cerrar la sesión local?","Sign out on this computer?"},
  new[]{"Ocultar","Hide"},
  new[]{"Control remoto","Remote control"},
  new[]{"Conecta tu cuenta de Spotify","Connect your Spotify account"},
  new[]{"Biblioteca","Library"},
  new[]{"Lista no disponible. Prueba con doble clic.","Playlist unavailable. Try double-clicking."},
  new[]{"Contenido no disponible.","Content unavailable."},
  new[]{"Las ondas requieren Este PC.","Levels require This PC."},
  new[]{"Medidor de audio no disponible.","Audio meter unavailable."},
  new[]{"Inicio","Home"},new[]{"Artistas","Artists"},new[]{"Álbumes","Albums"},
  new[]{"Pódcasts","Podcasts"},new[]{"Episodios","Episodes"},new[]{"Audiolibros","Audiobooks"},
  new[]{"Canciones","Songs"},new[]{"Abrir","Open"},new[]{"Más","More"},
  new[]{"Sin resultados","No results"},new[]{"Falta permiso para leer artistas.","Missing artist permission."},
  new[]{"No se pudo abrir Spotify.","Could not open Spotify."},
  new[]{"Buscar","Search"},
  new[]{"+ Cola","+ Queue"},
  new[]{"Listas","Lists"},
  new[]{"Favoritos","Liked"},
  new[]{"Recientes","Recent"},
  new[]{"Cola","Queue"},
  new[]{"Este PC","This PC"},
  new[]{"Móvil","Phone"},
  new[]{"Mostrar","Show"},
  new[]{"Pausar","Pause"},
  new[]{"Reanudar","Resume"},
  new[]{"Siguiente","Next"},
  new[]{"Station Lite · Integrado","Station Lite · Integrated"},
  new[]{"Cerrar audio del PC","Close local audio"},
  new[]{"Salir","Exit"},
  new[]{"Restaurando sesión…","Restoring session…"},
  new[]{"Reintenta la salida Este PC","Reconnect This PC"},
 };
 string T(string text){
  foreach(var row in labels)if(text==row[0]||text==row[1])return row[english?1:0];
  return text;
 }
 void changeLanguage(bool persist){
  if(persist)File.WriteAllText(languagePath,english?"es":"en");
  english=!english;translateSelectors();
  updateBrand();
  favorite.AccessibleName=T("Favoritos");
  refreshModes();
  language.Text=english?"ES":"EN";
  language.AccessibleName=english?"Cambiar a español":"Switch to English";
  Text=T(Text);
  foreach(Control item in Controls)
   if(item is Button||item==status||((item==title||item==artist)&&uri==""))item.Text=T(item.Text);
  if(tray!=null)foreach(ToolStripItem item in tray.ContextMenuStrip.Items)item.Text=T(item.Text);
  int index=list.SelectedIndex,top=list.TopIndex;
  list.BeginUpdate();
  try{
   for(int i=0;i<list.Items.Count;i++){
    string text=list.Items[i].ToString();
    string translated=T(text);
    foreach(var key in new[]{"Lista · ","Móvil · ","Listas · ","Favoritos · "}){
     string old=english?key:Array.Find(labels,a=>a[0]==key)[1];
     if(text.StartsWith(old,StringComparison.Ordinal))translated=T(key)+text.Substring(old.Length);
    }
    if(text!=translated)list.Items[i]=translated;
   }
   if(list.Items.Count>0){list.SelectedIndex=index;list.TopIndex=top;}
  }finally{list.EndUpdate();}
  if(uri=="")artist.Text=artist.Text.Replace(english?" canciones · ":" songs · ",T(" canciones · "));
  status.Text=status.Text.Replace(english?" resultados · doble clic para activar":" results · double-click to play",T(" resultados · doble clic para activar"));
 }
 string playerPage(){
  if(!english)return page;
  return page.Replace("Station Lite · Este PC","Station Lite · This PC")
   .Replace("Conectando Spotify…","Connecting to Spotify…")
   .Replace("Activar audio","Enable audio")
   .Replace("Abre de nuevo Este PC desde Station Lite.","Reopen This PC from Station Lite.")
   .Replace("Este PC está listo. Puedes minimizar esta ventana mientras escuchas.","This PC is ready.")
   .Replace("Pulsa el botón para permitir audio.","Click the button to enable audio.")
   .Replace("Audio activado. Puedes minimizar esta ventana.","Audio enabled.")
   .Replace("Equipo desconectado.","Device disconnected.")
   .Replace("Station Lite se cerró. Puedes cerrar esta ventana.","Station Lite closed.")
   .Replace("No se pudo cargar Spotify.","Could not load Spotify.");
 }
}

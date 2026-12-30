using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

partial class Station {
 static readonly string[] categories={"Inicio","Favoritos","Listas","Artistas","Álbumes","Pódcasts","Episodios","Audiolibros","Recientes","Cola"};
 static readonly string[] paths={"","me/tracks?limit=50","me/playlists?limit=50","me/following?type=artist&limit=50","me/albums?limit=50","me/shows?limit=50","me/episodes?limit=50","me/audiobooks?limit=50","me/player/recently-played?limit=50","me/player/queue"};
 static readonly string[] types={"track","artist","album","playlist","show","episode","audiobook"};
 static readonly string[] searchNames={"Canciones","Artistas","Álbumes","Listas","Pódcasts","Episodios","Audiolibros"};
 ComboBox category,kind;
 Button back,more;
 bool followAllowed;
 int currentCategory;
 string nextPage="",pageKey="",contextUri="";
 class View {
  public string next,key,context;
  public List<string> ids;
  public object[] names;
  public int index,top,category;
 }
 readonly List<View> history=new List<View>();
 void resetPages(){
  history.Clear();nextPage=pageKey=contextUri="";
  category.SelectedIndex=currentCategory=0;navigation();
 }
 void navigation(){
  more.Enabled=nextPage!="";
  back.Enabled=history.Count>0;
 }
 void remember(){
  if(history.Count>=6)history.RemoveAt(0);
  history.Add(new View{next=nextPage,key=pageKey,context=contextUri,ids=ids,names=list.Items.Cast<object>().ToArray(),
   index=list.SelectedIndex,top=list.TopIndex,category=category.SelectedIndex});
  ids=new List<string>();
 }
 void previousView(){
  if(busy||history.Count==0)return;
  var v=history.Last();history.RemoveAt(history.Count-1);
  ids=v.ids;nextPage=v.next;pageKey=v.key;contextUri=v.context;category.SelectedIndex=currentCategory=v.category;
  list.BeginUpdate();
  try{list.Items.Clear();list.Items.AddRange(v.names);list.SelectedIndex=v.index;if(v.names.Length>0)list.TopIndex=v.top;}
  finally{list.EndUpdate();}
  navigation();status.Text=ids.Count+T(" resultados · doble clic para activar");
 }
 ComboBox selector(int x,int y,int width){
  return add(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,DropDownWidth=155},x,y+4,width,26);
 }
 void translateSelectors(){
  foreach(var box in new[]{category,kind}){
   int index=box.SelectedIndex;
   box.Items.Clear();foreach(string name in box==category?categories:searchNames)box.Items.Add(T(name));
   box.SelectedIndex=Math.Max(0,index);
  }
 }
 void libraryControls(int y){
  kind=selector(10,y,108);
  search=add(new TextBox(),122,y+4,129,25);
  Action find=()=>{
   if(search.Text.Trim()=="")return;
   string type=types[kind.SelectedIndex];
   browse("search?type="+type+"&limit=10&q="+esc(search.Text.Trim()),type+"s");
  };
  search.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;find();}};
  button(T("Buscar"),255,y,73,find);button(T("+ Cola"),332,y,78,()=>activate(true));
  y+=35;
  category=selector(10,y,113);translateSelectors();
  category.SelectionChangeCommitted+=(o,e)=>{
   int i=category.SelectedIndex;
   if(busy){category.SelectedIndex=currentCategory;return;}
   if(i==0)run(home);
   else browse(paths[i],i==3?"artists":i==9?"queue":"",false,"",true);
  };
  back=button("◀",127,y,32,previousView);
  button(T("Abrir"),163,y,56,openSelected);
  more=button(T("Más"),223,y,56,()=>{if(nextPage!="")browse(nextPage,pageKey,true,contextUri);});
  button(T("Este PC"),283,y,69,()=>run(this.local));
  button(T("Móvil"),355,y,55,()=>run(devices));
  navigation();
 }
 static string pagePath(string url){
  const string prefix="https://api.spotify.com/v1/";
  return url.StartsWith(prefix,StringComparison.Ordinal)?url.Substring(prefix.Length):"";
 }
 static object unpack(object row){
  if(s(row,"uri")!="")return row;
  foreach(string key in new[]{"item","track","album","show","episode"}){
   if(get(row,key)!=null)return get(row,key);
  }
  return row;
 }
 void testLibrary(){
  populate(json.DeserializeObject(json.Serialize(new{artists=new{
   items=new[]{new{uri="spotify:artist:a",name="A"}},next="https://api.spotify.com/v1/me/following?after=a"}})),"artists",false,"",true);
  if(ids.Count!=1||nextPage!="me/following?after=a")Environment.Exit(26);
  populate(json.DeserializeObject(json.Serialize(new{artists=new{items=new[]{new{uri="spotify:artist:b",name="B"}}}})),"artists",true,"",false);
  if(ids.Count!=2||more.Enabled||pagePath("https://example.com/")!="")Environment.Exit(29);
  list.SelectedIndex=0;
  populate(json.DeserializeObject(json.Serialize(new{items=new object[]{
   new{item=new{uri="spotify:track:b"}},new{episode=new{uri="spotify:episode:c"}},
   new{show=new{uri="spotify:show:d"}},new{album=new{uri="spotify:album:e"}},
   new{uri="spotify:audiobook:f"},new{uri="spotify:chapter:g"},null}})),"",false,"",false);
  if(ids.Count!=6||ids[1]!="spotify:episode:c"||ids[5]!="spotify:chapter:g")Environment.Exit(27);
  previousView();
  if(list.SelectedIndex!=0||ids[0]!="spotify:artist:a"||more.Enabled)Environment.Exit(28);
  resetPages();ids.Clear();list.Items.Clear();expand(false);
 }
 void populate(object response,string key,bool append,string context,bool root){
  object page=key==""||key=="queue"?response:get(response,key);
  var entries=rows(page,key=="queue"?"queue":"items");
  list.BeginUpdate();
  try{
   if(!append){
    if(root){history.Clear();ids.Clear();}else remember();
    list.Items.Clear();
   }
   int first=ids.Count;
   foreach(var row in entries){
    var t=unpack(row);string id=s(t,"uri");
    if(!id.StartsWith("spotify:")||id.StartsWith("spotify:local:"))continue;
    string detail=artists(t);
    if(detail=="")detail=s(t,"publisher");
    ids.Add(id);list.Items.Add((s(t,"name")+"   "+detail).Trim());
   }
   pageKey=key;contextUri=context;nextPage=pagePath(s(page,"next"));
   if(append&&ids.Count>first)list.TopIndex=first;
  }finally{list.EndUpdate();}
  navigation();expand(true);
  status.Text=ids.Count==0?T("Sin resultados"):ids.Count+T(" resultados · doble clic para activar");
 }
 void browse(string path,string key="",bool append=false,string context="",bool root=false){
  run(async()=>{
   try{
   if(refresh==null)throw new Exception(T("Pulsa Conectar."));
   if(path.StartsWith("me/following")){
    await ensureToken();
    if(!followAllowed)await login(streaming);
    if(!followAllowed)throw new Exception(T("Falta permiso para leer artistas."));
   }
   var response=await api(path);
   populate(response,key,append,context,root);
   currentCategory=category.SelectedIndex;
   }finally{category.SelectedIndex=currentCategory;}
  });
 }
 void openSelected(){
  int i=list.SelectedIndex;if(i<0||i>=ids.Count)return;
  string uri=ids[i];var parts=uri.Split(':');if(parts.Length!=3)return;
  string id=esc(parts[2]);
  switch(parts[1]){
   case "artist":browse("artists/"+id+"/albums?limit=20");break;
   case "album":browse("albums/"+id+"/tracks?limit=50","",false,uri);break;
   case "playlist":browse("playlists/"+id+"/items?limit=50&additional_types=track,episode","",false,uri);break;
   case "show":browse("shows/"+id+"/episodes?limit=20");break;
   case "audiobook":browse("audiobooks/"+id+"/chapters?limit=20");break;
   default:openSpotify(uri);break;
  }
 }
 void openSpotify(string uri){
  var parts=uri.Split(':');
  if(parts.Length!=3||!parts[1].All(char.IsLetter)||!parts[2].All(char.IsLetterOrDigit))return;
  try{System.Diagnostics.Process.Start("https://open.spotify.com/"+parts[1]+"/"+parts[2]);}
  catch(System.ComponentModel.Win32Exception){status.Text=T("No se pudo abrir Spotify.");}
 }
}

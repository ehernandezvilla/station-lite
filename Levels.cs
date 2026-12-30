using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Station {
 // Core Audio output peak levels only. No audio buffers or microphone access.
 [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Devices {
  void EnumAudioEndpoints(int flow,uint mask,out IntPtr result);
  void GetDefaultAudioEndpoint(int flow,int role,out Device device);
 }
 [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Device {
  void Activate(ref Guid iid,uint context,IntPtr parameters,[MarshalAs(UnmanagedType.IUnknown)]out object result);
 }
 [ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Meter {void GetPeakValue(out float value);}
 Meter meter;
 Timer levelsTimer;
 float[] levels=new float[32];
 string albumUrl="";
 bool waves;
 void startLevels(){
  Devices devices=null;Device device=null;
  try{
   devices=(Devices)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")));
   devices.GetDefaultAudioEndpoint(0,1,out device);
   Guid iid=typeof(Meter).GUID;object instance;
   device.Activate(ref iid,23,IntPtr.Zero,out instance);
   meter=(Meter)instance;
   if(levelsTimer==null){
    levelsTimer=new Timer{Interval=50};
    levelsTimer.Tick+=(o,e)=>sampleLevel();
   }
   levelsTimer.Start();
  }catch(COMException){waves=false;stopLevels();status.Text=T("Medidor de audio no disponible.");}
  finally{
   if(device!=null)Marshal.ReleaseComObject(device);
   if(devices!=null)Marshal.ReleaseComObject(devices);
  }
 }
 void stopLevels(){
  if(levelsTimer!=null)levelsTimer.Stop();
  if(meter!=null){Marshal.ReleaseComObject(meter);meter=null;}
  Array.Clear(levels,0,levels.Length);
 }
 void updateVisualizer(){
  if(IsDisposed||Disposing)return;
  bool active=waves&&pc!=""&&phone=="";
  if(active&&playing&&Visible){
   if(meter==null)startLevels();
  }else if(meter!=null)stopLevels();
  string url=active&&waves?"":albumUrl;
  if(url!=cover)artwork(url);
  if(waves||levelsTimer!=null)art.Invalidate();
 }
 void sampleLevel(){
  if(meter==null)return;
  if(!playing||phone!=""||pc==""||!Visible){updateVisualizer();return;}
  try{
   float peak;meter.GetPeakValue(out peak);
   Array.Copy(levels,1,levels,0,levels.Length-1);
   levels[levels.Length-1]=(float)Math.Sqrt(Math.Min(1,Math.Max(0,peak)));
   art.Invalidate();
  }catch(COMException){stopLevels();waves=false;updateVisualizer();}
 }
 void drawLevels(object sender,PaintEventArgs e){
  if(!waves||pc==""||phone!="")return;
  int w=art.Width,h=art.Height/2,step=w/32;
  using(var grid=new Pen(Color.FromArgb(32,accent)))
  using(var line=new Pen(accent,step==4?2:1)){
   for(int y=h/4;y<2*h;y+=h/4)e.Graphics.DrawLine(grid,0,y,w,y);
   for(int i=0;i<32;i++){
    int x=(w-32*step)/2+i*step+step/2;
    int a=Math.Max(1,(int)(levels[i]*(h-3)));
    e.Graphics.DrawLine(line,x,h-a,x,h+a);
   }
  }
 }
}

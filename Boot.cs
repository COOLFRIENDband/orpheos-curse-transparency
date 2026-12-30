using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.IO;
using System.Drawing;
using System.Threading;
using System.Text;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;

[assembly:AssemblyTitle("The Tale of Orpheo’s Curse")]
[assembly:AssemblyProduct("Orpheo's Palace")]
[assembly:AssemblyDescription("The Tale of Orpheo’s Curse • Windows edition")]
[assembly:AssemblyVersion("1.0.16.0")]
[assembly:AssemblyFileVersion("1.0.16.0")]

internal static class Boot {
 public const string Title="The Tale of Orpheo’s Curse";
 public static string Home,AppPath,Loader,LogPath;
 public static bool Test;
 public static int Result=1;
 public static EventWaitHandle Signal;
 public static void Log(string s) { if(Test) try {File.AppendAllText(LogPath,s+Environment.NewLine);} catch{} }
 public static void Err(Exception ex) {
  Log("ERROR "+ex.ToString());
  if(!Test) MessageBox.Show("The game couldn't start.\r\n\r\n"+ex.Message+
    "\r\n\r\nPlease use the complete Windows game file and check that Microsoft Edge WebView2 Runtime is installed.",Title,MessageBoxButtons.OK,MessageBoxIcon.Error);
 }
 static byte[] Res(string name){
  using(var s=typeof(Boot).Assembly.GetManifestResourceStream(name))
  using(var m=new MemoryStream()){ s.CopyTo(m); return m.ToArray(); }
 }
 static bool Same(byte[] a,string p){
  if(!File.Exists(p)||new FileInfo(p).Length!=a.Length)return false;
  using(SHA256 h=SHA256.Create())return h.ComputeHash(a).SequenceEqual(h.ComputeHash(File.ReadAllBytes(p)));
 }
 static void LoadRuntime(){
  string sub=Path.Combine(Home,"Runtime","1.0.2903.40-x64");
  Directory.CreateDirectory(sub);
  var dll=Res("Loader"); string target=Path.Combine(sub,"WebView2Loader.dll");
  if(!File.Exists(target)){
   string tmp=target+"."+Guid.NewGuid().ToString("N")+".tmp";
   File.WriteAllBytes(tmp,dll);
   try{File.Move(tmp,target);}finally{if(File.Exists(tmp))File.Delete(tmp);}
  }
  if(!Same(dll,target))throw new InvalidDataException("The saved WebView2 loader is damaged. Remove this loader and reopen the game.\n"+target);
  Loader=sub;
  var core=Assembly.Load(Res("WebCore"));
  AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>new AssemblyName(e.Name).Name=="Microsoft.Web.WebView2.Core"?core:null;
  var forms=Assembly.Load(Res("WebForms"));
  AppDomain.CurrentDomain.AssemblyResolve+=(s,e)=>new AssemblyName(e.Name).Name=="Microsoft.Web.WebView2.WinForms"?forms:null;
 }
 [STAThread] static int Main(string[] args){
  Test=args.Length==1&&args[0]=="--self-test";
  Home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"OrpheosPalace");
  if(Test){
   Home=Path.Combine(Path.GetTempPath(),"OrpheoTests",Guid.NewGuid().ToString("N"));
   LogPath=Path.Combine(Path.GetTempPath(),"OrpheoTest-"+System.Diagnostics.Process.GetCurrentProcess().Id+".log");
  }
  try{
   AppPath=Application.ExecutablePath;
   bool first;
   using(var hold=new Mutex(true,@"Local\OrpheosPalace.Play"+(Test?Guid.NewGuid().ToString():""),out first))
   using(Signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\OrpheosPalace.Focus"+(Test?Guid.NewGuid().ToString():""))){
    if(!first){Signal.Set();return 0;}
    Log("Launch "+Home);
    Directory.CreateDirectory(Home);
    LoadRuntime();
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
    Application.ThreadException+=(s,e)=>{Err(e.Exception);Result=2;Application.Exit();};
    Start();return Result;
   }
  }catch(Exception ex){Err(ex);return 2;}
 }
 [MethodImpl(MethodImplOptions.NoInlining)]
 static void Start(){using(var f=new Palace())Application.Run(f);}
}

using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Reflection;
using System.Runtime.InteropServices;
internal sealed class Palace: Form {
 readonly WebView2 view=new WebView2();
 readonly Timer timer=new Timer();
 readonly Loading loading=new Loading();
 readonly System.Diagnostics.Stopwatch startup=new System.Diagnostics.Stopwatch();
 readonly TaskCompletionSource<bool> shown=new TaskCompletionSource<bool>();
 readonly Disk disk;
 CoreWebView2 w; bool full,testing;
 FormWindowState prior;
 Rectangle priorBounds;
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 public Palace(){
  Text=Boot.Title;Icon=Icon.ExtractAssociatedIcon(Boot.AppPath);BackColor=Color.FromArgb(11,9,11);
  // Establish the monitor and normal restore bounds before the first paint.
  StartPosition=FormStartPosition.Manual;
  var monitor=Boot.Test?Screen.PrimaryScreen:Screen.FromPoint(Cursor.Position);
  var work=monitor.WorkingArea;
  MinimumSize=new Size(Math.Min(640,work.Width),Math.Min(420,work.Height));
  ClientSize=new Size(1152,720);
  Size=new Size(Math.Min(Width,work.Width),Math.Min(Height,work.Height));
  Location=new Point(work.X+(work.Width-Width)/2,work.Y+(work.Height-Height)/2);
  if(Boot.Test){ShowInTaskbar=false;Opacity=0;Location=new Point(-monitor.Bounds.Width-1200,-monitor.Bounds.Height-1200);}
  disk=new Disk(Boot.AppPath);
  view.Dock=DockStyle.Fill;view.DefaultBackgroundColor=BackColor;Controls.Add(view);
  Controls.Add(loading);loading.BringToFront();
  timer.Interval=300;timer.Tick+=(s,e)=>{if(Boot.Signal.WaitOne(0)){
    if(WindowState==FormWindowState.Minimized)WindowState=full?FormWindowState.Normal:FormWindowState.Maximized;
    Activate();SetForegroundWindow(Handle);view.Focus();
  }};
  Fit(true);
  if(!Boot.Test)prior=FormWindowState.Maximized;
  Shown+=Setup;
  FormClosed+=(s,e)=>{timer.Stop();timer.Dispose();view.Dispose();disk.Dispose();};
 }
 bool revealing;
 async void ShowMenu(){
  if(revealing||IsDisposed||Disposing||loading.IsDisposed)return;
  revealing=true;
  loading.Advance(100);
  await Task.Delay(34);
  if(IsDisposed||Disposing)return;
  Controls.Remove(loading);loading.Dispose();view.Focus();shown.TrySetResult(true);
  if(Boot.Test)Boot.Log("Opening screen released after "+startup.ElapsedMilliseconds+" ms");
 }
 void SendDisplayState(){
  if(w!=null&&w.Source==Disk.Root+Disk.MainPage)
   w.PostWebMessageAsString(full?"fullscreen101:on":"fullscreen101:off");
 }
 void Fit(bool value){
  if(full==value)return;
  SuspendLayout();
  try{
  if(value){
   prior=WindowState;
   var target=Boot.Test?Screen.PrimaryScreen.Bounds:Screen.FromRectangle(Bounds).Bounds;
   if(Boot.Test)target.Location=Location;
   WindowState=FormWindowState.Normal;
   priorBounds=Bounds;
   FormBorderStyle=FormBorderStyle.None;Bounds=target;
  }else{
   FormBorderStyle=FormBorderStyle.Sizable;Bounds=priorBounds;WindowState=prior;
  }
  full=value;
  }finally{ResumeLayout(true);}
  if(w!=null){view.Focus();SendDisplayState();}
  if(Boot.Test)Boot.Log("Display "+(full?"fullscreen":"windowed")+" "+FormBorderStyle+" "+ClientSize);
 }
 void Key(object sender,KeyEventArgs e){
  if(e.KeyCode==Keys.F11||(e.KeyCode==Keys.Enter&&e.Alt)){
   e.Handled=e.SuppressKeyPress=true;
   BeginInvoke((Action)(()=>{if(w.ContainsFullScreenElement)w.ExecuteScriptAsync("document.exitFullscreen()");else Fit(!full);}));
  }
  if(e.Alt&&e.KeyCode==Keys.F4){e.Handled=true;BeginInvoke((Action)Close);}
 }
 void GalleryResult(string result){
  if(!IsDisposed&&!Disposing&&w!=null&&w.Source==Disk.Root+Disk.MainPage)w.PostWebMessageAsString("gallery38:"+result);
 }
 void GalleryDownload(object sender,CoreWebView2DownloadStartingEventArgs args){
  // Leave save-game transfers and other browser downloads alone.
  var download=args.DownloadOperation;
  string name=Path.GetFileName(args.ResultFilePath);
  if(Boot.Test)Boot.Log("Download "+name+" "+download.MimeType);
  if(!download.Uri.StartsWith("blob:"+Disk.Root,StringComparison.Ordinal)
   || !name.StartsWith("Orpheos-Curse-",StringComparison.OrdinalIgnoreCase)
   || !name.EndsWith(".png",StringComparison.OrdinalIgnoreCase))return;
  var wait=args.GetDeferral();
  args.Handled=true;
  // WebView2 callbacks must return before opening a Windows modal dialog.
  BeginInvoke((Action)(()=>{
    try{
      if(IsDisposed||Disposing){args.Cancel=true;return;}
      string chosen;
      if(Boot.Test){
       chosen=Path.Combine(Boot.Home,name);
      }else using(var dialog=new SaveFileDialog()){
       dialog.Title="Download image";
       dialog.Filter="PNG image (*.png)|*.png";
       dialog.DefaultExt="png";dialog.AddExtension=true;
       dialog.OverwritePrompt=true;dialog.RestoreDirectory=true;
       dialog.FileName=name;
       dialog.InitialDirectory=Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
       DialogResult result=dialog.ShowDialog(this);
       if(result!=DialogResult.OK){
        args.Cancel=true;GalleryResult("cancel");return;
       }
       chosen=dialog.FileName;
      }
      args.ResultFilePath=chosen;
      EventHandler<object> state=null;
      state=(s,e)=>{
       if(download.State==CoreWebView2DownloadState.InProgress)return;
       download.StateChanged-=state;
       bool ok=download.State==CoreWebView2DownloadState.Completed;
       if(Boot.Test){
        Boot.Log("Gallery "+download.State+" "+download.BytesReceived+" bytes, "+download.InterruptReason);
        if(ok)try{
          using(var img=Image.FromFile(chosen))Boot.Log("PNG "+img.Width+"x"+img.Height);
          if(name=="Orpheos-Curse-Poster.png"||name=="Orpheos-Curse-Launch-Background.png"){
           using(var sha=System.Security.Cryptography.SHA256.Create())
           using(var f=File.OpenRead(chosen))
            Boot.Log(name+" SHA256 "+BitConverter.ToString(sha.ComputeHash(f)).Replace("-",""));
          }
        }catch(Exception ex){Boot.Log(ex.Message);ok=false;}
       }
       GalleryResult(ok?"saved":"error");
      };
      download.StateChanged+=state;
    }catch(Exception ex){
      Boot.Log(ex.Message);args.Cancel=true;GalleryResult("error");
    }finally{wait.Complete();if(!IsDisposed&&!Disposing)view.Focus();}
  }));
 }
 async void Setup(object sender,EventArgs evt){
  try{
   if(Boot.Test)startup.Start();
   loading.Advance(8);
   CoreWebView2Environment.SetLoaderDllFolderPath(Boot.Loader);
   var opts=new CoreWebView2EnvironmentOptions();
   opts.AdditionalBrowserArguments=Boot.Test?"--mute-audio --autoplay-policy=no-user-gesture-required --disable-background-timer-throttling --disable-renderer-backgrounding":"--autoplay-policy=no-user-gesture-required";
   var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Boot.Home,"Profile"),opts);
   Boot.Log("Runtime "+env.BrowserVersionString);
   if(IsDisposed)return;
   loading.Advance(24);
   await view.EnsureCoreWebView2Async(env);if(IsDisposed)return;
   loading.Advance(44);
   w=view.CoreWebView2;
   var settings=w.Settings;
   settings.AreDefaultContextMenusEnabled=false;settings.IsStatusBarEnabled=false;
   settings.AreDevToolsEnabled=false;settings.AreBrowserAcceleratorKeysEnabled=false;
   settings.IsZoomControlEnabled=false;settings.IsPinchZoomEnabled=false;
   settings.IsPasswordAutosaveEnabled=false;settings.IsGeneralAutofillEnabled=false;
   settings.AreHostObjectsAllowed=false;settings.IsSwipeNavigationEnabled=false;
   w.ContainsFullScreenElementChanged+=(s,e)=>Fit(w.ContainsFullScreenElement);
   w.NewWindowRequested+=(s,e)=>e.Handled=true;
   w.DownloadStarting+=GalleryDownload;
   w.PermissionRequested+=(s,e)=>{
    // A second controller-initiated image save lacks a browser click gesture.
    // Limit the exception to this embedded origin, never persist it, and keep
    // the interactive Save As confirmation on every single image.
    bool repeat=e.PermissionKind==CoreWebView2PermissionKind.MultipleAutomaticDownloads && Disk.Local(e.Uri);
    if(Boot.Test)Boot.Log("Permission "+e.PermissionKind+" local "+Disk.Local(e.Uri));
    e.SavesInProfile=false;
    e.State=repeat?CoreWebView2PermissionState.Allow:CoreWebView2PermissionState.Deny;
   };
   w.NavigationStarting+=(s,e)=>{if(e.Uri!=Disk.Root+Disk.MainPage)e.Cancel=true;};
   w.FrameNavigationStarting+=(s,e)=>{if(e.Uri!=Disk.Root+"Music/index.html"&&e.Uri!="about:blank")e.Cancel=true;};
   w.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
   w.WebResourceRequested+=(s,e)=>disk.Serve(env,e);
   w.WebMessageReceived+=(s,e)=>{
     if(e.Source!=Disk.Root+Disk.MainPage)return;
    if(e.WebMessageAsJson=="\"menu-ready107\"")BeginInvoke((Action)ShowMenu);
    if(e.WebMessageAsJson=="\"quit-game\"")BeginInvoke((Action)Close);
    if(e.WebMessageAsJson=="\"toggle-fullscreen\"")BeginInvoke((Action)(()=>Fit(!full)));
     if(Boot.Test)Boot.Log("JS "+e.WebMessageAsJson);
   };
   w.ProcessFailed+=(s,e)=>{
    Boot.Log("Process issue "+e.ProcessFailedKind);
    if(e.ProcessFailedKind==CoreWebView2ProcessFailedKind.RenderProcessExited||e.ProcessFailedKind==CoreWebView2ProcessFailedKind.BrowserProcessExited){
      Boot.Result=2;if(!Boot.Test)MessageBox.Show("The game window closed unexpectedly. Reopen the game and choose Load game to resume.",Boot.Title);
      BeginInvoke((Action)Close);
    }
   };
   w.ContentLoading+=(s,e)=>loading.Advance(60);
   w.DOMContentLoaded+=(s,e)=>loading.Advance(76);
   w.NavigationCompleted+=Loaded;
   view.KeyDown+=Key;timer.Start();
   if(Boot.Test)await w.AddScriptToExecuteOnDocumentCreatedAsync("window.addEventListener('error',e=>chrome.webview.postMessage('err '+e.message+' '+e.lineno));window.addEventListener('unhandledrejection',e=>chrome.webview.postMessage('err '+e.reason));");
   if(Boot.Test)await w.AddScriptToExecuteOnDocumentCreatedAsync(@"(()=>{
     if(window.top!==window)return;
     const run=window.timing107={frames:[],live:[]},ms=()=>Math.round(performance.now());
     window.addEventListener('load',()=>run.load=ms());
     window.addEventListener('loadeddata',e=>{if(e.target.id==='opening107')run.video=ms()},true);
     const gl=WebGL2RenderingContext.prototype,uniform=gl.uniform1f;
     gl.uniform1f=function(loc,t){
       if(this.canvas.id==='flame37'&&run.live.length<3)run.live.push([ms(),Math.round(30*(t-8.4))]);
       return uniform.apply(this,arguments)
     };
     window.addEventListener('DOMContentLoaded',()=>{
       run.dom=ms();
       const v=document.getElementById('opening107');
       if(!v||!v.requestVideoFrameCallback)return;
       const track=(now,m)=>{
         const frame=[Math.round(m.expectedDisplayTime),Math.round(m.mediaTime*30)];
         if(run.frames.length<4)run.frames.push(frame);
         run.last=frame;
         v.requestVideoFrameCallback(track)
       };
       v.requestVideoFrameCallback(track)
     });
   })();");
   if(IsDisposed)return;
   Boot.Result=0;
   loading.Advance(52);
   w.Navigate(Disk.Root+Disk.MainPage);
  }catch(Exception ex){Boot.Result=2;Boot.Err(ex);Close();}
 }
 async void Loaded(object sender,CoreWebView2NavigationCompletedEventArgs args){
  try{
   if(!args.IsSuccess){if(args.WebErrorStatus==CoreWebView2WebErrorStatus.OperationCanceled)return;throw new InvalidDataException("Could not open the title screen. "+args.WebErrorStatus);}
   SendDisplayState();
   loading.Advance(88);
   // The local title reports the first composited background. Never trap
   // the player behind the artwork on a machine with a failed decoder.
   if(!loading.IsDisposed){
    await Task.WhenAny(shown.Task,Task.Delay(1500));
    if(IsDisposed||Disposing)return;
    if(!loading.IsDisposed){Boot.Log("Opening screen fallback");ShowMenu();}
   }
   if(!Boot.Test||testing)return;
   testing=true;Boot.Result=3;Boot.Log("Title "+w.DocumentTitle);
   using(var s=new StreamReader(typeof(Palace).Assembly.GetManifestResourceStream("test"))){
     await w.ExecuteScriptAsync(s.ReadToEnd());
   }
   for(int i=0;i<250&&!IsDisposed;i++){
    await Task.Delay(200);
    if(IsDisposed)return;
    string result=await w.ExecuteScriptAsync("window.palaceResult||''");
    if(result!="\"\""&&result!="null"){
     Boot.Log("Result "+result+" served "+disk.Requests+" missing "+disk.Errors+" ranges "+disk.Ranges);
     if(result=="\"ok\""&&disk.Errors==0)Boot.Result=0;
     break;
    }
   }
   if(!IsDisposed)Close();
  }catch(Exception ex){Boot.Result=2;Boot.Err(ex);Close();}
 }
}

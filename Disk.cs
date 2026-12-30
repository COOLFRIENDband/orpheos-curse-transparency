using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Drawing;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using Microsoft.Web.WebView2.Core;

internal sealed class Disk:IDisposable{
 public const string Root="https://palace.orpheo.invalid/";
 public const string MainPage="Orpheos-Curse-0.9.11.html";
 const string cr="\r\n";
 readonly MemoryMappedFile image;
 readonly Dictionary<string,Tuple<long,long>> index=new Dictionary<string,Tuple<long,long>>(StringComparer.Ordinal);
 public int Requests,Errors,Ranges;
 public Disk(string path){
  using(var f=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read))
  using(var r=new BinaryReader(f)){
   f.Seek(-24,SeekOrigin.End);
   if(Encoding.ASCII.GetString(r.ReadBytes(8))!="ORPHPAK1")throw new InvalidDataException("The built-in game files are incomplete.");
   long bytes=r.ReadInt64(),tail=r.ReadInt64();
   long start=f.Length-24-bytes-tail;
   if(start<0||bytes<0||tail<0||tail>16000000)throw new InvalidDataException("The built-in game directory is damaged.");
   f.Seek(-24-tail,SeekOrigin.End);long pos=0;
   foreach(string ln in Encoding.ASCII.GetString(r.ReadBytes((int)tail)).Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries)){
    string[] e=ln.Split('\t');long size=long.Parse(e[1],CultureInfo.InvariantCulture);
    if(long.Parse(e[0],CultureInfo.InvariantCulture)!=pos||size<1||size>bytes-pos)throw new InvalidDataException("Incomplete data at "+e[2]);
    index.Add(e[2],Tuple.Create(start+pos,size));pos+=size;
   }
   if(pos!=bytes||!index.ContainsKey(MainPage)||!index.ContainsKey("Art100/26.webp")||!index.ContainsKey("Music/index.html"))
    throw new InvalidDataException("This copy is missing part of the Palace.");
   Boot.Log("Embedded "+index.Count+" items, "+bytes+" bytes.");
  }
  // Allow another reader (e.g. a checksum verification) to hold the
  // executable while the game's read-only mapping is opened.
  var source=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  try{
   image=MemoryMappedFile.CreateFromFile(source,null,0,MemoryMappedFileAccess.Read,HandleInheritability.None,false);
  }catch{source.Dispose();throw;}
 }
 public void Dispose(){image.Dispose();}
 static string Mime(string name){
  switch(Path.GetExtension(name).ToLowerInvariant()){
   case ".html":return "text/html; charset=utf-8";
   case ".js":return "application/javascript";
   case ".css":return "text/css";
   case ".woff":return "font/woff";
   case ".png":return "image/png";
   case ".webp":return "image/webp";
   case ".mp4":return "video/mp4";
   case ".webm":return "video/webm";
   case ".wav":return "audio/wav";
   case ".ogg":return "audio/ogg";
   case ".mp3":return "audio/mpeg";case ".flac":return "audio/flac";
   default:return "application/octet-stream";
  }
 }
 public static bool Local(string u){return u!=null&&u.StartsWith(Root,StringComparison.Ordinal);}
 public void Serve(CoreWebView2Environment env,CoreWebView2WebResourceRequestedEventArgs e){
  string u=e.Request.Uri;
  if(u.StartsWith("data:")||u.StartsWith("blob:"))return;
  Tuple<long,long> entry;
  string name=Local(u)?Uri.UnescapeDataString(new Uri(u).AbsolutePath.TrimStart('/')):"";
  if(name=="favicon.ico"){e.Response=env.CreateWebResourceResponse(null,204,"No Content","");return;}
  if(!index.TryGetValue(name,out entry)||!(e.Request.Method=="GET"||e.Request.Method=="HEAD")){
   e.Response=env.CreateWebResourceResponse(null,404,"Not Found","");Errors++;Boot.Log("Missing "+name);return;
  }
  long size=entry.Item2,from=0,to=size-1;bool part=false;
  if(e.Request.Headers.Contains("Range")){
   string r=e.Request.Headers.GetHeader("Range");
   if(r.StartsWith("bytes=",StringComparison.OrdinalIgnoreCase)){
    var span=r.Substring(6).Split('-');
    bool ok=span.Length==2;
    if(ok&&span[0]==""){long last;ok=long.TryParse(span[1],out last)&&last>0;from=Math.Max(0,size-last);}
    else if(ok){
     ok=long.TryParse(span[0],out from);
     if(span[1]!="")ok=ok&&long.TryParse(span[1],out to);
    }
    if(!ok||from<0||from>=size||to<from){e.Response=env.CreateWebResourceResponse(null,416,"Range Not Satisfiable","Content-Range: bytes */"+size+cr);return;}
    to=Math.Min(to,size-1);part=true;Ranges++;
   }
  }
  long n=to-from+1;
  string hdr="Content-Type: "+Mime(name)+cr+"Content-Length: "+n+cr+"Accept-Ranges: bytes"+cr+"Cache-Control: no-store"+cr+"X-Content-Type-Options: nosniff"+cr+
   (part?"Content-Range: bytes "+from+"-"+to+"/"+size+cr:"");
  // Edge consumes the stream asynchronously after this callback returns.
  Stream body=e.Request.Method=="HEAD"?null:image.CreateViewStream(entry.Item1+from,n,MemoryMappedFileAccess.Read);
  e.Response=env.CreateWebResourceResponse(body,part?206:200,part?"Partial Content":"OK",hdr);Requests++;
 }
}

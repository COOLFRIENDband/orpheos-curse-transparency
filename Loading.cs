using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// The launcher can draw this immediately, before WebView2 exists.
internal sealed class Loading : Control {
 readonly Timer pulse=new Timer{Interval=40};
 readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();
 Bitmap scene;
 int progress;
 public void Advance(int step){
  if(IsDisposed||step<=progress)return;
  progress=Math.Min(100,step);
  int a=(int)(Math.Min(Width,Height*1.67)*.15f);
  Invalidate(new Rectangle(Width/2-a,Height/2,2*a,a));
  if(progress==100)Update();
 }
 static readonly Color ink=Color.FromArgb(3,7,13);
 [DllImport("user32.dll",EntryPoint="SystemParametersInfoW")]
 static extern bool ReadMotion(uint action,uint param,out int enabled,uint flags);
 public Loading(){
  Dock=DockStyle.Fill;BackColor=ink;AccessibleName="Loading";TabStop=false;
  SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);
  pulse.Tick+=(s,e)=>{
   int w=(int)(Math.Min(Width,Height*1.65)*.16);
   Invalidate(new Rectangle(Width/2-w,Height/2-w*3/4,2*w,w));
  };
  int motion;
  if(SystemInformation.UIEffectsEnabled&&ReadMotion(0x1042,0,out motion,0)&&motion!=0)pulse.Start();
 }
 protected override void Dispose(bool disposing){
  if(disposing){pulse.Dispose();if(scene!=null)scene.Dispose();scene=null;}
  base.Dispose(disposing);
 }
 protected override void OnSizeChanged(EventArgs e){
  if(scene!=null){scene.Dispose();scene=null;}
  base.OnSizeChanged(e);
 }
 static void Diamond(Graphics g,Pen pen,float x,float y,float a,float b){
  g.DrawPolygon(pen,new PointF[]{new PointF(x-a,y),new PointF(x,y-b),new PointF(x+a,y),new PointF(x,y+b)});
 }
 static void Star(Graphics g,Brush brush,float x,float y,float a,float b){
  float k=a*.16f;
  g.FillPolygon(brush,new PointF[]{new PointF(x-a,y),new PointF(x-k,y-k),new PointF(x,y-b),new PointF(x+k,y-k),new PointF(x+a,y),new PointF(x+k,y+k),new PointF(x,y+b),new PointF(x-k,y+k)});
 }
 static void Glow(Graphics g,float x,float y,float a,float b,Color c){
  using(var p=new GraphicsPath()){
   p.AddEllipse(x-a,y-b,a*2,b*2);
   using(var brush=new PathGradientBrush(p)){
    brush.CenterColor=c;brush.SurroundColors=new Color[]{Color.FromArgb(0,c)};
    g.FillPath(brush,p);
   }
  }
 }
 static void Frame(Graphics g,int width,int height){
  g.SmoothingMode=SmoothingMode.AntiAlias;
  float scale=Math.Min(width/1600f,height/960f);
  g.TranslateTransform(width*.5f,height*.5f-15*scale);
  g.ScaleTransform(scale,scale);
 }
 // The center of the garnet is the origin of the collar brooch. Dimensions
 // follow the 93 x 109 gold setting in the enhanced Orpheo portrait.
 const float GemY=-56, BroochScale=1.22f;
 static Color MetalColor(int rgb){return Color.FromArgb(255,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
 static LinearGradientBrush Ramp(float x,float y,float dx,float dy,params int[] rgb){
  var b=new LinearGradientBrush(new PointF(x,y),new PointF(dx,dy),Color.White,Color.Black);
  var colors=new Color[rgb.Length];var stops=new float[rgb.Length];
  for(int i=0;i<rgb.Length;i++){colors[i]=MetalColor(rgb[i]);stops[i]=i/(rgb.Length-1f);}
  b.InterpolationColors=new ColorBlend{Colors=colors,Positions=stops};
  return b;
 }
 // A continuous raised gold edge with a dark undercut and light catching the lip.
 static void Edge(Graphics g,GraphicsPath path,Brush metal,float w){
  using(var under=new Pen(MetalColor(0x2d1008),w+1.85f))
  using(var rim=new Pen(MetalColor(0x995221),w+.65f))
  using(var face=new Pen(metal,w))
  using(var glint=new Pen(Color.FromArgb(140,255,232,161),w*.28f)){
   foreach(var p in new[]{under,rim,face,glint}){
    p.LineJoin=LineJoin.Round;p.StartCap=p.EndCap=LineCap.Round;
   }
   g.DrawPath(under,path);g.DrawPath(rim,path);g.DrawPath(face,path);
   var s=g.Save();g.TranslateTransform(-.13f,-w*.22f);
   g.DrawPath(glint,path);g.Restore(s);
  }
 }
 static void Scroll(Graphics g,Brush metal,float w,params float[] xy){
  using(var p=new GraphicsPath()){
   for(int i=0;i+7<xy.Length;i+=6)
    p.AddBezier(xy[i],xy[i+1],xy[i+2],xy[i+3],xy[i+4],xy[i+5],xy[i+6],xy[i+7]);
   Edge(g,p,metal,w);
  }
 }
 static void Bead(Graphics g,float x,float y,float r){
  using(var shadow=new SolidBrush(MetalColor(0x491e0c)))
  using(var gold=Ramp(x-r*.35f,y-r,x+r*.38f,y+r,0xffecac,0xfac46a,0xb87028,0x652c0b,0xc88638)){
   g.FillEllipse(shadow,x-r-.48f,y-r-.34f,2*r+.96f,2*r+1.15f);
   g.FillEllipse(gold,x-r,y-r,2*r,2*r);
   Glow(g,x-.28f*r,y-.4f*r,.53f*r,.41f*r,Color.FromArgb(235,255,252,210));
  }
 }
 static void Collar(Graphics g){
  using(var gold=Ramp(-11,-53,13,62,0x864110,0xffde8d,0x955019,0xffde8a,0xa25d21,0xffcd79,0x67310f,0xeaa851,0xf5cf84,0x6f340c,0xffcc71))
  using(var dark=new SolidBrush(MetalColor(0x36150b)))
  using(var fillet=Ramp(-16,-25,16,24,0x783b13,0xffdd95,0xa56526,0xffce74,0x693714,0xffedbe,0x964813)){
   // Paired scrolls and lobes. Mirror the geometry but keep the jewel's
   // reflections directional, as on the actual costume.
   for(int side=-1;side<=1;side+=2){
    var state=g.Save();g.ScaleTransform(side,1);
    Scroll(g,gold,2.6f, 0,-45, 8,-37,19,-44,20,-30, 20,-24,14,-27,16,-32);
    Scroll(g,gold,2.3f, 4,-33, 10,-29,15,-44,23,-31, 26,-26,22,-23,19,-23);
    Scroll(g,gold,2.65f, 17,-22, 24,-30,32,-27,30,-21, 29,-16,25,-17,26,-20);
    Scroll(g,gold,2.1f, 29,-22, 31,-16,37,-18,33,-10);
    // Floral clasp at each side of the oval.
    Scroll(g,gold,2.7f, 25,-4, 32,-21,42,-15,40,-9, 39,-5,35,-5,36,-9);
    Scroll(g,gold,2.8f, 27,-1, 36,0,39,-12,44,-6, 48,-1,42,7,38,4, 34,2,40,-3,41,0);
    Scroll(g,gold,2.5f, 25,1, 32,0,30,8,37,7, 42,6,37,14,31,12);
    Bead(g,30,-2.2f,2.55f);
    // Curls taper down to the pendant's small drop.
    Scroll(g,gold,2.6f, 26,5, 27,15,39,11,36,20, 34,26,25,23,28,18, 30,15,33,18,31,19);
    Scroll(g,gold,2.5f, 22,17, 31,22,24,25,27,31, 19,30,22,38,14,34);
    Scroll(g,gold,2.65f, 19,23, 19,33,10,29,9,36, 8,42,16,43,16,38);
    Scroll(g,gold,2.6f, 2,34, 6,44,13,40,10,46, 8,50,4,46,4,44);

    Bead(g,23,-13,2.25f);Bead(g,23,17,2.1f);
    Bead(g,20,31,1.55f);Bead(g,11,-35,1.9f);
    g.Restore(state);
   }
   // Small crown and pierced gold terminal on the vertical axis.
   using(var bud=new GraphicsPath()){
    bud.AddBezier(0,-48,4,-44,10,-39,0,-33);
    bud.AddBezier(0,-33,-10,-39,-4,-44,0,-48);
    g.FillPath(dark,bud);Edge(g,bud,gold,2.3f);
   }
   using(var drop=new GraphicsPath()){
    drop.AddBezier(0,40,3,45,10,48,7,53);
    drop.AddBezier(7,53,5,56,2,56,0,59);
    drop.AddBezier(0,59,-2,56,-5,56,-7,53);
    drop.AddBezier(-7,53,-10,48,-3,45,0,40);
    drop.CloseFigure();Edge(g,drop,gold,2.35f);
   }
   Bead(g,0,-40,3.35f);Bead(g,0,51.5f,3.45f);
   g.FillEllipse(dark,-27,-31,54,62);
   using(var frame=new GraphicsPath()){
    frame.AddEllipse(-26.2f,-30.2f,52.4f,60.4f);
    Edge(g,frame,fillet,2.15f);
   }
   // Fine, slightly recessed granulation around the bezel.
   for(int i=0;i<56;i++){
    double a=i*Math.PI/28;
    Bead(g,23.55f*(float)Math.Cos(a),27.45f*(float)Math.Sin(a),1.05f);
   }
   using(var bezel=new GraphicsPath()){
    bezel.AddEllipse(-20.95f,-24.9f,41.9f,49.8f);
    Edge(g,bezel,fillet,2.05f);
   }
   using(var stone=new GraphicsPath()){
    stone.AddEllipse(-19.65f,-23.6f,39.3f,47.2f);
    using(var red=Ramp(-4,-24,5,24,0x4d130d,0x270509,0x1a0207,0x390007,0x710009,0x260306)){
     g.FillPath(red,stone);
    }
    var s=g.Save();g.SetClip(stone);
    Glow(g,7,12,14,13,Color.FromArgb(205,151,3,14));
    Glow(g,9,11,6,7,Color.FromArgb(180,248,40,27));
    Glow(g,-5,14,8,6,Color.FromArgb(203,175,0,9));
    Glow(g,-4,14,4,4,Color.FromArgb(126,230,28,24));
    using(var redEdge=new Pen(Color.FromArgb(182,223,55,24),.8f))
    using(var reflection=new Pen(Color.FromArgb(183,255,173,102),1.05f)){
     g.DrawArc(redEdge,-17.8f,-21,35.6f,42,13,102);
     g.DrawArc(reflection,-17.9f,-21,35.8f,42,206,48);
    }
    g.TranslateTransform(-5,-10);g.RotateTransform(-31);
    Glow(g,0,0,10,7,Color.FromArgb(158,255,182,130));
    using(var warm=new SolidBrush(Color.FromArgb(232,255,229,183))){
     g.FillEllipse(warm,-3.6f,-2.7f,7.3f,5.5f);
     g.FillEllipse(warm,-7,-.4f,2.8f,1.6f);
    }
    Glow(g,0,0,3.5f,2.7f,Color.FromArgb(255,255,255,240));
    g.Restore(s);
   }
   Bead(g,0,-30.6f,3.5f);Bead(g,0,31.3f,3.9f);
   Bead(g,0,38.4f,1.8f);
  }
 }
 static void Medallion(Graphics g){
  Glow(g,0,2,95,99,Color.FromArgb(45,214,112,29));
  // Render the openwork once with subpixel detail, then cache it with the
  // rest of the scene. The animation only adds light to this static layer.
  const int factor=5;
  using(var layer=new Bitmap(108*factor,126*factor,System.Drawing.Imaging.PixelFormat.Format32bppPArgb)){
   using(var fg=Graphics.FromImage(layer)){
    fg.SmoothingMode=SmoothingMode.AntiAlias;fg.PixelOffsetMode=PixelOffsetMode.HighQuality;
    fg.TranslateTransform(54*factor,58*factor);fg.ScaleTransform(factor,factor);
    Collar(fg);
   }
   var s=g.Save();
   g.InterpolationMode=InterpolationMode.HighQualityBicubic;
   g.PixelOffsetMode=PixelOffsetMode.HighQuality;
   g.DrawImage(layer,new RectangleF(-54*BroochScale,-58*BroochScale,108*BroochScale,126*BroochScale));
   g.Restore(s);
  }
 }
 static Bitmap Artwork(int w,int h){
  var bitmap=new Bitmap(w,h,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
  using(var g=Graphics.FromImage(bitmap)){
   g.Clear(ink);
   // Show only the tree line from the left edge of the actual cover.
   using(var stream=typeof(Loading).Assembly.GetManifestResourceStream("wood")){
    if(stream!=null)using(var forest=Image.FromStream(stream)){
     float width=Math.Min(w*.465f,h*.7f);
     for(int i=0;i<2;i++){
      var state=g.Save();
      if(i==1){g.TranslateTransform(w,0);g.ScaleTransform(-1,1);}
      var area=new RectangleF(0,0,width,h);
      g.DrawImage(forest,Rectangle.Round(area),0,0,(int)(forest.Width*.39),forest.Height,GraphicsUnit.Pixel);
      using(var fog=new LinearGradientBrush(area,Color.FromArgb(62,ink),ink,0f)){
       fog.InterpolationColors=new ColorBlend{Colors=new[]{Color.FromArgb(98,ink),Color.FromArgb(25,ink),Color.FromArgb(100,ink),ink},Positions=new float[]{0,.36f,.7f,1}};
       g.FillRectangle(fog,area);
      }
      using(var edge=new SolidBrush(ink))g.FillRectangle(edge,width-2,0,4,h);
      g.Restore(state);
     }
    }
   }
   Frame(g,w,h);
   Glow(g,0,-54,440,380,Color.FromArgb(105,14,55,69));
   var rng=new Random(107);
   using(var dust=new SolidBrush(Color.White)){
    for(int i=0;i<155;i++){
     int x=rng.Next(-685,686),y=rng.Next(-474,475);
     if(Math.Abs(x)<206&&Math.Abs(y)<115)continue;
     float r=(float)(rng.NextDouble()*1.7+.55);
     dust.Color=Color.FromArgb(rng.Next(25,132),179,218,237);
     g.FillEllipse(dust,x,y,r,r);
    }
   }
   g.TranslateTransform(0,GemY);
   using(var fine=new Pen(Color.FromArgb(184,140,85),1))
   using(var dot=new SolidBrush(Color.FromArgb(239,192,118))){
    for(int side=-1;side<=1;side+=2){
     using(var line=new LinearGradientBrush(new Point(65*side,0),new Point(265*side,0),fine.Color,Color.FromArgb(0,fine.Color)))
     using(var p=new Pen(line,1.1f))g.DrawLine(p,66*side,0,264*side,0);
     Diamond(g,fine,side*75,0,6,4);
     g.FillEllipse(dot,side*89-1.6f,-1.6f,3.2f,3.2f);
    }
    Star(g,dot,-62,0,6,4);Star(g,dot,62,0,6,4);
   }
   Medallion(g);
   g.ResetTransform();Frame(g,w,h);
   g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
   using(var font=new Font("Times New Roman",46,FontStyle.Regular,GraphicsUnit.Pixel))
   using(var text=new LinearGradientBrush(new Point(0,33),new Point(0,83),Color.FromArgb(255,247,222),Color.FromArgb(231,187,130)))
   using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
    fmt.LineAlignment=StringAlignment.Center;
    g.ScaleTransform(.78f,1f);
    // Only the letters contribute to centering. Continue the same tracking
    // past the G so that the ellipsis always hangs to the right.
    const string label="LOADING";
    float x=0;
    foreach(char c in label)x-=.5f*(g.MeasureString(c.ToString(),font,500,fmt).Width+5);
    foreach(char c in label+"..."){
     g.DrawString(c.ToString(),font,text,x+2.5f,58,fmt);
     x+=g.MeasureString(c.ToString(),font,500,fmt).Width+5;
    }
   }
  }
  return bitmap;
 }
 protected override void OnPaint(PaintEventArgs e){
  if(Width<1||Height<1)return;
  if(scene==null)scene=Artwork(Width,Height);
  var g=e.Graphics;g.DrawImageUnscaled(scene,0,0);Frame(g,Width,Height);
  float t=pulse.Enabled?(float)clock.Elapsed.TotalSeconds:0;
  float light=.5f+.5f*(float)Math.Cos(t*4.2f);
  Glow(g,5,GemY+13,17,12,Color.FromArgb((int)(6+light*38),255,19,9));
  using(var star=new SolidBrush(Color.FromArgb(255,229,163))){
   using(var rim=new Pen(Color.FromArgb(165,125,72),1.15f))
   using(var gold=new LinearGradientBrush(new Point(-169,0),new Point(169,0),Color.FromArgb(181,121,61),Color.FromArgb(255,224,151))){
    g.DrawRectangle(rim,-172,98,344,10);
    Diamond(g,rim,-183,103,6,5);Diamond(g,rim,183,103,6,5);
    float span=338*progress/100f;
    g.FillRectangle(gold,-169,101,span,4);
    if(progress>0){
     Glow(g,span-169,103,21,14,Color.FromArgb(154,253,181,72));
     Star(g,star,span-169,103,7,8);
    }
   }
   if(pulse.Enabled){
    float a=t*2.15f;
    for(int s=-1;s<=1;s+=2){
     float shine=.5f+s*.5f*(float)Math.Sin(a);
     Glow(g,54*s,GemY-3,12,12,Color.FromArgb((int)(24+shine*94),247,167,76));
     Star(g,star,54*s,GemY-3,1.7f+shine*1.8f,2+shine*3);
    }
   }
  }
 }
}

$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;
public static class MuBrand {
 public static void Make(string source,string folder) {
  using(var original=new Bitmap(source)) using(var b=new Bitmap(original.Width,original.Height,PixelFormat.Format32bppArgb)) {
   using(var g=Graphics.FromImage(b))g.DrawImageUnscaled(original,0,0);
   int w=b.Width,h=b.Height,n=w*h;
   var data=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
   byte[] pixels=new byte[n*4];Marshal.Copy(data.Scan0,pixels,0,pixels.Length);
   bool[] seen=new bool[n];int[] queue=new int[n];int head=0,tail=0;
   Action<int> add=delegate(int i){if(i<0||i>=n||seen[i])return;seen[i]=true;int k=i*4;int blue=pixels[k],green=pixels[k+1],red=pixels[k+2];int hi=Math.Max(red,Math.Max(green,blue)),lo=Math.Min(red,Math.Min(green,blue));if(lo>65&&hi-lo<34){queue[tail++]=i;pixels[k+3]=0;}};
   for(int x=0;x<w;x++){add(x);add((h-1)*w+x);}for(int y=0;y<h;y++){add(y*w);add(y*w+w-1);}
   while(head<tail){int i=queue[head++];if(i%w>0)add(i-1);if(i%w<w-1)add(i+1);add(i-w);add(i+w);}
   Marshal.Copy(pixels,0,data.Scan0,pixels.Length);b.UnlockBits(data);
   using(var logo=new Bitmap(1100,(int)(1100.0*h/w),PixelFormat.Format32bppArgb)){
    using(var g=Graphics.FromImage(logo)){g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(b,0,0,logo.Width,logo.Height);}logo.Save(Path.Combine(folder,"brand.png"),ImageFormat.Png);
   }
   int[] sizes={16,24,32,48,64,128,256};var images=new byte[sizes.Length][];
   int side=(int)(h*0.94),left=(w-side)/2,top=(h-side)/2;
   for(int j=0;j<sizes.Length;j++){int s=sizes[j];using(var icon=new Bitmap(s,s,PixelFormat.Format32bppArgb))using(var ms=new MemoryStream()){
    using(var g=Graphics.FromImage(icon)){g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(b,new Rectangle(0,0,s,s),new Rectangle(left,top,side,side),GraphicsUnit.Pixel);}icon.Save(ms,ImageFormat.Png);images[j]=ms.ToArray();
   }}
   using(var f=File.Create(Path.Combine(folder,"mu-rising.ico")))using(var bw=new BinaryWriter(f)){
    bw.Write((ushort)0);bw.Write((ushort)1);bw.Write((ushort)sizes.Length);int offset=6+16*sizes.Length;
    for(int j=0;j<sizes.Length;j++){bw.Write((byte)(sizes[j]==256?0:sizes[j]));bw.Write((byte)(sizes[j]==256?0:sizes[j]));bw.Write((byte)0);bw.Write((byte)0);bw.Write((ushort)1);bw.Write((ushort)32);bw.Write(images[j].Length);bw.Write(offset);offset+=images[j].Length;}
    foreach(var image in images)bw.Write(image);
   }
  }
 }
}
'@
$assets=Join-Path $PSScriptRoot 'brand'
[IO.Directory]::CreateDirectory($assets) | Out-Null
[MuBrand]::Make((Join-Path $assets 'original.png'),$assets)

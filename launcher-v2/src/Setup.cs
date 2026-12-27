using System;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Reflection;

class Setup : Form {
 const string Url="https://raw.githubusercontent.com/fragmentado95/mu-rising-updates/launcher-distribution/launcher-v2/launcher/Mu-Rising.exe";
 const string Expected="__LAUNCHER_SHA256__";
 readonly Color gold=Color.FromArgb(211,170,105), muted=Color.FromArgb(192,176,158);
 Label status; Meter meter; Button install,close; WebClient client; Image logo;
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","Mu Rising");
 string temp; bool busy;
 Setup(){
  Text="Instalador Mu Rising"; ClientSize=new Size(680,460);
  FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.CenterScreen;
  BackColor=Color.FromArgb(20,17,23); DoubleBuffered=true;
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("brand.png"))logo=new Bitmap(stream);
  try{Icon=Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);}catch{}
  var image=new PictureBox{Image=logo,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Transparent,Location=new Point(122,25),Size=new Size(436,218)};
  Controls.Add(image);
  var caption=LabelAt("CENTRO DE INSTALAÇÃO",new Font("Georgia",13,FontStyle.Bold),gold,38,254,420,28);
  status=LabelAt("Instale o launcher oficial do Mu Rising neste computador.",new Font("Segoe UI",10),muted,38,288,600,25);
  meter=new Meter{Location=new Point(38,329),Size=new Size(604,13),Visible=false};Controls.Add(meter);
  install=MakeButton("INSTALAR",new Point(442,374),new Size(200,48),true);
  close=MakeButton("Cancelar",new Point(320,374),new Size(108,48),false);
  install.Click+=(s,e)=>StartDownload(); close.Click+=(s,e)=>{if(!busy)Close();};
  AcceptButton=install; CancelButton=close;
  MouseDown+=(s,e)=>{if(e.Button==MouseButtons.Left){Capture=false;ReleaseCapture();SendMessage(Handle,0xA1,(IntPtr)2,IntPtr.Zero);}};
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ReleaseCapture();
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,IntPtr l);
 Label LabelAt(string text,Font font,Color color,int x,int y,int w,int h){
  var l=new Label{Text=text,Font=font,ForeColor=color,BackColor=Color.Transparent,Location=new Point(x,y),Size=new Size(w,h)};Controls.Add(l);return l;
 }
 Button MakeButton(string text,Point location,Size size,bool primary){
  var b=new Button{Text=text,Location=location,Size=size,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",10,FontStyle.Bold),
   ForeColor=primary?Color.FromArgb(255,226,168):muted,BackColor=primary?Color.FromArgb(112,26,38):Color.FromArgb(39,31,38),Cursor=Cursors.Hand};
  b.FlatAppearance.BorderColor=primary?gold:Color.FromArgb(91,72,65);b.FlatAppearance.BorderSize=1;
  b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(151,36,50):Color.FromArgb(59,44,49);Controls.Add(b);return b;
 }
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
  using(var brush=new LinearGradientBrush(ClientRectangle,Color.FromArgb(49,25,34),Color.FromArgb(16,15,21),90f))g.FillRectangle(brush,ClientRectangle);
  using(var pen=new Pen(Color.FromArgb(130,98,66))) {
   g.DrawRectangle(pen,9,9,ClientSize.Width-19,ClientSize.Height-19);
   g.DrawLine(pen,38,244,642,244);g.DrawLine(pen,38,357,642,357);
   foreach(int x in new[]{15,ClientSize.Width-15})foreach(int y in new[]{15,ClientSize.Height-15}){
    int dx=x<30?1:-1,dy=y<30?1:-1;
    g.DrawLines(pen,new[]{new Point(x+dx*24,y),new Point(x+dx*8,y+dy*3),new Point(x,y+dy*24)});
   }
  }
  using(var b=new SolidBrush(Color.FromArgb(173,44,58)))using(var p=new Pen(gold)){
   var pts=new[]{new Point(340,239),new Point(346,244),new Point(340,249),new Point(334,244)};g.FillPolygon(b,pts);g.DrawPolygon(p,pts);
  }
  using(var f=new Font("Segoe UI",8))using(var b=new SolidBrush(muted))g.DrawString("MU RISING  •  WINDOWS",f,b,38,388);
 }
 void StartDownload(){
  if(busy)return;
  busy=true;install.Enabled=false;close.Enabled=false;meter.Visible=true;status.Text="Preparando download…";
  try{
   Directory.CreateDirectory(folder);temp=Path.Combine(folder,"Mu-Rising.download");
   ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;client=new WebClient();
   client.DownloadProgressChanged+=(s,e)=>{meter.Value=Math.Max(0,Math.Min(100,e.ProgressPercentage));status.Text="Baixando launcher — "+meter.Value+"%";};
   client.DownloadFileCompleted+=(s,e)=>{
    try{
     if(e.Error!=null)throw e.Error;if(e.Cancelled)throw new Exception("Download cancelado.");
     status.Text="Finalizando instalação…";meter.Value=100;
     string hash;using(var sha=SHA256.Create())using(var file=File.OpenRead(temp))hash=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();
     if(hash!=Expected)throw new Exception("O arquivo baixado não corresponde à versão publicada.");
     string target=Path.Combine(folder,"Mu-Rising.exe");File.Copy(temp,target,true);File.Delete(temp);
     Type shellType=Type.GetTypeFromProgID("WScript.Shell");object shell=Activator.CreateInstance(shellType);
     object shortcut=shellType.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Mu Rising.lnk")});
     Type t=shortcut.GetType();t.InvokeMember("TargetPath",BindingFlags.SetProperty,null,shortcut,new object[]{target});
     t.InvokeMember("WorkingDirectory",BindingFlags.SetProperty,null,shortcut,new object[]{folder});
     t.InvokeMember("IconLocation",BindingFlags.SetProperty,null,shortcut,new object[]{target+",0"});
     t.InvokeMember("Save",BindingFlags.InvokeMethod,null,shortcut,null);
     status.Text="Instalação concluída.";Process.Start(new ProcessStartInfo(target){UseShellExecute=true});Close();
    }catch(Exception ex){Fail(ex);}finally{client.Dispose();}
   };
   client.DownloadFileAsync(new Uri(Url),temp);
  }catch(Exception e){Fail(e);}
 }
 void Fail(Exception e){busy=false;install.Enabled=true;close.Enabled=true;status.Text="Não foi possível concluir. Tente novamente.";MessageBox.Show(this,e.Message,"Instalação Mu Rising",MessageBoxButtons.OK,MessageBoxIcon.Error);}
 protected override void OnFormClosing(FormClosingEventArgs e){if(busy&&client!=null&&client.IsBusy){e.Cancel=true;return;}base.OnFormClosing(e);}
 protected override void Dispose(bool disposing){if(disposing&&logo!=null){logo.Dispose();logo=null;}base.Dispose(disposing);}
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Setup());}
}
class Meter:Control{
 int value;public int Value{get{return value;}set{this.value=Math.Max(0,Math.Min(100,value));Invalidate();}}
 public Meter(){DoubleBuffered=true;}
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.Clear(Color.FromArgb(30,23,30));int w=(Width-2)*value/100;
  if(w>0)using(var b=new LinearGradientBrush(new Rectangle(1,1,w,Height-2),Color.FromArgb(115,18,36),Color.FromArgb(241,74,72),0f))g.FillRectangle(b,1,1,w,Height-2);
  using(var p=new Pen(Color.FromArgb(162,121,77)))g.DrawRectangle(p,0,0,Width-1,Height-1);
 }
}

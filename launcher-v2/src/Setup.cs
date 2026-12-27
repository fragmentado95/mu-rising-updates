using System;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Reflection;

class Setup : Form {
 const string Url="https://raw.githubusercontent.com/fragmentado95/mu-rising-updates/launcher-distribution/launcher-v2/launcher/Mu-Rising.exe";
 const string Expected="__LAUNCHER_SHA256__";
 Label status; ProgressBar progress; WebClient client;
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","Mu Rising");
 string temp;
 Setup(){
  Text="Instalador Mu Rising";ClientSize=new Size(440,170);FormBorderStyle=FormBorderStyle.FixedDialog;
  MaximizeBox=false;MinimizeBox=false;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(24,19,25);
  var title=new Label{Text="Mu Rising",Font=new Font("Georgia",22,FontStyle.Bold),ForeColor=Color.FromArgb(239,202,140),Location=new Point(22,15),AutoSize=true};Controls.Add(title);
  status=new Label{Text="Preparando instalação…",ForeColor=Color.FromArgb(216,193,165),Location=new Point(24,76),Size=new Size(392,27)};Controls.Add(status);
  progress=new ProgressBar{Location=new Point(24,110),Size=new Size(392,18)};Controls.Add(progress);
  Shown+=(a,b)=>StartDownload();
 }
 void StartDownload(){
  try{
   Directory.CreateDirectory(folder);temp=Path.Combine(folder,"Mu-Rising.download");
   ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
   client=new WebClient();
   client.DownloadProgressChanged+=(s,e)=>{progress.Value=Math.Max(0,Math.Min(100,e.ProgressPercentage));status.Text="Baixando launcher — "+progress.Value+"%";};
   client.DownloadFileCompleted+=(s,e)=>{
    try{
     if(e.Error!=null)throw e.Error;if(e.Cancelled)throw new Exception("Download cancelado.");
     string hash;using(var sha=SHA256.Create())using(var file=File.OpenRead(temp))hash=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();
     if(hash!=Expected)throw new Exception("O arquivo baixado não corresponde à versão publicada.");
     string target=Path.Combine(folder,"Mu-Rising.exe");File.Copy(temp,target,true);File.Delete(temp);
     string desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
     Type shellType=Type.GetTypeFromProgID("WScript.Shell");
     object shell=Activator.CreateInstance(shellType);
     object shortcut=shellType.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{Path.Combine(desktop,"Mu Rising.lnk")});
     Type t=shortcut.GetType();
     t.InvokeMember("TargetPath",BindingFlags.SetProperty,null,shortcut,new object[]{target});
     t.InvokeMember("WorkingDirectory",BindingFlags.SetProperty,null,shortcut,new object[]{folder});
     t.InvokeMember("Save",BindingFlags.InvokeMethod,null,shortcut,null);
     Process.Start(new ProcessStartInfo(target){UseShellExecute=true});Close();
    }catch(Exception ex){Fail(ex);}finally{client.Dispose();}
   };
   client.DownloadFileAsync(new Uri(Url),temp);
  }catch(Exception e){Fail(e);}
 }
 void Fail(Exception e){MessageBox.Show(this,e.Message,"Instalação Mu Rising",MessageBoxButtons.OK,MessageBoxIcon.Error);Close();}
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.Run(new Setup());}
}

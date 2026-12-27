using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;

class Launcher {
 static HttpListener listener;
 static string dataDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MURisingLauncher");
 static string settingsFile=Path.Combine(dataDir,"settings.json");
 static Dictionary<string,object> cfg=new Dictionary<string,object>{{"language","pt"},{"modsDir",""},{"gameDir",""},{"executable",""},{"installBackup",""},{"nativeBundle",""},{"cardsBundle",""},{"bonusBundle",""}};
 static object gate=new object();
 static Dictionary<string,object> job=new Dictionary<string,object>{{"state","idle"},{"percent",0},{"error",""}};
 const string Version="1.3.0";
 const string DiscordUrl="";
 static Dictionary<string,object> updateInfo=null;
 static string updateState="idle",updateError="";
 static int updatePercent=0;
 static Process browserProcess;
 static string AppDir(){return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);}
 static object CheckUpdate(){
  string local=Path.Combine(AppDir(),"Mu-Rising.update.json");
  string feedFile=Path.Combine(AppDir(),"Mu-Rising.update-feed.txt");
  string source=File.Exists(feedFile)?File.ReadAllText(feedFile).Trim():"";
  if(String.IsNullOrEmpty(source)&&File.Exists(local))source=local;
  if(String.IsNullOrEmpty(source))source=DistributionBase+"launcher-manifest.json";
  if(String.IsNullOrEmpty(source))return new {status="unconfigured",version=Version};
  string json;
  if(File.Exists(source))json=File.ReadAllText(source);
  else{
   var uri=new Uri(source);
   if(uri.Scheme!="https")throw new Exception("A fonte de atualizações deve usar HTTPS.");
   System.Net.ServicePointManager.SecurityProtocol=(System.Net.SecurityProtocolType)3072;
   using(var client=new WebClient())json=client.DownloadString(uri);
  }
  var info=Json().Deserialize<Dictionary<string,object>>(json);
  string version=Convert.ToString(info["version"]);
  if(new Version(version)<=new Version(Version))return new {status="current",version=Version};
  if(!info.ContainsKey("url")||!info.ContainsKey("sha256"))throw new Exception("Manifesto de atualização incompleto.");
  string url=Convert.ToString(info["url"]);
  if(!File.Exists(url)){
   Uri resolved;
   if(!Uri.TryCreate(url,UriKind.Absolute,out resolved))resolved=File.Exists(source)?new Uri(new Uri(Path.GetFullPath(source)),url):new Uri(new Uri(source),url);
   if(resolved.Scheme!="https"&&resolved.Scheme!="file")throw new Exception("Endereço de atualização inválido.");
   url=resolved.IsFile?resolved.LocalPath:resolved.AbsoluteUri;
  }
  lock(gate){updateInfo=info;updateInfo["url"]=url;}
  return new {status="available",version=version,notes=info.ContainsKey("notes")?Convert.ToString(info["notes"]):""};
 }
 static void DownloadUpdate(){
  Dictionary<string,object> info;
  lock(gate){if(updateInfo==null)throw new Exception("Verifique as atualizações primeiro.");info=updateInfo;updateState="running";updatePercent=0;updateError="";}
  string folder=Path.Combine(Path.GetTempPath(),"MuRisingUpdate-"+Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(folder);string download=Path.Combine(folder,"Mu-Rising.new.exe");
  try{
   string url=Convert.ToString(info["url"]);
   if(File.Exists(url)){File.Copy(url,download);updatePercent=90;}
   else{
    System.Net.ServicePointManager.SecurityProtocol=(System.Net.SecurityProtocolType)3072;
    using(var client=new WebClient())
    using(var input=client.OpenRead(new Uri(url))){
     long length=0;Int64.TryParse(client.ResponseHeaders["Content-Length"],out length);
     long received=0;byte[] buffer=new byte[65536];
     using(var output=File.Create(download)){
      int count;while((count=input.Read(buffer,0,buffer.Length))>0){
       output.Write(buffer,0,count);received+=count;
       if(length>0)lock(gate){updatePercent=(int)Math.Min(90,received*90.0/length);}
      }
     }
    }
   }
   string actual;
   using(var hash=System.Security.Cryptography.SHA256.Create())using(var file=File.OpenRead(download))actual=BitConverter.ToString(hash.ComputeHash(file)).Replace("-","").ToLowerInvariant();
   if(!String.Equals(actual,Convert.ToString(info["sha256"]).Trim(),StringComparison.OrdinalIgnoreCase))throw new Exception("O arquivo de atualização não corresponde ao manifesto.");
   string helper=Path.Combine(folder,"MuRisingUpdater.exe");string target=Assembly.GetExecutingAssembly().Location;
   File.Copy(target,helper);
   var psi=new ProcessStartInfo(helper,"--apply-update "+Process.GetCurrentProcess().Id+" \""+download+"\" \""+target+"\"");
   psi.UseShellExecute=false;Process.Start(psi);
   lock(gate){updatePercent=100;updateState="ready";}
  }catch(Exception e){lock(gate){updateState="error";updateError=e.Message;}throw;}
 }
 static void ApplyUpdate(string[] args){
  try{
   int pid=Int32.Parse(args[1]);try{using(var parent=Process.GetProcessById(pid))parent.WaitForExit();}catch(ArgumentException){}
   string source=args[2],target=args[3];
   File.Copy(target,target+".previous",true);File.Copy(source,target,true);
   Process.Start(new ProcessStartInfo(target){UseShellExecute=true});
  }catch(Exception e){MessageBox.Show(e.Message,"Atualização Mu Rising",MessageBoxButtons.OK,MessageBoxIcon.Error);}
 }
 
 
 static string nativeError="";
 static bool NativeName(string name){
  return name.Equals("MuRising.Core.dll",StringComparison.OrdinalIgnoreCase)||name.Equals("MuRising.Interface.dll",StringComparison.OrdinalIgnoreCase)||name.Equals("MuRising.Protocol.dll",StringComparison.OrdinalIgnoreCase);
 }
 static void InstallNative(string game){
  string dir=Path.Combine(game,"BepInEx","plugins");Directory.CreateDirectory(dir);
  using(var stream=OpenPackage("native-plugins.zip"))
  using(var archive=new System.IO.Compression.ZipArchive(stream,System.IO.Compression.ZipArchiveMode.Read)){
   foreach(var entry in archive.Entries){
    if(!NativeName(entry.FullName))continue;
    string target=Path.Combine(dir,entry.FullName);
    if(File.Exists(target+".disabled")&&!File.Exists(target))target+=".disabled";
    byte[] data;
    using(var input=entry.Open())using(var mem=new MemoryStream()){input.CopyTo(mem);data=mem.ToArray();}
    if(File.Exists(target)){
     byte[] current=File.ReadAllBytes(target);
     if(current.SequenceEqual(data))continue;
     string backup=Path.Combine(dataDir,"Backups","Native",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"),Path.GetFileName(target));
     Directory.CreateDirectory(Path.GetDirectoryName(backup));File.Copy(target,backup,false);
    }
    File.WriteAllBytes(target,data);
   }
  }
  cfg["nativeBundle"]=PackageVersion("native-plugins.zip");
 }

 static void InstallCards(string game){
  string dir=Path.Combine(game,"BepInEx","plugins","capture-cards");Directory.CreateDirectory(dir);
  using(var stream=OpenPackage("capture-cards.zip"))
  using(var archive=new System.IO.Compression.ZipArchive(stream,System.IO.Compression.ZipArchiveMode.Read)){
   foreach(var entry in archive.Entries){
    if(Path.GetFileName(entry.FullName)!=entry.FullName||!entry.FullName.EndsWith(".png",StringComparison.OrdinalIgnoreCase))continue;
    string target=Path.Combine(dir,entry.FullName);
    if(File.Exists(target)){
     string backup=Path.Combine(dataDir,"Backups","Cards",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"),entry.FullName);
     Directory.CreateDirectory(Path.GetDirectoryName(backup));File.Copy(target,backup,false);
    }
    using(var input=entry.Open())using(var output=File.Create(target)){input.CopyTo(output);}
   }
  }
  cfg["cardsBundle"]=PackageVersion("capture-cards.zip");
 }

 static void InstallBonus(string game){
  string dir=Path.Combine(game,"BepInEx","plugins","bonus-img");Directory.CreateDirectory(dir);
  using(var stream=OpenPackage("bonus-img.zip"))
  using(var archive=new System.IO.Compression.ZipArchive(stream,System.IO.Compression.ZipArchiveMode.Read)){
   foreach(var entry in archive.Entries){
    if(Path.GetFileName(entry.FullName)!=entry.FullName||!entry.FullName.EndsWith(".png",StringComparison.OrdinalIgnoreCase))continue;
    string target=Path.Combine(dir,entry.FullName);
    if(File.Exists(target)){
     string backup=Path.Combine(dataDir,"Backups","Bonus",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"),entry.FullName);
     Directory.CreateDirectory(Path.GetDirectoryName(backup));File.Copy(target,backup,false);
    }
    using(var input=entry.Open())using(var output=File.Create(target)){input.CopyTo(output);}
   }
  }
  cfg["bonusBundle"]=PackageVersion("bonus-img.zip");
 }
 static void SyncBonus(){
  try{
   string game=LocateGame();
   if(String.IsNullOrEmpty(game)||!Directory.Exists(Path.Combine(game,"BepInEx","core"))||!File.Exists(Path.Combine(game,"winhttp.dll")))return;
   if(S("bonusBundle")==PackageVersion("bonus-img.zip")&&String.Equals(S("gameDir"),game,StringComparison.OrdinalIgnoreCase))return;
   InstallBonus(game);Save();
  }catch(Exception e){nativeError=e.Message;}
 }

 static void SyncCards(){
  try{
   string game=LocateGame();
   if(String.IsNullOrEmpty(game)||!Directory.Exists(Path.Combine(game,"BepInEx","core"))||!File.Exists(Path.Combine(game,"winhttp.dll")))return;
   if(S("cardsBundle")==PackageVersion("capture-cards.zip")&&String.Equals(S("gameDir"),game,StringComparison.OrdinalIgnoreCase))return;
   InstallCards(game);Save();
  }catch(Exception e){nativeError=e.Message;}
 }

 static void SyncNative(){
  try{
   string game=LocateGame();
   if(String.IsNullOrEmpty(game)||!Directory.Exists(Path.Combine(game,"BepInEx","core"))||!File.Exists(Path.Combine(game,"winhttp.dll")))return;
   if(S("nativeBundle")==PackageVersion("native-plugins.zip")&&String.Equals(S("gameDir"),game,StringComparison.OrdinalIgnoreCase))return;
   InstallNative(game);cfg["gameDir"]=game;cfg["executable"]=FindGame(game);cfg["modsDir"]=Path.Combine(game,"BepInEx","plugins");Save();
  }catch(Exception e){nativeError=e.Message;}
 }

 const string DistributionBase="https://raw.githubusercontent.com/fragmentado95/mu-rising-updates/launcher-distribution/launcher-v2/";
 static object packageGate=new object();
 static Dictionary<string,object> packageManifest;
 static string HashFile(string file){
  using(var sha=System.Security.Cryptography.SHA256.Create())using(var input=File.OpenRead(file))
   return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant();
 }
 static Dictionary<string,object> Manifest(){
  lock(packageGate){
   if(packageManifest!=null)return packageManifest;
   string cache=Path.Combine(dataDir,"PackageCache");Directory.CreateDirectory(cache);
   string manifestFile=Path.Combine(cache,"packages-manifest.json"),json=null;
   try{
    System.Net.ServicePointManager.SecurityProtocol=(System.Net.SecurityProtocolType)3072;
    using(var client=new WebClient())json=client.DownloadString(DistributionBase+"packages-manifest.json");
    var parsed=Json().Deserialize<Dictionary<string,object>>(json);
    if(!parsed.ContainsKey("packages"))throw new Exception("Manifesto inválido.");
    File.WriteAllText(manifestFile,json);packageManifest=parsed;
   }catch{
    if(!File.Exists(manifestFile))throw new Exception("Não foi possível acessar os pacotes do GitHub.");
    packageManifest=Json().Deserialize<Dictionary<string,object>>(File.ReadAllText(manifestFile));
   }
   return packageManifest;
  }
 }
 static Dictionary<string,object> PackageInfo(string name){
  var packages=(Dictionary<string,object>)Manifest()["packages"];
  if(!packages.ContainsKey(name))throw new Exception("Pacote indisponível: "+name);
  return (Dictionary<string,object>)packages[name];
 }
 static string PackageVersion(string name){return Convert.ToString(PackageInfo(name)["version"]);}
 static Stream OpenPackage(string name){
  lock(packageGate){
   var info=PackageInfo(name);string expected=Convert.ToString(info["sha256"]);
   if(expected.Length!=64||expected.Any(c=>!Uri.IsHexDigit(c)))throw new Exception("Hash de pacote inválido.");
   string cache=Path.Combine(dataDir,"PackageCache");Directory.CreateDirectory(cache);
   string file=Path.Combine(cache,expected+".zip");
   if(File.Exists(file)&&HashFile(file)==expected)return File.OpenRead(file);
   string temp=file+".partial";
   try{
    using(var output=File.Create(temp)){
     var parts=(System.Collections.IEnumerable)info["parts"];
     foreach(object item in parts){
      var part=(Dictionary<string,object>)item;
      string relative=Convert.ToString(part["url"]);
      var uri=new Uri(new Uri(DistributionBase),relative);
      if(uri.Scheme!="https"||uri.Host!="raw.githubusercontent.com")throw new Exception("Endereço de pacote inválido.");
      using(var client=new WebClient())using(var input=client.OpenRead(uri)){input.CopyTo(output);}
     }
    }
    if(HashFile(temp)!=expected)throw new Exception("O pacote recebido não corresponde ao manifesto.");
    if(File.Exists(file))File.Delete(file);File.Move(temp,file);
   }catch{if(File.Exists(temp))File.Delete(temp);throw;}
   return File.OpenRead(file);
  }
 }

 static string S(string k){return Convert.ToString(cfg[k]);}
 static JavaScriptSerializer Json(){return new JavaScriptSerializer(){MaxJsonLength=2000000};}
 static void Save(){Directory.CreateDirectory(dataDir);File.WriteAllText(settingsFile,Json().Serialize(cfg));}
 static void Load(){
  try{
   if(File.Exists(settingsFile)){
    var d=Json().Deserialize<Dictionary<string,object>>(File.ReadAllText(settingsFile));
    foreach(var k in cfg.Keys.ToArray())if(d.ContainsKey(k)&&d[k] is string)cfg[k]=d[k];
    if(String.IsNullOrEmpty(S("modsDir"))&&!String.IsNullOrEmpty(S("gameDir"))){
     string m=Path.Combine(S("gameDir"),"Mods");if(Directory.Exists(m))cfg["modsDir"]=m;
    }
   }
  }catch{}
 }
 static bool IsPluginFolder(string dir){
  string name=Path.GetFileName(dir.TrimEnd('\\','/'));
  return String.Equals(name,"Mods",StringComparison.OrdinalIgnoreCase)||String.Equals(name,"plugins",StringComparison.OrdinalIgnoreCase);
 }
 static object[] Mods(){
  string dir=S("modsDir");
  if(String.IsNullOrEmpty(dir)||!Directory.Exists(dir))return new object[0];
  return Directory.GetFiles(dir).Where(f=>f.EndsWith(".dll",StringComparison.OrdinalIgnoreCase)||f.EndsWith(".dll.disabled",StringComparison.OrdinalIgnoreCase)).Where(f=>!NativeName(Path.GetFileName(f).Replace(".disabled",""))).Select(f=>new {name=Path.GetFileName(f).EndsWith(".disabled",StringComparison.OrdinalIgnoreCase)?Path.GetFileName(f).Substring(0,Path.GetFileName(f).Length-9):Path.GetFileName(f),enabled=!f.EndsWith(".disabled",StringComparison.OrdinalIgnoreCase),native=NativeName(Path.GetFileName(f).Replace(".disabled",""))}).Cast<object>().ToArray();
 }
 static void Reply(HttpListenerContext c,int code,object obj){
  byte[] b=Encoding.UTF8.GetBytes(Json().Serialize(obj));c.Response.StatusCode=code;c.Response.ContentType="application/json; charset=utf-8";c.Response.OutputStream.Write(b,0,b.Length);
 }
 static string ChooseFolder(string description,bool create){
  string result="";
  var thread=new Thread(()=>{
   using(var dialog=new FolderBrowserDialog()){
    dialog.Description=description;
    dialog.ShowNewFolderButton=create;
    if(Directory.Exists(S("modsDir")))dialog.SelectedPath=S("modsDir");
    if(dialog.ShowDialog()==DialogResult.OK)result=dialog.SelectedPath;
   }
  });
  thread.SetApartmentState(ApartmentState.STA);thread.Start();thread.Join();return result;
 }
 static string GameExe(){
  if(File.Exists(S("executable")))return S("executable");
  if(String.IsNullOrEmpty(S("modsDir")))return "";
  var parent=Directory.GetParent(S("modsDir"));if(parent==null)return "";
  foreach(string name in new[]{"VRising.exe","V Rising.exe"}){
   string f=Path.Combine(parent.FullName,name);if(File.Exists(f))return f;
  }
  return "";
 }


 static string FindGame(string dir){
  foreach(string name in new[]{"VRising.exe","V Rising.exe","VRisingServer.exe"}){
   string f=Path.Combine(dir,name);if(File.Exists(f))return f;
  }
  return "";
 }
 static bool LoaderInstalled(){
  string dir=S("gameDir");
  return !String.IsNullOrEmpty(dir)&&Directory.Exists(Path.Combine(dir,"BepInEx","core"))&&File.Exists(Path.Combine(dir,"winhttp.dll"));
 }

 static string LocateGame(){
  var candidates=new List<string>();
  if(!String.IsNullOrEmpty(S("gameDir")))candidates.Add(S("gameDir"));
  var steamRoots=new List<string>();
  try{
   using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam")){
    if(key!=null){string root=Convert.ToString(key.GetValue("SteamPath"));if(!String.IsNullOrEmpty(root))steamRoots.Add(root);}
   }
  }catch{}
  string pf=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
  if(!String.IsNullOrEmpty(pf))steamRoots.Add(Path.Combine(pf,"Steam"));
  foreach(string root in steamRoots.Distinct(StringComparer.OrdinalIgnoreCase).ToArray()){
   string vdf=Path.Combine(root,"steamapps","libraryfolders.vdf");
   try{
    if(File.Exists(vdf)){
     string content=File.ReadAllText(vdf);
     foreach(System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(content,@"""path""\s*""([^""]+)""")){
      string library=m.Groups[1].Value.Replace(@"\\",@"\");
      if(Directory.Exists(library))steamRoots.Add(library);
     }
    }
   }catch{}
  }
  foreach(string root in steamRoots){
   candidates.Add(Path.Combine(root,"steamapps","common","VRising"));
   candidates.Add(Path.Combine(root,"steamapps","common","VRisingDedicatedServer"));
   candidates.Add(Path.Combine(root,"steamapps","common","V Rising"));
  }
  foreach(string dir in candidates){
   try{if(Directory.Exists(dir)&&!String.IsNullOrEmpty(FindGame(dir)))return Path.GetFullPath(dir);}catch{}
  }
  return "";
 }
 static void Install(){
  string dir=LocateGame();
  if(String.IsNullOrEmpty(dir))throw new Exception("V Rising não encontrado nas bibliotecas da Steam. Instale o jogo pela Steam e tente novamente.");
  string exe=FindGame(dir);
  if(String.IsNullOrEmpty(exe))throw new Exception("Selecione a pasta que contém VRising.exe ou VRisingServer.exe.");
  string temp=Path.Combine(Path.GetTempPath(),"MuRising-"+Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(temp);
  lock(gate){job=new Dictionary<string,object>{{"state","running"},{"percent",0},{"error",""}};}
  try{
   string zip=Path.Combine(temp,"pack.zip"),unpacked=Path.Combine(temp,"unpacked");
   using(var package=OpenPackage("bepinex-pack.zip"))
   using(var output=File.Create(zip)){package.CopyTo(output);}
   lock(gate){job["percent"]=60;}
   System.IO.Compression.ZipFile.ExtractToDirectory(zip,unpacked);
   string pack=Path.Combine(unpacked,"BepInExPack_V_Rising");
   if(!Directory.Exists(pack))throw new Exception("Formato inesperado do pacote BepInEx.");
   string backup=Path.Combine(dataDir,"Backups",DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
   string[] files=Directory.GetFiles(pack,"*",SearchOption.AllDirectories);
   foreach(string file in files){
    string rel=file.Substring(pack.Length+1),target=Path.Combine(dir,rel);
    if(File.Exists(target)){
     string saved=Path.Combine(backup,rel);Directory.CreateDirectory(Path.GetDirectoryName(saved));File.Copy(target,saved,false);
    }
    Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(file,target,true);
   }
   InstallNative(dir);InstallCards(dir);InstallBonus(dir);
   lock(gate){
    cfg["gameDir"]=dir;cfg["executable"]=exe;cfg["modsDir"]=Path.Combine(dir,"BepInEx","plugins");cfg["installBackup"]=Directory.Exists(backup)?backup:"";Save();
    job["state"]="complete";job["percent"]=100;
   }
  }catch(Exception e){lock(gate){job["state"]="error";job["error"]=e.Message;}throw;}
  finally{try{Directory.Delete(temp,true);}catch{}}
 }

 static bool CommunityName(string name){
  return name.Equals("RetroCamera.dll",StringComparison.OrdinalIgnoreCase)||name.Equals("murisingautocontinue.dll",StringComparison.OrdinalIgnoreCase);
 }
 static void InstallCommunity(string name){
  if(!CommunityName(name))throw new Exception("Plugin não encontrado.");
  string game=LocateGame();
  if(String.IsNullOrEmpty(game)||!Directory.Exists(Path.Combine(game,"BepInEx","core"))||!File.Exists(Path.Combine(game,"winhttp.dll")))throw new Exception("Instale o BepInEx primeiro.");
  string dir=Path.Combine(game,"BepInEx","plugins");Directory.CreateDirectory(dir);
  string target=Path.Combine(dir,name);
  if(File.Exists(target)||File.Exists(target+".disabled"))throw new Exception("Plugin já instalado.");
  using(var stream=OpenPackage("community-plugins.zip"))
  using(var archive=new System.IO.Compression.ZipArchive(stream,System.IO.Compression.ZipArchiveMode.Read)){
   var entry=archive.GetEntry("PLUGINS ORIGINAIS/"+name);
   if(entry==null)throw new Exception("Plugin não encontrado no pacote.");
   using(var input=entry.Open())using(var output=File.Create(target)){input.CopyTo(output);}
  }
  cfg["gameDir"]=game;cfg["executable"]=FindGame(game);cfg["modsDir"]=dir;Save();
 }
 static void Handle(HttpListenerContext c){
  try{
   string route=c.Request.Url.AbsolutePath;
   if(route.StartsWith("/api/")){
    if(route=="/api/state"&&c.Request.HttpMethod=="GET"){
     lock(gate){Reply(c,200,new {config=new {language=S("language"),modsDir=S("modsDir")},mods=Mods(),job=job,loaderInstalled=LoaderInstalled(),installed=LoaderInstalled()&&!String.IsNullOrEmpty(GameExe()),version=Version,discord=DiscordUrl,nativeError=nativeError});}return;
    }
    if(c.Request.HttpMethod!="POST"){Reply(c,405,new {error="Method not allowed"});return;}
    string body;using(var reader=new StreamReader(c.Request.InputStream,Encoding.UTF8)){body=reader.ReadToEnd();}
    var d=String.IsNullOrWhiteSpace(body)?new Dictionary<string,object>():Json().Deserialize<Dictionary<string,object>>(body);
    if(route=="/api/install"){
     lock(gate){if(Convert.ToString(job["state"])=="running")throw new Exception("Instalação em andamento.");}
     Install();lock(gate){Reply(c,200,new {ok=true,installed=!String.IsNullOrEmpty(GameExe())});}return;
    }
    if(route=="/api/language"){
     lock(gate){cfg["language"]=d.ContainsKey("language")&&Convert.ToString(d["language"])=="en"?"en":"pt";Save();}
     Reply(c,200,new {ok=true});return;
    }
    if(route=="/api/folder"){
     string folder=ChooseFolder("Selecione a pasta Mods / Select the Mods folder",false);
     if(!String.IsNullOrEmpty(folder)){
      if(!IsPluginFolder(folder))throw new Exception("Selecione a pasta BepInEx/plugins ou Mods.");
      lock(gate){cfg["modsDir"]=folder;Save();}
     }
     Reply(c,200,new {ok=true,selected=!String.IsNullOrEmpty(folder)});return;
    }
    if(route=="/api/uninstall"){
     lock(gate){
      string game=LocateGame();
      if(String.IsNullOrEmpty(game))throw new Exception("V Rising não encontrado nas bibliotecas da Steam.");
      string backup=Path.Combine(game,"MuRising-backup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
      Directory.CreateDirectory(backup);
      string loader=Path.Combine(game,"BepInEx");
      if(Directory.Exists(loader))Directory.Move(loader,Path.Combine(backup,"BepInEx"));
      using(var stream=OpenPackage("bepinex-pack.zip"))
      using(var archive=new System.IO.Compression.ZipArchive(stream,System.IO.Compression.ZipArchiveMode.Read)){
       const string prefix="BepInExPack_V_Rising/";
       foreach(var entry in archive.Entries){
        if(!entry.FullName.StartsWith(prefix,StringComparison.Ordinal)||entry.FullName.EndsWith("/"))continue;
        string rel=entry.FullName.Substring(prefix.Length).Replace('/',Path.DirectorySeparatorChar);
        if(rel.StartsWith("BepInEx"+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))continue;
        string file=Path.Combine(game,rel);
        if(!File.Exists(file))continue;
        string saved=Path.Combine(backup,rel);Directory.CreateDirectory(Path.GetDirectoryName(saved));File.Move(file,saved);
       }
      }
      string prior=S("installBackup");
      if(!String.IsNullOrEmpty(prior)&&Directory.Exists(prior)){
       foreach(string file in Directory.GetFiles(prior,"*",SearchOption.AllDirectories)){
        string rel=file.Substring(prior.Length+1);
        if(rel.StartsWith("BepInEx"+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))continue;
        string target=Path.Combine(game,rel);
        if(!File.Exists(target)){Directory.CreateDirectory(Path.GetDirectoryName(target));File.Copy(file,target,false);}
       }
      }
      cfg["modsDir"]="";cfg["installBackup"]="";cfg["nativeBundle"]="";cfg["cardsBundle"]="";cfg["bonusBundle"]="";cfg["gameDir"]=game;cfg["executable"]=FindGame(game);Save();
      job=new Dictionary<string,object>{{"state","idle"},{"percent",0},{"error",""}};
      Reply(c,200,new {ok=true,backup=backup});
     }return;
    }
    if(route=="/api/check"){Reply(c,200,CheckUpdate());return;}
    if(route=="/api/update-status"){lock(gate){Reply(c,200,new {state=updateState,percent=updatePercent,error=updateError});}return;}
    if(route=="/api/update"){
     DownloadUpdate();Reply(c,200,new {ok=true});
     ThreadPool.QueueUserWorkItem(_=>{Thread.Sleep(1000);try{if(browserProcess!=null&&!browserProcess.HasExited){if(!browserProcess.CloseMainWindow())browserProcess.Kill();}}catch{}});
     return;
    }
    if(route=="/api/play"){
     string exe=GameExe();if(String.IsNullOrEmpty(exe))throw new Exception("Localize a pasta Mods do jogo primeiro.");
     var p=new ProcessStartInfo("steam://rungameid/1604030");p.UseShellExecute=true;Process.Start(p);
     Reply(c,200,new {ok=true});return;
    }
    if(route=="/api/community-install"){
     string name=d.ContainsKey("name")?Convert.ToString(d["name"]):"";lock(gate){InstallCommunity(name);}
     Reply(c,200,new {ok=true});return;
    }
    if(route=="/api/remove-mod"){
     string name=d.ContainsKey("name")?Convert.ToString(d["name"]):"";
     if(String.IsNullOrEmpty(S("modsDir"))||String.IsNullOrEmpty(name)||Path.GetFileName(name)!=name||!name.EndsWith(".dll",StringComparison.OrdinalIgnoreCase))throw new Exception("Mod não encontrado.");
     string file=Path.Combine(S("modsDir"),name);
     if(!File.Exists(file))file+=".disabled";
     if(!File.Exists(file))throw new Exception("Mod não encontrado.");
     string backup=Path.Combine(dataDir,"Backups","Plugins",Guid.NewGuid().ToString("N"));
     Directory.CreateDirectory(backup);File.Move(file,Path.Combine(backup,Path.GetFileName(file)));
     Reply(c,200,new {ok=true,backup=backup});return;
    }
    if(route=="/api/mod"){
     string name=d.ContainsKey("name")?Convert.ToString(d["name"]):"";
     if(String.IsNullOrEmpty(S("modsDir"))||String.IsNullOrEmpty(name)||Path.GetFileName(name)!=name||!name.EndsWith(".dll",StringComparison.OrdinalIgnoreCase))throw new Exception("Mod não encontrado.");
     string f=Path.Combine(S("modsDir"),name);
     if(File.Exists(f))File.Move(f,f+".disabled");else if(File.Exists(f+".disabled"))File.Move(f+".disabled",f);else throw new Exception("Mod não encontrado.");
     Reply(c,200,new {ok=true});return;
    }
    Reply(c,404,new {error="Not found"});return;
   }
   var assets=new Dictionary<string,string>{{"/","index.html"},{"/style.css","style.css"},{"/app.js","app.js"},{"/knight.jpg","knight.jpg"},{"/mu-logo.png","mu-logo.png"},{"/crown-imperial.svg","crown-imperial.svg"},{"/news-scroll.svg","news-scroll.svg"}};
   if(!assets.ContainsKey(route)){c.Response.StatusCode=404;return;}
   string asset=assets[route];
   c.Response.ContentType=asset.EndsWith(".html")?"text/html; charset=utf-8":asset.EndsWith(".css")?"text/css; charset=utf-8":asset.EndsWith(".js")?"text/javascript; charset=utf-8":asset.EndsWith(".png")?"image/png":asset.EndsWith(".svg")?"image/svg+xml":"image/jpeg";
   using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(asset)){stream.CopyTo(c.Response.OutputStream);}
  }catch(Exception e){try{Reply(c,400,new {error=e.Message});}catch{}}
  finally{try{c.Response.Close();}catch{}}
 }
 static void Listen(){
  while(listener.IsListening){try{var c=listener.GetContext();ThreadPool.QueueUserWorkItem(_=>Handle(c));}catch{break;}}
 }
 [STAThread] static void Main(string[] args){
  if(args.Length==4&&args[0]=="--apply-update"){ApplyUpdate(args);return;}
  bool created;
  using(var mutex=new Mutex(true,"Local\\MURisingLauncherApp",out created)){
   if(!created){MessageBox.Show("O launcher já está aberto.","Mu Rising");return;}
   try{Run();}catch(Exception e){MessageBox.Show(e.Message,"Mu Rising",MessageBoxButtons.OK,MessageBoxIcon.Error);}
  }
 }
 static void Run(){
  Load();
  ThreadPool.QueueUserWorkItem(_=>{try{SyncNative();SyncCards();SyncBonus();}catch(Exception e){nativeError=e.Message;}});
  var tcp=new TcpListener(IPAddress.Loopback,0);tcp.Start();int port=((IPEndPoint)tcp.LocalEndpoint).Port;tcp.Stop();
  listener=new HttpListener();listener.Prefixes.Add("http://127.0.0.1:"+port+"/");listener.Start();
  var thread=new Thread(Listen);thread.IsBackground=true;thread.Start();
  string edge=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Microsoft","Edge","Application","msedge.exe");
  if(!File.Exists(edge))edge=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Microsoft","Edge","Application","msedge.exe");
  try{
   if(!File.Exists(edge))throw new Exception("Microsoft Edge não encontrado.");
   Directory.CreateDirectory(dataDir);
   var psi=new ProcessStartInfo(edge,"--user-data-dir=\""+Path.Combine(dataDir,"WindowProfile")+"\" --no-first-run --no-default-browser-check --app=http://127.0.0.1:"+port+"/ --window-size=1000,620");
   psi.UseShellExecute=false;
   using(var browser=Process.Start(psi)){browserProcess=browser;browser.WaitForExit();}
  }finally{listener.Stop();listener.Close();}
 }
}

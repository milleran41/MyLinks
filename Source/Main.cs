using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly:AssemblyTitle("LinkVault Portable")]
[assembly:AssemblyCompany("CodeWerk Studio")]
[assembly:AssemblyVersion("0.11.0.0")]
class Vault:Form {
 const string Home="https://linkvault.invalid/index.html";
 static string data=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LinkVault_Data");
 WebView2 web=new WebView2{Dock=DockStyle.Fill};
 CoreWebView2Environment env;
 static bool Valid(string input){
  Uri u;return Uri.TryCreate(input,UriKind.Absolute,out u)&&(u.Scheme=="https"||u.Scheme=="http")&&u.UserInfo.Length==0&&!String.IsNullOrEmpty(u.Host)&&u.Host!="linkvault.invalid";
 }
 static void Browse(string url){
  if(!Valid(url))return;
  try{Process.Start(new ProcessStartInfo(new Uri(url).AbsoluteUri){UseShellExecute=true});}catch(Exception e){MessageBox.Show(e.Message,"LinkVault");}
 }
 public Vault(){
  Text="LinkVault Portable  •  CodeWerk Studio";Width=1280;Height=830;MinimumSize=new Size(780,480);
  StartPosition=FormStartPosition.CenterScreen;Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  Controls.Add(web);Shown+=Start;
 }
 async void Start(object s,EventArgs args){
  try{
   env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(data,"Profile"));
   await web.EnsureCoreWebView2Async(env);
   var w=web.CoreWebView2;
   w.Settings.AreHostObjectsAllowed=false;w.Settings.AreDevToolsEnabled=false;
   w.Settings.AreDefaultContextMenusEnabled=true;
   web.AllowExternalDrop=false;
   w.AddWebResourceRequestedFilter(Home,CoreWebView2WebResourceContext.Document);
   w.WebResourceRequested+=(o,e)=>{
    if(e.Request.Uri==Home)e.Response=env.CreateWebResourceResponse(Assembly.GetExecutingAssembly().GetManifestResourceStream("app"),200,"OK","Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\nContent-Security-Policy: default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src data: blob:; frame-ancestors 'none'; base-uri 'none'");
   };
   w.NavigationStarting+=(o,e)=>{if(e.Uri!=Home)e.Cancel=true;};
   w.NewWindowRequested+=(o,e)=>{e.Handled=true;Browse(e.Uri);};
   w.WebMessageReceived+=Message;
   w.Navigate(Home);
  }catch(Exception e){MessageBox.Show("LinkVault • Microsoft Edge WebView2 Runtime\n"+e.Message,Text);Close();}
 }
 async void Message(object sender,CoreWebView2WebMessageReceivedEventArgs e){
  if(e.Source!=Home)return;
  string[] a=e.TryGetWebMessageAsString().Split(new[]{'|'},4);
  if(a.Length!=4||!Regex.IsMatch(a[0],@"^\d+$"))return;
  if(a[1]=="preview"){if(Valid(a[3]))Preview(a[3],a[2]);return;}
  if(a[1]=="folder"){Process.Start("explorer.exe","\""+data+"\"");return;}
  string answer;
  try{answer=await Task.Run(()=>Files.Disk(a[1],a[2],a[3]));}catch{answer="error";}
  if(!IsDisposed&&web.CoreWebView2!=null)web.CoreWebView2.PostWebMessageAsString(a[0]+"|"+answer);
 }
 async void Preview(string url,string label){
  var f=new Form{Text="LinkVault  •  "+url,Width=1100,Height=760,StartPosition=FormStartPosition.CenterParent,Icon=Icon,KeyPreview=true};
  var v=new WebView2{Dock=DockStyle.Fill};
  var bar=new Panel{Dock=DockStyle.Top,Height=42,Padding=new Padding(6)};
  var address=new TextBox{ReadOnly=true,Dock=DockStyle.Fill,Text=url};
  var open=new Button{Text=label,Dock=DockStyle.Right,AutoSize=true};
  open.Click+=(a,b)=>Browse(address.Text);
  bar.Controls.Add(address);bar.Controls.Add(open);
  f.Controls.Add(v);f.Controls.Add(bar);f.KeyDown+=(a,b)=>{if(b.KeyCode==Keys.Escape)f.Close();};
  f.Show(this);
  try{
   var opts=env.CreateCoreWebView2ControllerOptions();opts.ProfileName="LinkPreview";opts.IsInPrivateModeEnabled=true;
   await v.EnsureCoreWebView2Async(env,opts);
   if(f.IsDisposed)return;
   var w=v.CoreWebView2;
   w.Settings.IsWebMessageEnabled=false;w.Settings.AreHostObjectsAllowed=false;
   w.PermissionRequested+=(a,b)=>b.State=CoreWebView2PermissionState.Deny;
   w.DownloadStarting+=(a,b)=>b.Cancel=true;
   w.NewWindowRequested+=(a,b)=>b.Handled=true;
   w.NavigationStarting+=(a,b)=>{if(!Valid(b.Uri))b.Cancel=true;};
   w.SourceChanged+=(a,b)=>{address.Text=w.Source;f.Text="LinkVault  •  "+w.Source;};
   w.Navigate(url);
  }catch(Exception e){if(!f.IsDisposed){MessageBox.Show(e.Message,Text);f.Close();}}
 }
 [STAThread] static void Main(){
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  try{Directory.CreateDirectory(data);using(var guard=File.Open(Path.Combine(data,"session.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))Application.Run(new Vault());}
  catch(Exception e){MessageBox.Show(e.Message,"LinkVault Portable");}
 }
}

static class Files {
 internal static string data=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"LinkVault_Data");
 internal static string Disk(string op,string name,string payload){
  bool writable=name=="links.compact.json"||name=="links.compact.previous.json";
  if(!writable&&name!="links.json"&&name!="LinkVault_data.json")throw new IOException();
  string dir=data;
  string path=Path.Combine(dir,name);
  if(op=="read"||op=="stat"){
   if(!File.Exists(path))return "missing";
   var file=new FileInfo(path);
   string stamp=new DateTimeOffset(file.LastWriteTimeUtc).ToUnixTimeMilliseconds().ToString();
   return "ok|"+stamp+"|"+(op=="stat"?"":Convert.ToBase64String(File.ReadAllBytes(path)));
  }
  if(op!="write"||!writable)throw new IOException();
  Directory.CreateDirectory(dir);
  string temp=Path.Combine(dir,Guid.NewGuid().ToString("N")+".tmp");
  try{
   File.WriteAllBytes(temp,Convert.FromBase64String(payload));
   if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
  }finally{if(File.Exists(temp))File.Delete(temp);}
  return "ok";
 }
}

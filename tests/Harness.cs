using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
static class Harness {
 static string log=Path.Combine(Program.Data,"tests.log");
 static void Print(string s){File.AppendAllText(log,s+"\r\n");}
 static void Check(bool b,string name){if(!b)throw new Exception("Fail: "+name); Print("OK "+name);}
 static async Task<string> Eval(Host h,string s){return await h.web.CoreWebView2.ExecuteScriptAsync(s);}
 static async Task Ready(Host h){
    h.Show();
    for(int i=0;i<125;i++){
        await Task.Delay(120);
        if(h.fault!=null)throw new Exception(h.fault);
        if(h.web.CoreWebView2!=null&&await Eval(h,"!!document.querySelector('#badge') && document.querySelector('#badge').textContent.length>1")=="true"){
            Print(await Eval(h,"[document.querySelector('#badge').textContent,innerWidth,innerHeight,document.querySelector('canvas').width,document.querySelector('#status').innerText]"));return;
        }
    }
    if(h.web.CoreWebView2!=null)Print(await Eval(h,"[location.href.slice(0,100),document.body.innerText,document.readyState]"));
    throw new Exception("WebView start failed");
 }
 public static void Run(){
    File.WriteAllText(log,"start\n");
    Application.Idle+=Start; Application.Run();
 }
 static async void Start(object sender,EventArgs ev){
    Application.Idle-=Start;
    try{
        Check(Program.Parse(new[]{"/c"})&&Program.Role=="config","configuration command");
        Check(Program.Parse(new[]{"/S"})&&Program.Role=="saver","full screen command");
        Check(!Program.Parse(new[]{"/p","0"}),"reject invalid parent");
        Check(Prefs.Parse("-1|0|10|1")==null&&Prefs.Parse("8|30|10|0")==null,"preference validation");
        new Prefs().Save();
        using(var h=new Host("config",IntPtr.Zero,Screen.PrimaryScreen,true)){
            await Ready(h);
            h.web.CoreWebView2.IsMuted=true;
            await Task.Delay(420);
            using(var f=File.Create(Path.Combine(Program.Data,"window.png")))await h.web.CoreWebView2.CapturePreviewAsync(Microsoft.Web.WebView2.Core.CoreWebView2CapturePreviewImageFormat.Png,f);
            Check(await Eval(h,"document.querySelector('#mute').getAttribute('aria-checked')")=="\"true\"","muted default");
            string go="document.querySelector('#modes').children[3].click();document.querySelector('#mute').click();document.querySelector('#volume').value=46;document.querySelector('#volume').dispatchEvent(new Event('input'));";
            await Eval(h,go);
            await Task.Delay(550);
            Check(await Eval(h,"document.querySelector('#badge').textContent==='TIDAL FIELD'&&document.querySelector('#period').disabled&&document.querySelector('#val').textContent==='46%'")=="true","fixed Tidal Field and volume");
            Print(await Eval(h,"window.inspectMusic()"));
            Check(await Eval(h,"window.inspectMusic()[0]==='running' && Math.abs(window.inspectMusic()[1]-.414)<.002")=="true","volume controls the audio gain");
            await Eval(h,"document.getElementById('expand').click()");
            await Task.Delay(650);Check(h.expanded,"full screen preview");
            await Eval(h,"window.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape'}))");
            await Task.Delay(500);Check(!h.expanded,"resume settings");
            h.web.CoreWebView2.ExecuteScriptAsync("document.querySelector('#save').click()").GetAwaiter();
            await Task.Delay(450);
            var pref=Prefs.Load();
            Check(pref.mode==2 && pref.mute==0 && pref.volume==46,"save and load");
        }
        using(var h=new Host("config",IntPtr.Zero,Screen.PrimaryScreen,true)){
            await Ready(h);
            Check(await Eval(h,"document.querySelector('#badge').textContent==='TIDAL FIELD'&&document.querySelector('#volume').value==='46'")=="true","preference recall");
            h.web.CoreWebView2.ExecuteScriptAsync("document.querySelector('#modes').children[0].click();document.getElementById('mute').click();document.getElementById('seconds').value=5;document.getElementById('save').click()").GetAwaiter();
            await Task.Delay(550);
            var p=Prefs.Load();Check(p.mode==-1&&p.seconds==5&&p.mute==1,"save five second rotation");
        }
        using(var fake=new Form()){
            fake.StartPosition=FormStartPosition.Manual;fake.Location=new Point(-16000,-16000);fake.ClientSize=new Size(218,125);
            fake.ShowInTaskbar=false;fake.Show();
            Check(Program.Parse(new[]{"/p",fake.Handle.ToString()})&&Program.Role=="preview","Windows preview command");
            using(var h=new Host("preview",fake.Handle,Screen.PrimaryScreen,true)){
                await Ready(h);
                Check(Native.GetParent(h.Handle)==fake.Handle,"preview parent");
                Check(h.web.CoreWebView2.IsMuted&&h.Width==218&&h.Height==125,"silent child preview");
                fake.ClientSize=new Size(185,103);await Task.Delay(300);
                Check(h.Width==185&&h.Height==103,"preview resize");
                h.Close();
            }
        }
        using(var h=new Host("saver",IntPtr.Zero,Screen.PrimaryScreen,true)){
            await Ready(h); await Task.Delay(5480);
            Check(await Eval(h,"document.getElementById('badge').textContent==='DOWNPOUR' && getComputedStyle(document.querySelector('footer')).display==='none'")=="true","rotation in screen saver");
            h.web.CoreWebView2.ExecuteScriptAsync("window.dispatchEvent(new KeyboardEvent('keydown',{key:'a'}))").GetAwaiter();
            await Task.Delay(250);
            Check(h.IsDisposed,"key exits screen saver");
        }
        Print("PASS");
    }catch(Exception ex){Print(ex.ToString());Environment.ExitCode=1;}
    finally{Application.Exit();}
 }
}

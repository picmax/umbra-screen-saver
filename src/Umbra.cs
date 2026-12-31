using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly:AssemblyTitle("Umbra")]
[assembly:AssemblyProduct("Umbra Screen Saver")]
[assembly:AssemblyDescription("Umbra")]
[assembly:AssemblyVersion("1.0.0.0")]

static class Program {
    internal static string Data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"UmbraScreenSaver");
    internal static string Role;
    internal static IntPtr Parent;
    internal static byte[] Resource(string name) {
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using(var memory=new MemoryStream()){stream.CopyTo(memory);return memory.ToArray();}
    }
    internal static bool Parse(string[] args) {
        Role="config"; Parent=IntPtr.Zero;
        if(args.Length==0)return true;
        string key=args[0].Trim().ToLowerInvariant().TrimStart('/','-');
        string[] parts=key.Split(new char[]{':',' '},2);
        if(parts[0]=="s"){Role="saver";return true;}
        if(parts[0]!="c" && parts[0]!="p")return false;
        string h=parts.Length>1?parts[1]:(args.Length>1?args[1]:"");
        long value;
        if(long.TryParse(h,out value)&&value!=0)Parent=new IntPtr(value);
        if(parts[0]=="p"){Role="preview";return Parent!=IntPtr.Zero&&Native.IsWindow(Parent);}
        if(!Native.IsWindow(Parent))Parent=IntPtr.Zero;
        return true;
    }
    [STAThread] static void Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
#if TEST
        Data=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Sandbox");
#endif
        if(!Parse(args))return;
        try {
            Directory.CreateDirectory(Data);
            Run();
        }catch(Exception e){
#if TEST
            Console.Error.WriteLine(e);Environment.ExitCode=1;
#else
            if(Role=="config")MessageBox.Show("Umbra could not start.\n\n"+e.Message,"Umbra",MessageBoxButtons.OK,MessageBoxIcon.Error);
#endif
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Run(){
        CoreWebView2Environment.SetLoaderDllFolderPath(AppDomain.CurrentDomain.BaseDirectory);
#if TEST
        Harness.Run();
#else
        using(var main=new Host(Role,Parent,Screen.PrimaryScreen,true)) {
            if(Role=="config" && Parent!=IntPtr.Zero)main.ShowDialog(new Owner(Parent));
            else Application.Run(main);
        }
#endif
    }
}
class Owner:IWin32Window{
    internal Owner(IntPtr h){Handle=h;}
    public IntPtr Handle{get;private set;}
}
static class Native {
    [StructLayout(LayoutKind.Sequential)] internal struct Rect{public int left,top,right,bottom;}
    [DllImport("user32.dll")]internal static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")]internal static extern bool GetClientRect(IntPtr h,out Rect r);
    [DllImport("user32.dll")]internal static extern IntPtr SetParent(IntPtr child,IntPtr parent);
    [DllImport("user32.dll")]internal static extern IntPtr GetParent(IntPtr child);
    [DllImport("user32.dll")]internal static extern int GetWindowLongW(IntPtr h,int index);
    [DllImport("user32.dll")]internal static extern int SetWindowLongW(IntPtr h,int index,int value);
    [DllImport("user32.dll")]internal static extern bool MoveWindow(IntPtr h,int x,int y,int w,int height,bool repaint);
}
sealed class Prefs {
    internal int mode=-1,seconds=30,volume=30,mute=1;
    static string FileName { get{return Path.Combine(Program.Data,"settings.txt");} }
    internal static Prefs Parse(string text){
        string[] v=text.Trim().Split('|');
        int m,s,a,b;
        if(v.Length!=4||!int.TryParse(v[0],out m)||!int.TryParse(v[1],out s)||
           !int.TryParse(v[2],out a)||!int.TryParse(v[3],out b)||
           m< -1||m>3||s<5||s>3600||a<0||a>100||b<0||b>1)return null;
        return new Prefs{mode=m,seconds=s,volume=a,mute=b};
    }
    internal static Prefs Load(){
        try{return Parse(File.ReadAllText(FileName))??new Prefs();}catch(IOException){return new Prefs();}catch(UnauthorizedAccessException){return new Prefs();}
    }
    internal void Save(){
        string tmp=FileName+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(tmp,mode+"|"+seconds+"|"+volume+"|"+mute,Encoding.UTF8);
            if(File.Exists(FileName))File.Replace(tmp,FileName,null);else File.Move(tmp,FileName);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    internal string Json(string role,bool audio){
        return String.Format(CultureInfo.InvariantCulture,"{{role:'{0}',mode:{1},seconds:{2},volume:{3},muted:{4},audio:{5}}}",role,mode,seconds,volume,mute==1?"true":"false",audio?"true":"false");
    }
}

sealed class Host:Form{
    internal readonly WebView2 web;
    internal readonly string role;
    internal bool expanded;
    readonly bool primary;
    readonly IntPtr panel;
    readonly Timer monitor=new Timer{Interval=65};
    readonly Prefs settings=Prefs.Load();
    Point initial;
    Rectangle normal;
    Size lastPanel;
    int restarts;
    bool closing;
    static Task<CoreWebView2Environment> environment;
    internal static Host main;
    internal bool ScreenMode {get{return role=="saver"||expanded;}}
    protected override bool ShowWithoutActivation{get{
#if TEST
        return true;
#else
        return role=="preview"||!primary;
#endif
    }}
    internal Host(string kind,IntPtr parent,Screen screen,bool first) {
        role=kind; panel=parent;primary=first;
        if(primary)main=this;
        Text="Umbra";KeyPreview=true;StartPosition=FormStartPosition.Manual;
        BackColor=Color.FromArgb(10,17,16);AutoScaleMode=AutoScaleMode.None;
        ShowInTaskbar=role=="config";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        if(role=="config"){
            FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
            var area=parent==IntPtr.Zero?Screen.FromPoint(Cursor.Position).WorkingArea:Screen.FromHandle(parent).WorkingArea;
            float scale;
            using(var g=Graphics.FromHwnd(IntPtr.Zero))scale=g.DpiX/96f;
            ClientSize=new Size(Math.Min((int)(680*scale),area.Width-30),Math.Min((int)(622*scale),area.Height-65));
            Location=new Point(area.X+(area.Width-Width)/2,area.Y+(area.Height-Height)/2);
        }else{
            FormBorderStyle=FormBorderStyle.None;
            BackColor=Color.Black;
            if(role=="saver"){
                Bounds=screen.Bounds;
                TopMost=true;
            }
        }
        web=new WebView2{Dock=DockStyle.Fill,DefaultBackgroundColor=BackColor,AllowExternalDrop=false};
        Controls.Add(web);
        if(role=="preview"){
            var h=Handle;
            Native.SetWindowLongW(h,-16,(Native.GetWindowLongW(h,-16)&~unchecked((int)0x80000000))|0x40000000);
            Native.SetParent(h,panel);Fit();
        }
#if TEST
        if(role!="preview"){TopMost=false;ShowInTaskbar=false;Location=new Point(-12000,-12000);}
#endif
        monitor.Tick+=Tick;
        FormClosing+=(s,e)=>{closing=true;monitor.Stop();};
        FormClosed+=(s,e)=>{monitor.Dispose();if(primary)environment=null;};
    }
    void Fit(){
        Native.Rect rect;
        if(!Native.IsWindow(panel)||!Native.GetClientRect(panel,out rect)){Close();return;}
        var size=new Size(Math.Max(1,rect.right),Math.Max(1,rect.bottom));
        if(size!=lastPanel){lastPanel=size;Native.MoveWindow(Handle,0,0,size.Width,size.Height,true);}
    }
    void Tick(object sender,EventArgs e){
        if(role=="preview"){Fit();return;}
        if(!ScreenMode)return;
#if TEST
        Point p=initial;
#else
        Point p=Cursor.Position;
#endif
        if(Math.Abs(initial.X-p.X)>5 || Math.Abs(initial.Y-p.Y)>5)LeaveScreen();
    }
    protected override void OnKeyDown(KeyEventArgs e){
        if(ScreenMode){e.Handled=true;LeaveScreen();}else base.OnKeyDown(e);
    }
    protected override void OnMouseDown(MouseEventArgs e){
        if(ScreenMode)LeaveScreen();else base.OnMouseDown(e);
    }
    void LeaveScreen(){
        if(closing)return;
        if(role=="saver"){if(!main.IsDisposed)main.Close();return;}
        if(expanded){
            expanded=false;TopMost=false;
            FormBorderStyle=FormBorderStyle.FixedSingle;Bounds=normal;
            if(web.CoreWebView2!=null)web.CoreWebView2.ExecuteScriptAsync("window.setTest(false)");
        }
    }
    protected override void OnShown(EventArgs e){
        base.OnShown(e);
        initial=Cursor.Position;
        monitor.Start();
#if !TEST
        if(role=="saver"&&primary){
            foreach(var screen in Screen.AllScreens)if(!screen.Primary)
                new Host("saver",IntPtr.Zero,screen,false).Show(this);
            Activate();
        }
#endif
        OpenWeb();
    }
    string Page(){
        var page=Encoding.UTF8.GetString(Program.Resource("Umbra.html")).Replace("/*OPTIONS*/",settings.Json(role,primary && role!="preview"));
#if TEST
        page=page.Replace("function audioState(){", "window.inspectMusic=()=>[AC?AC.state:'off',master?master.gain.value:0];function audioState(){");
#endif
        return page;
    }
    internal string fault;
    async void OpenWeb(){
        try{
            if(environment==null){
                var options=new CoreWebView2EnvironmentOptions();
                options.AdditionalBrowserArguments="--autoplay-policy=no-user-gesture-required";
                environment=CoreWebView2Environment.CreateAsync(null,Path.Combine(Program.Data,"Runtime"),options);
            }
            var env=await environment;
            if(closing||IsDisposed)return;
            await web.EnsureCoreWebView2Async(env);
            if(closing||IsDisposed)return;
            var core=web.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.AreBrowserAcceleratorKeysEnabled=false;
            core.Settings.AreDevToolsEnabled=false;
            core.Settings.IsZoomControlEnabled=false;
            core.Settings.IsStatusBarEnabled=false;
            core.Settings.IsPinchZoomEnabled=false;
            core.IsMuted=!primary||role=="preview";
#if TEST
            core.IsMuted=true;
#endif
            core.NewWindowRequested+=(s,e)=>e.Handled=true;
            core.NavigationStarting+=(s,e)=>{if(e.Uri!="about:blank"&&!e.Uri.StartsWith("data:text/html",StringComparison.OrdinalIgnoreCase))e.Cancel=true;};
            core.WebMessageReceived+=(s,e)=>{
                string msg=e.TryGetWebMessageAsString();
                if(!closing&&!IsDisposed)BeginInvoke(new Action(()=>Message(msg)));
            };
            core.NavigateToString(Page());
            if(role!="preview"&&primary)web.Focus();
        }catch(Exception ex){
            fault=ex.ToString();
            if(!closing&&!IsDisposed){
#if !TEST
                if(role=="config")MessageBox.Show(this,"Umbra needs the Microsoft Edge WebView2 Runtime.\n\n"+ex.Message,"Umbra",MessageBoxButtons.OK,MessageBoxIcon.Error);
                Close();
#endif
            }
        }
    }
    void Message(string msg){
        if(closing||IsDisposed||msg==null)return;
        if(msg=="restart"){
            if(++restarts<=2)web.CoreWebView2.NavigateToString(Page());
            else Close();
            return;
        }
        if(role=="preview")return;
        if(ScreenMode){
            if(msg=="restore"||msg=="exit")LeaveScreen();
            return;
        }
        if(role!="config")return;
        if(msg=="exit"){Close();return;}
        if(msg=="expand"){
            if(WindowState==FormWindowState.Minimized)return;
            normal=Bounds;expanded=true;initial=Cursor.Position;
            var rect=Screen.FromControl(this).Bounds;
            FormBorderStyle=FormBorderStyle.None;
#if !TEST
            Bounds=rect;TopMost=true;
#else
            Bounds=new Rectangle(-12000,-12000,1280,720);
#endif
            web.CoreWebView2.ExecuteScriptAsync("window.setTest(true)");return;
        }
        if(msg.StartsWith("save|",StringComparison.Ordinal)){
            Prefs parsed=Prefs.Parse(msg.Substring(5));if(parsed==null)return;
            try{parsed.Save();Close();}
            catch(Exception ex){MessageBox.Show(this,"Could not save your preferences.\n\n"+ex.Message,"Umbra",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
    }
}

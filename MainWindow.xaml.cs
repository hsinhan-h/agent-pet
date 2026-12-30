using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace AgentPet;

public partial class MainWindow : Window
{
    const string Gold="#FFD078", Dim="#BCB6CB", Ink="#231C2E", Green="#76E4BD", Light="#FFF3E0";
    readonly string home;
    readonly EventWaitHandle? open;
    readonly Studio local;
    Studio state;
    readonly DispatcherTimer timer=new(){ Interval=TimeSpan.FromSeconds(1) };
    readonly Forms.NotifyIcon? tray;
    readonly Dictionary<string,BitmapSource[]> art=[];
    readonly BitmapSource[] whiteJacket, codexDesk;
    readonly Dictionary<string,BitmapImage> portraits=[];
    readonly MatrixTransform camera=new();
    readonly Dictionary<string,int> processes=[];
    int page,selected=-1,ticks;
    bool mini, dragging;
    Point? origin;
    Matrix last;
    DateTime speechUntil;
    DateTime day=DateTime.Today;
    int placing=-1;
    Job? selectedJob;
    bool Demo=>local!=state;
    string SavePath=>Path.Combine(home,"studio.json");
    static SolidColorBrush ColorOf(string color) => new((Color)ColorConverter.ConvertFromString(color));
    static string TimeOf(DateTimeOffset at)=>at.LocalDateTime.ToString("HH:mm");
    string Activity(Job? j)=>j?.Status ?? "休息中";

    internal MainWindow(string home,EventWaitHandle? open) {
        this.home=home; this.open=open;
        local=state=Studio.Open(SavePath);
        if(open!=null) Hooks.Drain(home,state);
        InitializeComponent();
        whiteJacket=LoadFrames("codex-white");
        codexDesk=LoadFrames("codex-seated",seated:true);
        foreach(var tool in Member.All.Select(m=>m.Tool).Distinct()){
            art[tool]=LoadFrames(tool);
            portraits[tool]=LoadPortrait(tool);
        }
        Logo.Source=Icon=PixelArt.Draw("小屋");
        Map.RenderTransform=camera;
        WindowStartupLocation=WindowStartupLocation.Manual;
        if(open!=null) {
            tray=new Forms.NotifyIcon { Text="Agent Pet · 像素工作室", Icon=MakeIcon(),Visible=true };
            var menu=tray.ContextMenuStrip=new Forms.ContextMenuStrip();
            menu.Items.Add("打開工作室",null,(_,_)=>Restore());
            menu.Items.Add("縮到右下角",null,(_,_)=>Mini(true));
            menu.Items.Add("結束",null,(_,_)=>Close());
            tray.MouseClick+=(_,e)=>{if(e.Button==Forms.MouseButtons.Left) Restore();};
            timer.Tick+=Tick;
            timer.Start();
        }
        PreviewKeyDown+=(_,e)=>{
            if(Keyboard.FocusedElement is TextBox && e.Key!=Key.Escape) return;
            if(e.Key==Key.M) Mini(!mini);
            if(e.Key==Key.Escape) {
                if(mini) Restore();
                else if(selected>=0 || placing>=0) Go(0);
                else if(!camera.Matrix.IsIdentity) ResetCamera();
                else Mini(true);
            }
        };
        if(open!=null) FindTools();
        LightRoom();
        InitRoom();
        Mini(false);
    }

    System.Drawing.Icon MakeIcon() {
        using var stream=new MemoryStream();
        var encoder=new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create((BitmapSource)Logo.Source));
        encoder.Save(stream); stream.Position=0;
        using var bitmap=new System.Drawing.Bitmap(stream);
        var handle=bitmap.GetHicon();
        try {return (System.Drawing.Icon)System.Drawing.Icon.FromHandle(handle).Clone();}
        finally {DestroyIcon(handle);}
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr handle);

    protected override void OnClosed(EventArgs e) {
        frames.Stop();
        timer.Stop();
        if(tray!=null){tray.Visible=false;tray.ContextMenuStrip?.Dispose();tray.Icon?.Dispose();tray.Dispose();}
        base.OnClosed(e);
    }
    void Save(){
        if(Demo) return;
        try {local.Save(SavePath);}
        catch(IOException) {Status.Text="存檔失敗，請檢查磁碟空間";}
        catch(UnauthorizedAccessException){Status.Text="無法寫入本機存檔";}
    }
    void FindTools(){
        processes.Clear();
        foreach(var tool in art.Keys) {
            var list=Process.GetProcessesByName(tool);
            if(list.Length>0) processes[tool]=list.Length;
            foreach(var p in list) p.Dispose();
        }
    }
    void Tick(object? sender,EventArgs args){
        if(open?.WaitOne(0)==true) Restore();
        if(DateTime.Now>=speechUntil) Speech.Visibility=Visibility.Collapsed;
        try {
            bool changes=Hooks.Drain(home,local);
            ticks++;
            if(ticks%12==0) FindTools();
            if(ticks%60==0) AdjustTint();
            if(!Demo && (changes || ticks%60==0)) {
                DrawPeople();
                if(Keyboard.FocusedElement is not TextBox && page!=2) RenderPanel();
            }
            Summary();
        } catch(Exception ex) when (ex is IOException or UnauthorizedAccessException){
            Status.Text="本機事件暫時無法讀寫，稍後重試";
        }
    }
    void Summary(){
        Clock.Text=DateTime.Now.ToString("MM/dd  HH:mm");
        Wallet.Content=$"◈  {state.Coins} 枚";
        int pending=state.Jobs.Count(j=>j.Attention);
        int busy=state.Jobs.Count(j=>j.Phase==Phase.Working&&!j.Stale);
        Status.Text=(Demo?"示範資料  ·  ":"")+(mini?$"{busy} 工作   {pending} 待處理":
            $"工作中 {busy}    待處理 {pending}     /     滾輪縮放   ·   拖曳地圖   ·   右鍵互動");
        SubTitle.Text=mini?(Demo?"  示範":""):(Demo?"  /  示範工作室":"  /  像素工作室");
        if(tray!=null) tray.Text=$"Agent Pet · {busy} 工作中 · {pending} 待處理"+(Demo?" (示範)":"");
    }
    void MoveWindow(object s,MouseButtonEventArgs e) {
        if(e.ClickCount==2) Mini(!mini);
        else if(e.LeftButton==MouseButtonState.Pressed) DragMove();
    }
    void PinClick(object s,RoutedEventArgs e){state.Pinned=!state.Pinned; UpdatePin();Save();}
    void UpdatePin(){Topmost=state.Pinned;Pin.Foreground=ColorOf(Topmost?Gold:Dim);}
    void SmallClick(object s,RoutedEventArgs e)=>Mini(!mini);
    void WalletClick(object s,RoutedEventArgs e){if(mini) Restore();Go(2);}
    void HideClick(object s,RoutedEventArgs e)=>Hide();
    void ExitClick(object s,RoutedEventArgs e)=>Close();
    void ResetClick(object s,RoutedEventArgs e)=>ResetCamera();
    void Restore(){Mini(false);if(!IsVisible)Show();if(ShowActivated)Activate();}
    void Mini(bool small) {
        mini=small;
        var area=SystemParameters.WorkArea;
        var size=Math.Min(area.Height-106,Math.Min(660,area.Width-372));
        if(small) size=Math.Min(Math.Min(area.Height-76,area.Width-14),Math.Clamp(local.MiniSize,260,480));
        size=Math.Max(220,size);
        TopRow.Height=new(small?36:48);
        FootRow.Height=new(small?28:34);
        Sidebar.Visibility=ResetZoom.Visibility=Clock.Visibility=small?Visibility.Collapsed:Visibility.Visible;
        BodyGrid.Margin=new Thickness(small?4:10,0,small?4:10,0);
        BarColumn.Width=new(small?0:324);
        Width=size+(small?10:346);Height=size+(small?66:84);
        Left=small?area.Right-Width-10:area.Left+(area.Width-Width)/2;
        Top=small?area.Bottom-Height-10:area.Top+(area.Height-Height)/2;
        Small.Content=small?"\uE8A9":"\uE8A7";
        Small.ToolTip=small?"展開工作室 (M)":"縮到右下角 (M)";
        if(small) {placing=-1; selected=-1; selectedJob=null;page=0;}
        UpdatePin(); ResetCamera();Refresh();
        if(!IsVisible&&open!=null && IsLoaded) Show();
    }

    void ResetCamera(){camera.Matrix=Matrix.Identity;ResetZoom.Content="100%";}
    void Camera(Matrix m) {
        m.OffsetX=Math.Clamp(m.OffsetX,Math.Min(0,Viewport.ActualWidth*(1-m.M11)),0);
        m.OffsetY=Math.Clamp(m.OffsetY,Math.Min(0,Viewport.ActualHeight*(1-m.M22)),0);
        camera.Matrix=m;
        ResetZoom.Content=$"{m.M11:P0}";
    }
    void ZoomMap(object s,MouseWheelEventArgs e){
        if(mini) {local.MiniSize=Math.Clamp(local.MiniSize+Math.Sign(e.Delta)*28,260,480);Mini(true);Save();return;}
        var p=e.GetPosition(Viewport);
        var m=camera.Matrix;
        var k=Math.Clamp(m.M11*(e.Delta>0?1.18:1/1.18),1,3)/m.M11;
        m.ScaleAt(k,k,p.X,p.Y);Camera(m);
    }
    void PanStart(object s,MouseButtonEventArgs e){
        if(e.ClickCount==2){if(mini) Restore(); else ResetCamera();return;}
        origin=e.GetPosition(Viewport); last=camera.Matrix;dragging=false; Viewport.CaptureMouse();
    }
    void PanMove(object s,MouseEventArgs e){
        if(origin is not Point p || e.LeftButton!=MouseButtonState.Pressed) return;
        var d=e.GetPosition(Viewport)-p;
        if(!dragging&&d.Length<5)return;
        dragging=true;
        if(mini){Viewport.ReleaseMouseCapture();DragMove();return;}
        var m=last;m.Translate(d.X,d.Y);Camera(m);
    }
    void EndCapture(object s,MouseEventArgs e){origin=null;}
    void PanEnd(object s,MouseButtonEventArgs e){
        if(origin==null) return;
        Viewport.ReleaseMouseCapture();
        bool moved=dragging;
        dragging=false;
        if(moved)return;
        if(placing>=0) {
            var p=e.GetPosition(Scene);
            UpdateFurniture(placing,state.Items[placing] with {X=p.X,Y=p.Y,Visible=true});
        } else if(mini) Restore();
    }
    void Refresh(){DrawPeople();DrawItems();RenderPanel();Summary();}
    void Say(string line) {
        if(selected<0)return;
        Bubble(selected,line);
    }
    void Bubble(int seat,string line) {
        speaker=seat;
        Words.Text=line;Words.FontSize=mini?32:23;
        Speech.Visibility=Visibility.Visible;
        Speech.Measure(new Size(440,300));
        PositionBubble();
        speechUntil=DateTime.Now.AddSeconds(5);
    }
    void AdjustTint() {
        Tint.Opacity=DateTime.Now.Hour switch {<6 or >=21=>0.16, <8 or >=18=>0.07,_=>0};
    }
    void LightRoom() {
        AdjustTint();
        if(!SystemParameters.ClientAreaAnimation) return;
        void Loop(UIElement el,DependencyProperty property,double from,double to,int ms,bool reverse,int offset=0){
            var anim=new DoubleAnimation(from,to,TimeSpan.FromMilliseconds(ms)){
                RepeatBehavior=RepeatBehavior.Forever, AutoReverse=reverse,BeginTime=TimeSpan.FromMilliseconds(offset)
            };
            Timeline.SetDesiredFrameRate(anim,12);
            el.BeginAnimation(property,anim);
        }
        foreach(var (x,y) in new[]{(74,392),(390,883),(606,883),(678,679),(387,152)}) {
            var glow=new System.Windows.Shapes.Ellipse{Width=134,Height=134,
                Fill=new RadialGradientBrush(Color.FromArgb(135,255,193,48),Color.FromArgb(0,255,170,25))};
            Canvas.SetLeft(glow,x-67);Canvas.SetTop(glow,y-67);Ambient.Children.Add(glow);
            Loop(glow,OpacityProperty,.35,.9,1900+x,true);
        }
        for(int i=0;i<6;i++){
            var steam=new System.Windows.Shapes.Rectangle{Width=5,Height=7,Fill=Brushes.Cornsilk,Opacity=0};
            Canvas.SetLeft(steam,815+i%3*6);Canvas.SetTop(steam,509);Ambient.Children.Add(steam);
            Loop(steam,Canvas.TopProperty,509,466,2200,false,i*370);
            Loop(steam,OpacityProperty,.6,0,2200,false,i*370);
            Loop(steam,Canvas.LeftProperty,812+i%3*7,821+i%3*7,800,true,i*370);
        }
    }
    void DrawItems(){
        Furniture.Children.Clear();
        foreach(var it in state.Items.Where(i=>i.Visible)) {
            var img=new Image{ Source=PixelArt.Draw(it.Item),Width=78,Height=78,ToolTip=it.Item};
            RenderOptions.SetBitmapScalingMode(img,BitmapScalingMode.NearestNeighbor);
            Canvas.SetLeft(img,it.X-39);Canvas.SetTop(img,it.Y-39);Furniture.Children.Add(img);
        }
    }
    void SelectSeat(int seat,Job? j=null){
        if(mini) Restore();
        selected=seat;selectedJob=j??state.At(seat).FirstOrDefault();
        placing=-1;page=0;Speech.Visibility=Visibility.Collapsed; Scroll.ScrollToTop();Refresh();
    }
    void Go(int target){
        selected=-1;selectedJob=null;placing=-1;page=target;Speech.Visibility=Visibility.Collapsed;
        Scroll.ScrollToTop();Refresh();
    }
}

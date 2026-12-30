using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AgentPet;

public partial class MainWindow
{
    static TextBlock Txt(string str,double size=14,string color=Light,bool bold=false)=>new(){
        Text=str,FontSize=size,Foreground=ColorOf(color),FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
        TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center};
    static Button Btn(object value,Action action,bool lit=false){
        var b=new Button {Content=value,Margin=new(1,3,1,3),Padding=new(7,8,7,8),BorderThickness=new(1),BorderBrush=Brushes.Transparent};
        if(lit){b.Background=ColorOf(Gold);b.Foreground=ColorOf(Ink);}
        b.Click+=(_,_)=>action();return b;
    }
    void Add(UIElement e)=>Panel.Children.Add(e);
    void Line(string s,double size=14,string color=Dim,bool bold=false) {
        var t=Txt(s,size,color,bold); t.Margin=new(3,4,3,5);Add(t);
    }
    void SectionTitle(string title)=>Line(title,21,Light,true);
    void Label(string text)=>Line(text,13,Gold,true);
    void ActionRow(params Button[] buttons){
        var row=new System.Windows.Controls.Primitives.UniformGrid{Rows=1};
        foreach(var b in buttons)row.Children.Add(b); Add(row);
    }
    static BitmapImage LoadPortrait(string tool){
        var image=new BitmapImage();
        image.BeginInit();
        image.UriSource=new Uri($"pack://application:,,,/docs/{tool.ToLowerInvariant()}-concept.png");
        image.DecodePixelWidth=620;
        image.EndInit();
        image.Freeze();
        return image;
    }
    Border Portrait(int i,double size){
        var tool=Member.All[i].Tool;
        var brush=new ImageBrush(portraits[tool]){ViewboxUnits=BrushMappingMode.RelativeToBoundingBox,
            Viewbox=tool switch{
                "Grok"=>new Rect(.055,.105,.334,.50),
                "Antigravity"=>new Rect(.017,.24,.327,.49),
                "Codex"=>new Rect(.093,.092,.34,.51),
                "Claude"=>new Rect(.103,.111,.346,.519),
                _=>throw new ArgumentOutOfRangeException(nameof(tool))
            },Stretch=Stretch.UniformToFill};
        return new Border{Width=size,Height=size,CornerRadius=new(7),Background=brush,
            BorderBrush=ColorOf(Member.All[i].Color),BorderThickness=new(1),Margin=new(0,0,10,0)};
    }
    void RenderPanel(){
        Array.Clear(this.labels);Array.Clear(subtitles);
        Tabs.Children.Clear();Panel.Children.Clear();
        string[] labels=["成員","日報","商店","連線"];
        for(int i=0;i<labels.Length;i++) {
            int idx=i;Tabs.Children.Add(Btn(labels[i],()=>Go(idx),page==i));
        }
        if(page==1) Report();
        else if(page==2) Shop();
        else if(page==3) Connections();
        else if(selected>=0) Details();
        else Roster();
    }
    void Roster(){
        var bar=new DockPanel();
        var toggle=Btn(paused?"▶  繼續":"Ⅱ  暫停",()=>{paused=!paused;RenderPanel();});
        toggle.ToolTip="切換自由活動，任務事件仍會更新";
        DockPanel.SetDock(toggle,Dock.Right);bar.Children.Add(toggle);
        bar.Children.Add(Txt("工作室成員",20,Light,true));Add(bar);
        if(Demo) Add(Btn("離開示範，回到本機",ToggleDemo,true));
        else if(state.Jobs.Count==0) {
            Line($"偵測到 {processes.Count} 種工具開啟，尚未收到任務事件。",13);
            ActionRow(Btn("連接工具",()=>Go(3)),Btn("試玩示範",ToggleDemo));
        } else Line($"本機事件  /  {state.Jobs.Count} 個工作階段",13);
        for(int i=0;i<Member.All.Length;i++){
            int seat=i; var m=Member.All[i];var job=state.At(i).FirstOrDefault();
            var row=new DockPanel();
            row.Children.Add(Portrait(i,43));
            var chip=Txt(job==null?life.Actors[i].Label:Activity(job),12,job?.Attention==true?Gold:job==null?Dim:Green,true);
            if(job==null)labels[i]=chip;
            DockPanel.SetDock(chip,Dock.Right);row.Children.Add(chip);
            var info=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            info.Children.Add(Txt(state.Name(i),15,m.Color,true));
            string sub=job==null?m.Role:job.Project;
            if(state.At(i).Count()>1)sub+="  +"+(state.At(i).Count()-1);
            var t=Txt(sub,12,Dim);t.TextWrapping=TextWrapping.NoWrap;t.TextTrimming=TextTrimming.CharacterEllipsis;
            if(job==null)subtitles[i]=t;
            info.Children.Add(t);row.Children.Add(info);
            var card=Btn(row,()=>SelectSeat(seat));card.HorizontalContentAlignment=HorizontalAlignment.Stretch;
            card.Background=ColorOf("#2C293A");Add(card);
        }
        Line("拖曳到沙發或同事旁，點一下打開人物卡。",12);
    }
    void Details(){
        int i=selected; var m=Member.All[i];var j=selectedJob;
        var head=new DockPanel{Margin=new(2,0,0,9)};
        head.Children.Add(Portrait(i,68));
        var info=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        info.Children.Add(Txt(state.Name(i),20,m.Color,true));
        info.Children.Add(Txt(m.Tool+"  /  "+Activity(j),13,Dim));head.Children.Add(info);Add(head);
        Add(Btn("‹   全部成員",()=>Go(0)));
        Line(m.Intro,14,Light);
        ActionRow(Btn("玩具槌",()=>UseTool(Act.Surprise,m.Mallet)),Btn("水槍",()=>UseTool(Act.Wave,m.Water)),Btn("餵點心",()=>UseTool(Act.Lunch,m.Treat)));
        ActionRow(Btn("喝咖啡",()=>Ask(Act.Coffee)),Btn("找人聊",()=>Ask(Act.Chat)),Btn("回座位",()=>Ask(Act.Idle)));
        Line("右鍵點空地，讓空閒的角色走過去。",12);
        Add(Btn("問問進度",()=>Say(j==null?"還沒有收到任務事件。":$"{j.Project} · {Activity(j)}\n{j.Log.LastOrDefault()?.Note}")));
        if(j!=null){
            Label((Demo?"示範  /  ":"")+j.Project+" · "+j.Id.Split('/').Last()[..Math.Min(8,j.Id.Split('/').Last().Length)]);
            if(j.Phase==Phase.Review) {
                Line("只收到本輪結束的通知，請先核對成果。",13);
                var target=j.TaskId;
                Add(Btn("確認任務完成  +10",()=>{
                    if(j.TaskId==target && state.Complete(j)){Save();Refresh();Say("成果已記錄，請驗收。");}
                },true));
            }
            if(state.Rewards.Any(r=>r.Task==j.TaskId&&r.Accepted==null)){
                var task=j.TaskId;
                Add(Btn("驗收成果  +5",()=>Accept(task),true));
            }
            if(j.Attention && j.Phase!=Phase.Review) Line("請回到原工具處理。桌寵不會送出指令。",13,Gold);
            if(j.Stale)Line("超過 15 分鐘未收到事件，執行狀態未知。",12);
            foreach(var e in j.Log.AsEnumerable().Reverse().Take(5)) Line(TimeOf(e.At)+"   "+e.Note,13);
            if(state.At(i).Count()>1) {
                Label("其他工作階段");
                foreach(var other in state.At(i).Where(x=>x!=j))
                    Add(Btn($"{other.Project} · {other.Id.Split('/').Last().TakeLastString(6)} · {other.Status}",()=>SelectSeat(i,other)));
            }
        } else {
            Line("目前沒有連接到這個座位的事件。",13);
            Add(Btn("查看連線",()=>Go(3)));
        }
        var bonds=state.Encounters.Where(x=>x.First==i||x.Second==i).GroupBy(x=>x.First==i?x.Second:x.First);
        if(bonds.Any()){
            Label("同事關係");
            foreach(var group in bonds)
                Line($"{state.Name(group.Key)}  ·  {(group.Count()>=6?"老搭檔":group.Count()>=3?"熟人":"初識")}  ·  {group.Count()} 次碰面",13);
        }
        Label("角色暱稱");
        var name=new TextBox{Text=state.Name(i),MaxLength=12,Padding=new(6),Background=ColorOf(Ink),Foreground=ColorOf(Light),
            BorderBrush=ColorOf("#524B62"),CaretBrush=Brushes.White};
        Add(name);Add(Btn("儲存名字",()=>{
            var s=name.Text.Trim();
            if(s.Length==0||s.Length>12){Say("名字請輸入 1 到 12 個字。");return;}
            state.Names[i]=s;Save();Refresh();Say("記住了，我是"+s+"。");
        }));
    }
    void Accept(string task){if(state.Accept(task)){Save();Refresh();}}
    void Report(){
        SectionTitle("每日工作報告");
        var next=Btn("後一天",()=>{day=day.AddDays(1);RenderPanel();});
        next.IsEnabled=day<DateTime.Today;
        ActionRow(Btn("前一天",()=>{day=day.AddDays(-1);RenderPanel();}),Btn("今天",()=>{day=DateTime.Today;RenderPanel();}),next);
        Label(day.ToString("yyyy / MM / dd")+(Demo?"   ·  示範":"   ·  本機摘要"));
        var done=state.Rewards.Where(r=>r.Completed.LocalDateTime.Date==day).ToList();
        var approved=state.Rewards.Count(r=>r.Accepted?.LocalDateTime.Date==day);
        var spent=state.Items.Where(x=>x.At.LocalDateTime.Date==day).Sum(x=>x.Price);
        var pending=state.Rewards.Where(r=>r.Accepted==null).ToList();
        Line($"完成  {done.Count}   ·   驗收  {approved}",20,Light,true);
        foreach(var group in done.GroupBy(r=>r.Tool)) Line($"{group.Key}　{group.Count()} 件",14);
        Line($"收入 +{done.Count*10+approved*5}     支出 −{spent}",14,Green);
        Label("Claude 的簡報");
        Line(done.Count==0?"這天沒有確認完成的任務紀錄。":$"這天確認完成了 {done.Count} 件工作。辛苦了。");
        Label("目前待處理");
        foreach(var j in state.Jobs.Where(x=>x.Attention))Add(Btn($"{state.Name(j.Seat)} · {j.Project} · {j.Status}",()=>SelectSeat(j.Seat,j)));
        foreach(var r in pending)Add(Btn($"{r.Project} · 驗收 +5",()=>Accept(r.Task)));
        if(!state.Jobs.Any(x=>x.Attention)&&pending.Count==0)Line("目前沒有待確認項目。");
        Line("僅統計已收到並確認的本機事件。",12);
        Label("工作室趣聞  /  角色生活");
        var encounters=state.Encounters.Where(x=>x.At.LocalDateTime.Date==day).TakeLast(6).Reverse().ToList();
        if(encounters.Count==0)Line("把一位休班成員拖到同事身旁試試看。",13);
        foreach(var e in encounters)
            Line($"{TimeOf(e.At)}  {state.Name(e.First)} 和{state.Name(e.Second)}{(e.Debate?"為披薩拌嘴":"聊了一會兒")}",13);
    }
    void Shop(){
        SectionTitle("工作室商店");
        Line($"可用金幣  ◈ {state.Coins}",16,Gold,true);
        Line("確認完成 +10 枚，驗收再得 5 枚。",13);
        if(placing>=0){Label("點選地板放置，Esc 取消。");Add(Btn("取消移動",()=>Go(2)));}
        foreach(var (name,price,x,y) in new[]{("盆栽",10,150,410),("桌燈",20,710,400),("街機",40,545,775)}){
            var pic=new Image{Source=PixelArt.Draw(name),Width=48,Height=48};
            RenderOptions.SetBitmapScalingMode(pic,BitmapScalingMode.NearestNeighbor);
            var row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new(2,10,0,3)};
            row.Children.Add(pic);row.Children.Add(Txt($"   {name}    {price} 枚",16,Light,true)); Add(row);
            int id=state.Items.FindIndex(it=>it.Item==name);
            if(id==-1) {
                var b=Btn(state.Coins>=price?"購入並擺放":"金幣不足",()=>{
                    if(state.Buy(new(name,price,DateTimeOffset.Now,x,y,false))) {
                        Save();Refresh();UpdateFurniture(state.Items.Count-1,state.Items[^1] with {Visible=true});
                    }
                },state.Coins>=price); b.IsEnabled=state.Coins>=price;Add(b);
            } else {
                var it=state.Items[id];
                ActionRow(Btn("移動",()=>{placing=id;RenderPanel();}),Btn(it.Visible?"收起":"擺回",()=>{
                    UpdateFurniture(id,it with {Visible=!it.Visible});
                }));
            }
        }
    }
    void Connections(){
        SectionTitle("本機連線");
        Line("程序只代表工具已開啟。任務狀態依據 Hook 事件，無法從程序數推算。",13);
        foreach(var tool in art.Keys){
            var seen=local.Jobs.Any(j=>Member.All[j.Seat].Tool==tool);
            Line(tool+"   "+(processes.ContainsKey(tool)?"偵測到程序":"未偵測到")+(seen?" · 有紀錄":""),14,seen?Green:Light,true);
        }
        Label("Codex CLI  /  Claude Code");
        Line("選擇工具以查看連接指令。在 PowerShell 執行後才會備份並更新該工具的使用者設定。",13);
        foreach(var tool in new[]{"Codex","Claude"}) Add(Btn("複製 "+tool+" 連接指令",()=>{
            var path=System.IO.Path.Combine(AppContext.BaseDirectory,"Connect.ps1").Replace("'","''");
            try {Clipboard.SetText($"& '{path}' -Tool {tool}"); Status.Text="已複製，請於 PowerShell 檢閱後執行"; }
            catch(System.Runtime.InteropServices.COMException){Status.Text="剪貼簿忙碌，請重試";}
        }));
        Line("僅記錄工作階段 ID、資料夾名、動作類型與時間。未讀取既有對話。Grok 與 Antigravity 目前僅偵測程序。",13);
        Label("獨立示範");
        Add(Btn(Demo?"結束示範":"體驗任務與商店",ToggleDemo,true));
        Line("示範內容與金幣不影響本機紀錄。",12);
    }
    void ToggleDemo(){
        if(Demo)state=local;
        else {
            state=new Studio{Pinned=local.Pinned};
            int n=0;
            void Event(string tool,string session,string kind,string project,string action="")=>
                state.Apply(new(tool,session,kind,project,action,DateTimeOffset.Now.AddSeconds(-120+n++)));
            Event("Codex","api","PreToolUse","登入 API","修改檔案");
            Event("Codex","test","Stop","登入測試");
            foreach(var p in new[]{"視窗樣式","事件摘要","角色選單","標籤排版"}){
                state.Rewards.Add(new(p,"Codex",p,DateTimeOffset.Now,null));state.Accept(p);
            }
        }
        day=DateTime.Today;UpdatePin();Go(0);
    }
}

static class TextId
{
    public static string TakeLastString(this string s,int n)=>s.Length<=n?s:s[^n..];
}

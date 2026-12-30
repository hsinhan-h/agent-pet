using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AgentPet;

public partial class MainWindow
{
    internal static void Check()
    {
        CheckLife();
        var home=Directory.CreateDirectory(Path.Combine("artifacts",Guid.NewGuid().ToString("N"))).FullName;
        void Assert(bool ok,string desc){if(!ok)throw new Exception(desc);}
        var now=DateTimeOffset.Now;
        using var data=new MemoryStream(Encoding.UTF8.GetBytes("""
            {"session_id":"s1","hook_event_name":"PreToolUse","cwd":"D:/parent/工作室",
             "prompt":"private-data","tool_input":"private-data","tool_name":"Bash"}
            """));
        var sig=Hooks.Read("Codex",data,now)!;
        Assert(sig.Project=="工作室"&&sig.Action=="終端機","event filter");
        Hooks.Publish(home,sig);
        Hooks.Publish(home,sig);
        Hooks.Publish(home,sig with {Id="s2",When=now.AddSeconds(1)});
        Hooks.Publish(home,sig with {Id="s3",When=now.AddSeconds(2)});
        Hooks.Publish(home,sig with {Tool="Claude",When=now.AddSeconds(3)});
        var state=new Studio();
        Assert(Hooks.Drain(home,state)&&state.Jobs.Count==4&&state.Jobs[0].Log.Count==1,"queue");
        Assert(!File.ReadAllText(Path.Combine(home,"studio.json")).Contains("private-data"),"data leak");
        var job=state.Jobs[0];
        Assert(!state.Complete(job),"early completion");
        state.Apply(sig with {Event="Stop",When=now.AddSeconds(4)});
        Assert(state.Coins==0 && state.Complete(job) && !state.Complete(job),"completion");
        Assert(state.Accept(job.TaskId)&&!state.Accept(job.TaskId)&&state.Coins==15,"acceptance");
        var item=new Purchase("盆栽",10,now,335,414);
        Assert(state.Buy(item)&&!state.Buy(item)&&state.Coins==5,"shop");
        state.Names[3]="小青";
        state.Save(Path.Combine(home,"studio.json"));
        using var open=new EventWaitHandle(false,EventResetMode.AutoReset);
        var w=new MainWindow(home,open);
        w.Left=-25000;
        w.Top=-25000;
        w.ShowInTaskbar=false;
        w.ShowActivated=false;
        w.Show();
        Assert(w.state.Name(3)=="小青"&&w.state.Coins==5,"persistence");
        foreach(var m in Member.All){
            Assert(w.portraits[m.Tool].UriSource?.OriginalString.EndsWith(
                "docs/"+m.Tool.ToLowerInvariant()+"-concept.png")==true,"portrait resource "+m.Tool);
        }
        foreach(var atlas in w.art.Values.Append(w.whiteJacket)){
            Assert(atlas.Length==12 && atlas.All(frame=>frame.PixelHeight>0 && frame.PixelWidth>0),"incomplete atlas");
        }
        void Shot(string name) {
            var size=new Size(w.Width,w.Height);
            w.Measure(size); w.Arrange(new Rect(size));w.UpdateLayout();
            var pic=new RenderTargetBitmap((int)size.Width,(int)size.Height,96,96,PixelFormats.Pbgra32);
            pic.Render(w.Shell);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(pic));
            using var output=File.Create(Path.Combine("artifacts",name+".png"));png.Save(output);
        }
        Shot("local");
        w.Hide();w.Restore();w.Left=-25000;w.Top=-25000;
        Assert(w.IsVisible,"restore");
        w.ToggleDemo();
        Assert(w.bodies[4].Image.Source==w.codexDesk[3],"white jacket waiting at desk");
        Assert(w.bodies[3].Image.Source==w.codexDesk[0],"black jacket working at desk");
        Shot("main");
        Shot("main-0.2.1");
        w.Mini(true);w.Left=-25000;w.Top=-25000;Shot("mini");
        Assert(w.Sidebar.Visibility==Visibility.Collapsed&&w.Width<=490,"mini");
        w.Mini(false);w.Left=-25000;w.Top=-25000;
        w.SelectSeat(4);
        w.UseTool(Act.Wave,Member.All[4].Water);w.Advance(.3,9);Shot("water");
        w.UseTool(Act.Lunch,Member.All[4].Treat);w.Advance(.3,9);Shot("food");
        w.UseTool(Act.Surprise,Member.All[4].Mallet);w.Advance(.35,9);Shot("details");
        w.UpdateEffect(2);
        w.Go(1); Shot("report");
        w.Go(2); Shot("shop");
        w.Go(3); Shot("connect");
        w.ToggleDemo();
        Assert(w.state.Coins==5,"demo isolation");
        w.state=new Studio();
        w.Mini(false);w.Left=-25000;w.Top=-25000;
        w.life=new Life(w.state,314){Speak=w.Bubble};
        w.Refresh();
        for(int i=0;i<85;i++)w.life.Step(.05,9);
        w.PaintRoom();Shot("walk");
        for(int i=0;i<210;i++)w.life.Step(.05,12);
        w.PaintRoom();Shot("lunch");
        w.life=new Life(w.state,5){Speak=w.Bubble};
        w.life.Pick(w.life.Actors[0]);w.life.Drop(w.life.Actors[0],w.life.Actors[1].Feet);
        w.PaintRoom();Shot("social");
        foreach(int seat in new[]{3,4}){
            var actor=w.life.Actors[seat];
            w.life.Pick(actor);w.PaintRoom();
            var sheet=seat==4?w.whiteJacket:w.art["Codex"];
            Assert(w.bodies[seat].Image.Source==sheet[actor.Frame],"standing Codex outfit");
        }
        if(Environment.GetEnvironmentVariable("AGENTPET_PREVIEW")=="1")w.RecordSample();
        w.Close();
    }

    // Time-step the same simulation and renderer used by the app for a repeatable silent demo.
    void RecordSample(){
        const int size=640, fps=15;
        state=new Studio();
        life=new Life(state,314);
        double elapsed=0,until=0;
        life.Speak=(i,text)=>{Bubble(i,text);until=elapsed+2.9;};
        Go(0);
        var opt=new System.Diagnostics.ProcessStartInfo("ffmpeg",
            $"-v error -y -f rawvideo -pixel_format bgra -video_size {size}x{size} -framerate {fps} -i pipe:0 -an -c:v libx264 -preset veryfast -pix_fmt yuv420p -movflags +faststart artifacts/room-tour.mp4")
            {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true};
        using var process=System.Diagnostics.Process.Start(opt)!;
        var surface=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);
        var pixels=new byte[size*size*4];
        var visual=new DrawingVisual();
        using(var drawing=visual.RenderOpen())
            drawing.DrawRectangle(new VisualBrush(Scene),null,new Rect(0,0,size,size));
        for(int i=0;i<fps*20;i++){
            elapsed=(double)i/fps;
            if(i==1)life.Request(life.Actors[0],Act.Coffee);
            if(i==12)life.Request(life.Actors[1],Act.Chat);
            if(i==48)life.Request(life.Actors[4],Act.Lunch);
            if(i==185){selected=2;UseTool(Act.Surprise,Member.All[2].Mallet);until=elapsed+2.8;}
            if(elapsed>until)Speech.Visibility=Visibility.Collapsed;
            Advance(1.0/fps,12);UpdateLayout();
            surface.Clear();surface.Render(visual);
            surface.CopyPixels(pixels,size*4,0);
            process.StandardInput.BaseStream.Write(pixels);
        }
        process.StandardInput.Close();process.WaitForExit();
        if(process.ExitCode!=0)throw new Exception("preview encode failed");
    }

    static void CheckLife(){
        void Expect(bool ok,string why){if(!ok)throw new Exception(why);}
        var sim=new Life(new Studio(),42);
        Expect(sim.Map.AllReachable(),"unreachable activity");
        var events=new System.Collections.Generic.HashSet<Act>();
        var frames=new System.Collections.Generic.HashSet<int>();
        var dt=.1;
        for(int i=0;i<36000;i++){
            sim.Step(dt,(i/1500+8)%24);
            foreach(var a in sim.Actors){
                events.Add(a.Doing);
                frames.Add(a.Frame);
                Expect(sim.Map.Open(a.Feet),$"walk through furniture {a.Index} {a.Feet}");
                Expect(a.Time<45,$"stuck {a.Index} {a.Doing} {a.Feet}");
                if(a.Partner>=0)Expect(sim.Actors[a.Partner].Partner==a.Index,"unpaired");
                if(a.Reservation>=6)Expect(!sim.Actors.Any(b=>b!=a&&a.Reservation==b.Reservation),"double booking");
            }
        }
        foreach(var act in new[]{Act.Coffee,Act.Lunch,Act.Rest,Act.Chat,Act.Argue,Act.Bathroom})
            Expect(events.Contains(act),"never observed "+act);
        Expect(Enumerable.Range(0,4).All(frames.Contains),"missing stride");
        sim=new Life(new Studio(),36);
        var g=sim.Actors[0];
        sim.Pick(g);sim.Drop(g,new Point(750,705));
        Expect(g.Doing==Act.Rest,"sofa drop");
        sim.Pick(g);sim.Drop(g,sim.Actors[1].Feet);
        Expect(g.Partner==1&&sim.Studio.Encounters.Count==1,"contact");
        sim.Pick(g);sim.Drop(g,sim.Actors[1].Feet);
        Expect(sim.Studio.Encounters.Count==1,"cooldown");
        sim.Pick(g);sim.Drop(g,new Point(-20,32));
        Expect(g.Partner<0&&!g.IsHeld&&sim.Map.Open(g.Feet),"invalid drop");
        sim.Studio.Apply(new("Claude","busy","PermissionRequest","sample","",DateTimeOffset.Now));
        sim.Sync();
        for(int i=0;i<155;i++)sim.Step(.1,12);
        Expect(sim.Actors[1].Doing==Act.Waiting,"return on work");
        Expect(sim.Studio.Coins==0,"social reward isolation");
        sim=new Life(new Studio(),20);
        sim.Request(sim.Actors[0],Act.Coffee);
        sim.Request(sim.Actors[1],Act.Coffee);
        sim.Request(sim.Actors[2],Act.Coffee);
        Expect(sim.Actors[2].QueueFor==Act.Coffee,"queue");
        for(int i=0;i<400;i++)sim.Step(.1,8);
        Expect(sim.Actors[2].QueueFor==null,"queue release");
        sim=new Life(new Studio(),20);
        sim.Visit(sim.Actors[0],new Point(380,860));
        for(int i=0;i<70;i++)sim.Step(.1,8);
        Expect((sim.Actors[0].Feet-new Point(380,860)).Length<=2,"click to walk");
    }
}

using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace AgentPet;

public partial class MainWindow
{
    Life life=null!;
    readonly DispatcherTimer frames=new(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(50)};
    readonly Stopwatch clock=new();
    readonly Body[] bodies=new Body[6];
    readonly TextBlock?[] labels=new TextBlock?[6];
    readonly TextBlock?[] subtitles=new TextBlock?[6];
    int speaker=-1;
    Actor? pressed;
    Point pressPoint;
    bool paused;
    readonly Canvas effects=new(){Width=1000,Height=1000,IsHitTestVisible=false};
    readonly Image toy=new(){Width=74,Height=74,RenderTransformOrigin=new(.85,.9)};
    readonly System.Windows.Shapes.Rectangle[] sparks=new System.Windows.Shapes.Rectangle[9];
    readonly System.Windows.Shapes.Ellipse orbit=new(){Width=113,Height=26,Stroke=ColorOf("#E6AEFF"),StrokeThickness=4,Fill=ColorOf("#5C862BEE"),IsHitTestVisible=false};
    int toyOwner=-1;
    Act reaction;
    double effectTime;
    record Body(Grid Root,Image Image,System.Windows.Shapes.Ellipse Shadow,Border Tag,TextBlock Name,TextBlock Mark,TranslateTransform Shift,ScaleTransform Direction);

    // All coordinates are anchored at the feet. A taller silhouette keeps the
    // faces and outfits legible when the room shrinks to the corner.
    const double BodySize=198, FootLine=190;
    readonly TranslateTransform deskTag=new(137,-8);
    static BitmapSource[] LoadFrames(string asset,bool seated=false){
        var sheet=new BitmapImage(new Uri($"pack://application:,,,/Assets/Characters/{asset.ToLowerInvariant()}.png"));
        sheet.Freeze();
        int w=sheet.PixelWidth/4;
        // Use the transparent gutters. The raised hand extends past the midpoint.
        int[] xs=seated?[0,610,sheet.PixelWidth]:[0,w,2*w,3*w,sheet.PixelWidth];
        int[] ys=seated?[0,617,sheet.PixelHeight]:[0,354,721,sheet.PixelHeight];
        int columns=xs.Length-1;
        return Enumerable.Range(0,columns*(ys.Length-1)).Select(i=>{
            int x=i%columns,y=i/columns;
            var frame=new CroppedBitmap(sheet,new Int32Rect(xs[x],ys[y],xs[x+1]-xs[x],ys[y+1]-ys[y]));
            frame.Freeze();
            return (BitmapSource)frame;
        }).ToArray();
    }

    void InitRoom(){
        People.Children.Add(orbit);
        People.Children.Add(effects);
        effects.Visibility=Visibility.Hidden;
        Canvas.SetZIndex(effects,3000);
        RenderOptions.SetBitmapScalingMode(toy,BitmapScalingMode.NearestNeighbor);
        effects.Children.Add(toy);
        for(int i=0;i<sparks.Length;i++){
            sparks[i]=new System.Windows.Shapes.Rectangle {Width=i%2==0?8:5,Height=8};
            effects.Children.Add(sparks[i]);
        }
        Viewport.MouseRightButtonDown+=(_,e)=>{
            if(e.Handled||placing>=0||selected<0||mini)return;
            if(paused){Say("先繼續自由活動吧。");return;}
            Say(life.Visit(life.Actors[selected],e.GetPosition(Scene)));
        };
        for(int i=0;i<bodies.Length;i++){
            int seat=i;
            var shift=new TranslateTransform();
            var root=new Grid{Width=BodySize,Height=BodySize,Cursor=Cursors.Hand,RenderTransform=shift};
            var dir=new ScaleTransform();
            var img=new Image{Stretch=Stretch.Uniform,RenderTransformOrigin=new(.5,.5),RenderTransform=dir};
            RenderOptions.SetBitmapScalingMode(img,BitmapScalingMode.HighQuality);
            var shadow=new System.Windows.Shapes.Ellipse{Width=100,Height=23,Fill=ColorOf("#60250E25"),
                VerticalAlignment=VerticalAlignment.Bottom,Margin=new(0,0,0,1)};
            var tag=new Border {Background=ColorOf("#F11C1828"),CornerRadius=new(8),Padding=new(8,2,8,3),BorderThickness=new(2),
                HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Bottom,Margin=new(-24,0,-24,-30)};
            var name=Txt("",21,Light,true);
            name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;
            tag.Child=name;
            var mark=Txt("",28,Gold,true);
            mark.VerticalAlignment=VerticalAlignment.Top;mark.HorizontalAlignment=HorizontalAlignment.Right;
            mark.Effect=new System.Windows.Media.Effects.DropShadowEffect{ShadowDepth=2,BlurRadius=3};
            root.Children.Add(shadow);root.Children.Add(img);root.Children.Add(tag);root.Children.Add(mark);
            root.MouseLeftButtonDown+=(_,e)=>{
                if(placing>=0)return;
                e.Handled=true;
                if(pressed!=null)return;
                pressed=life.Actors[seat];pressPoint=e.GetPosition(Viewport);
                if(!root.CaptureMouse())pressed=null;
            };
            root.MouseMove+=(_,e)=>{
                if(pressed?.Index!=seat||e.LeftButton!=MouseButtonState.Pressed)return;
                if(!pressed.IsHeld&&(e.GetPosition(Viewport)-pressPoint).Length<5)return;
                if(!pressed.IsHeld){dragOrigin=pressed.Feet;life.Pick(pressed);Speech.Visibility=Visibility.Collapsed;}
                var p=e.GetPosition(Scene);
                pressed.Feet=new Point(Math.Clamp(p.X,85,915),Math.Clamp(p.Y+FootLine/2,FootLine,949));
                PaintRoom();e.Handled=true;
            };
            root.MouseLeftButtonUp+=(_,e)=>{
                if(pressed?.Index!=seat)return;
                e.Handled=true;
                var a=pressed;pressed=null;root.ReleaseMouseCapture();
                if(!a.IsHeld){SelectSeat(seat);return;}
                Point p=e.GetPosition(Scene);
                var friend=life.Actors.FirstOrDefault(b=>a!=b&&Math.Abs(b.Feet.X-p.X)<62&&p.Y>b.Feet.Y-FootLine&&p.Y<b.Feet.Y+15);
                // Pathfinding uses the pre-drag location when a drop is rejected.
                a.Feet=dragOrigin;
                var answer=life.Drop(a,friend?.Feet??p);
                if(answer.Length>0)Bubble(seat,answer);
                PaintRoom();
            };
            root.LostMouseCapture+=(_,_)=>{
                if(pressed?.Index!=seat)return;
                if(pressed.IsHeld){pressed.Feet=dragOrigin;life.Home(pressed);}
                pressed=null;
            };
            root.MouseRightButtonDown+=(_,e)=>{e.Handled=true;if(pressed==null)SelectSeat(seat);};
            bodies[i]=new(root,img,shadow,tag,name,mark,shift,dir);
            People.Children.Add(root);
        }
        frames.Tick+=(_,_)=>{
            var dt=Math.Min(.15,clock.Elapsed.TotalSeconds);
            clock.Restart();
            if(!IsVisible)return;
            if(paused){UpdateEffect(dt);return;}
            Advance(dt,DateTime.Now.Hour);
        };
        clock.Start();
        frames.Start();
    }
    Point dragOrigin;

    void DrawPeople(){
        if(life==null||life.Studio!=state) {
            effects.Visibility=Visibility.Hidden;toyOwner=-1;
            life=new Life(state){Changed=Save};
            life.Speak=(seat,msg)=>{
                if(Speech.Visibility!=Visibility.Visible||DateTime.Now>=speechUntil||
                   (speaker>=0&&life.Actors[speaker].Partner==seat))
                    Bubble(seat,msg);
            };
        }
        life.Sync();
        for(int i=0;i<bodies.Length;i++){
            var body=bodies[i];var job=state.At(i).FirstOrDefault();
            var prefix=job switch {null=>"",{Attention:true}=>"! ",{Stale:true}=>"? ",{Phase:Phase.Done}=>"✓ ",{Phase:Phase.Working}=>"● ",_=>""};
            body.Name.Text=prefix+state.Name(i);
            body.Name.FontSize=mini?30:21;
            body.Name.Foreground=ColorOf(job?.Attention==true?Gold:Light);
            body.Tag.BorderBrush=ColorOf(i==selected?Gold:Member.All[i].Color);
            body.Root.ToolTip=state.Name(i)+" · "+Activity(job)+"\n拖曳移動 · 點擊互動";
        }
        PaintRoom();
    }
    void PaintRoom(){
        foreach(var a in life.Actors){
            var b=bodies[a.Index];
            bool atComputer=a.Index is 3 or 4 && a.Feet==Life.Spots[a.Index].Pos && !a.IsHeld && !a.IsMoving;
            bool seated=atComputer && a.Doing is Act.Idle or Act.Working or Act.Waiting or Act.Study;
            b.Tag.RenderTransform=atComputer?deskTag:Transform.Identity;
            var frame=a.Index switch {
                3 when seated=>codexDesk[a.Frame==8?0:1],
                4 when seated=>codexDesk[a.Doing==Act.Waiting?3:2],
                4=>whiteJacket[a.Frame],
                _=>art[Member.All[a.Index].Tool][a.Frame]
            };
            if(b.Image.Source!=frame){
                b.Image.Source=frame;
                b.Image.Height=seated?158:BodySize;
                b.Image.VerticalAlignment=VerticalAlignment.Bottom;
                // Both keyboards are just left of the chair anchors.
                b.Image.Margin=seated?new Thickness(-20,0,20,-13):default;
                b.Shadow.Visibility=seated?Visibility.Hidden:Visibility.Visible;
            }
            b.Image.Visibility=a.Doing==Act.Bathroom?Visibility.Hidden:Visibility.Visible;
            var crowded=life.Actors.Any(other=>a!=other&&Math.Abs(a.Feet.X-other.Feet.X)<115&&
                (other.Feet.Y>a.Feet.Y+12&&other.Feet.Y<a.Feet.Y+165 ||
                 Math.Abs(other.Feet.Y-a.Feet.Y)<=12&&other.Index<a.Index));
            b.Tag.Visibility=crowded&&!life.Busy(a)&&!b.Root.IsMouseOver&&selected!=a.Index?Visibility.Hidden:Visibility.Visible;
            b.Direction.ScaleX=a.Left&&(a.IsMoving||a.Partner>=0)?-1:1;
            b.Shift.X=Math.Round(a.Feet.X-BodySize/2);
            b.Shift.Y=Math.Round(a.Feet.Y-FootLine);
            if(a.Index==2) {
                bool floating=a.Frame is 9 or 11;
                orbit.Visibility=floating?Visibility.Visible:Visibility.Hidden;
                if(floating){
                    Canvas.SetLeft(orbit,a.Feet.X-56);Canvas.SetTop(orbit,a.Feet.Y-17);
                    b.Shift.Y-=Math.Round(9+6*Math.Sin(a.Time*2));
                }
            }
            Canvas.SetZIndex(b.Root,a.IsHeld?2000:(int)a.Feet.Y);
            string mark=a.Doing switch {Act.Rest when a.Index==2=>"zZ",Act.Waiting when !seated=>"!",Act.Argue=>"!",Act.Bathroom=>"WC",_=>""};
            if(b.Mark.Text!=mark)b.Mark.Text=mark;
            if(labels[a.Index] is TextBlock line && line.Text!=a.Label)line.Text=a.Label;
            if(subtitles[a.Index] is TextBlock sub){
                var desc=a.Partner>=0?$"和{state.Name(a.Partner)}碰面":Member.All[a.Index].Role;
                if(sub.Text!=desc)sub.Text=desc;
            }
        }
        if(Speech.Visibility==Visibility.Visible && speaker>=0)PositionBubble();
    }
    void PositionBubble(){
        var p=life.Actors[speaker].Feet;
        Canvas.SetLeft(Speech,Math.Clamp(p.X-Speech.DesiredSize.Width/2,15,985-Speech.DesiredSize.Width));
        double y=p.Y-BodySize-Speech.DesiredSize.Height;
        Canvas.SetTop(Speech,y<12?p.Y+38:y);
    }
    void UseTool(Act kind,string line){
        var a=life.Actors[selected];
        if(a.IsHeld)return;
        life.React(a,kind);PaintRoom();Say(line);
        reaction=kind;toyOwner=selected;effectTime=0;
        toy.Source=PixelArt.Draw(kind switch {Act.Surprise=>"玩具槌",Act.Lunch=>"愛心",_=>"水槍"});
        var paint=ColorOf(kind switch {Act.Surprise=>Gold,Act.Lunch=>"#FF8699",_=>"#74DFFE"});
        foreach(var s in sparks)s.Fill=paint;
        UpdateEffect(0);
    }
    void Advance(double dt,int hour){
        life.Step(dt,hour);
        UpdateEffect(dt);
        PaintRoom();
    }
    void UpdateEffect(double dt){
        if(toyOwner<0)return;
        effectTime+=dt;
        var a=life.Actors[toyOwner];
        if(effectTime>=1.15||a.IsHeld){
            effects.Visibility=Visibility.Hidden;toyOwner=-1;return;
        }
        effects.Visibility=Visibility.Visible;
        var t=effectTime;
        var p=a.Feet;
        double x=p.X,y=Math.Max(80,p.Y-148);
        int sign=p.X>855?-1:1;
        double hit=Math.Clamp(t/.28,0,1);
        effects.Opacity=Math.Min(1,(1.15-t)*3.2);
        double angle=reaction==Act.Surprise?55-85*Math.Sin(hit*2.15):0;
        toy.RenderTransformOrigin=new(.5,.5);
        var transform=new Matrix(sign,0,0,1,0,0);
        transform.Rotate(angle*sign);
        toy.RenderTransform=new MatrixTransform(transform);
        Canvas.SetLeft(toy,x+sign*(reaction==Act.Wave?102:60)-37);
        Canvas.SetTop(toy,Math.Max(8,y-40+(reaction switch {
            Act.Surprise=>-68+48*hit, Act.Lunch=>-60*t,_=>-4
        })));
        for(int i=0;i<sparks.Length;i++){
            var s=sparks[i];double f=i*2*Math.PI/sparks.Length;
            if(reaction==Act.Wave){
                double u=(t*1.7+i/9d)%1;
                Canvas.SetLeft(s,x+sign*(75-u*98));Canvas.SetTop(s,y-6+u*u*19+Math.Sin(f)*10);
            }else{
                double radius=Math.Max(0,t-.2)*108;
                Canvas.SetLeft(s,x+Math.Cos(f)*radius);
                Canvas.SetTop(s,y-22+Math.Sin(f)*radius+radius*radius*.008);
            }
        }
    }
    void Ask(Act act){
        if(paused){Say("先繼續自由活動吧。");return;}
        var a=life.Actors[selected];
        Say(life.Request(a,act));PaintRoom();
    }
    void UpdateFurniture(int id,Purchase changed){
        var next=state.Items.ToArray();next[id]=changed;
        var map=new Floor(next);
        if(changed.Visible && (!new Floor(next.Where((_,i)=>i!=id)).CanPlace(new Point(changed.X,changed.Y))
           ||!map.AllReachable()||life.Actors.Any(a=>!map.Open(a.Feet)))) {
            Status.Text="請選空地，保留走道、座位與家具間距";return;
        }
        state.Items[id]=changed;life.NewMap(map);
        placing=-1;Save();Refresh();
    }
}

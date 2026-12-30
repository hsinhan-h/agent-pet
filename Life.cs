using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AgentPet;

public enum Act { Idle, Working, Waiting, Coffee, Lunch, Rest, Bathroom, Study, Chat, Argue, Walk, Held, Surprise, Wave, Wander }
internal record Spot(Point Pos, Act Use);

internal sealed class Actor(int index, Point start)
{
    public int Index { get; }=index;
    public Point Feet=start;
    public Point Goal=start;
    public Act Doing;
    public Act OnArrival;
    public Queue<Point> Route=[];
    public double Remaining=2+index*1.8;
    public double Time;
    public double Distance;
    public bool Left;
    public int Partner=-1;
    public Act? QueueFor;
    public int Reservation=index;
    public bool IsMoving=>Doing==Act.Walk;
    public bool IsHeld=>Doing==Act.Held;
    public string Label=>QueueFor!=null?"排隊":Doing switch {
        Act.Held=>"被抓住",Act.Walk=>"散步",Act.Coffee=>"喝咖啡",Act.Lunch=>"吃點心",Act.Bathroom=>"洗手間",
        Act.Rest=>"休息",Act.Chat=>"聊天",Act.Argue=>"拌嘴",Act.Working=>"工作中",Act.Waiting=>"等你",
        Act.Study=>"思考",Act.Wave=>"揮手",Act.Surprise=>"嚇一跳",_=>"待命"
    };
    public int Frame=>Doing switch {
        Act.Walk=>(int)(Distance/14)%4, Act.Held or Act.Surprise=>10,
        Act.Coffee=>Time%3<2.45?6:4, Act.Lunch=>Time%3<2.5?7:4, Act.Rest=>11, Act.Study=>9, Act.Wave=>5,
        Act.Chat=>Time%3<1.3?5:4, Act.Argue=>Time%2<1?10:9,
        Act.Waiting=>5, Act.Working=>Time%8<6.6?8:9,
        _=>4
    };
    public void Pose(Act act,double seconds){
        Doing=act;Time=0;Remaining=seconds;
    }
}

public record Encounter(DateTimeOffset At,int First,int Second,bool Debate);

internal sealed class Life
{
    // Seats, food/drink, exit, conversation pairs, sofa and quiet spots.
    public static readonly Spot[] Spots=[
        new(new(140,340),Act.Idle), new(new(500,340),Act.Idle),new(new(800,320),Act.Study),
        new(new(220,600),Act.Idle),new(new(220,800),Act.Idle),new(new(820,760),Act.Rest),
        new(new(800,480),Act.Coffee),new(new(500,720),Act.Lunch),new(new(920,440),Act.Bathroom),
        new(new(440,420),Act.Chat),new(new(560,420),Act.Chat),
        new(new(720,760),Act.Rest),new(new(380,860),Act.Study),new(new(360,420),Act.Wander),
        new(new(640,440),Act.Wander),new(new(580,880),Act.Wander),
        new(new(320,560),Act.Wander),new(new(640,580),Act.Study),
        new(new(360,720),Act.Lunch),new(new(260,420),Act.Coffee)
    ];
    public readonly Actor[] Actors;
    public readonly Studio Studio;
    public Floor Map {get;private set;}
    public Action<int,string>? Speak;
    public Action? Changed;
    readonly Random rng;
    readonly Act[] duties=new Act[6];
    public Life(Studio studio,int? seed=null){
        Studio=studio;Map=new(studio.Items);
        rng=seed.HasValue?new(seed.Value):new Random();
        Actors=Enumerable.Range(0,6).Select(i=>new Actor(i,Spots[i].Pos){Doing=Spots[i].Use}).ToArray();
        Sync();
    }
    public void Sync(){
        foreach(var a in Actors){
            var j=Studio.At(a.Index).FirstOrDefault();
            var duty=j?.Attention==true?Act.Waiting:j is {Phase:Phase.Working,Stale:false}?Act.Working:Act.Idle;
            if(duties[a.Index]==duty)continue;
            duties[a.Index]=duty;
            if(!a.IsHeld) {
                if(duty!=Act.Idle)Home(a);
                else a.Pose(Act.Wave,2);
            }
        }
    }
    public void NewMap(Floor map){
        Map=map;
        foreach(var a in Actors.Where(a=>a.IsMoving)){
            var path=Route(a,a.Goal);
            if(path==null)Home(a);else a.Route=path;
        }
    }
    public bool Busy(Actor a)=>duties[a.Index]!=Act.Idle;
    bool Available(int spot,Actor a)=>!Actors.Any(b=>a!=b && (b.Reservation==spot ||
        (!b.IsMoving && !b.IsHeld && (b.Feet-Spots[spot].Pos).Length<76)));
    Queue<Point>? Route(Actor a,Point goal)=>Map.Route(a.Feet,goal,Actors.Where(b=>b!=a).Select(b=>b.Feet).ToArray());
    void BreakPair(Actor a){
        a.QueueFor=null;
        if(a.Partner<0)return;
        var b=Actors[a.Partner];a.Partner=b.Partner=-1;
        b.Route.Clear();b.Pose(Act.Idle,1.5);
    }
    void Set(Actor a,Point pos,int spot,Act next,Queue<Point> path){
        a.Route=path;a.Goal=pos;a.OnArrival=next;a.Reservation=spot;
        a.Pose(Act.Walk,0);
        if(path.Count==0)Arrive(a);
    }
    bool Go(Actor a,int k,Act next){
        var goal=Spots[k].Pos;var path=Route(a,goal);
        if(path==null)return false;
        BreakPair(a);Set(a,goal,k,next,path);return true;
    }
    public void Home(Actor a){
        if(!Go(a,a.Index,duties[a.Index])) {
            BreakPair(a);a.Feet=Spots[a.Index].Pos;a.Reservation=a.Index;
            a.Route.Clear();ArriveHome(a);
        }
    }
    void ArriveHome(Actor a)=>a.Pose(duties[a.Index],Busy(a)?double.PositiveInfinity:rng.Next(4,9));
    public string Visit(Actor a, Point p){
        if(Busy(a)||a.IsHeld)return "等手上的工作告一段落再去吧。";
        var goal=Floor.Snap(p);
        if(!Map.Open(goal)||Actors.Any(b=>a!=b&&((goal-b.Goal).Length<70||(goal-b.Feet).Length<70)))return "換一個空位吧。";
        var path=Route(a,goal);
        if(path==null)return "這裡走不到。";
        BreakPair(a);
        Set(a,goal,-1,Act.Wander,path);
        return "這就來！";
    }
    public string Request(Actor a,Act kind){
        if(a.IsHeld)return "請先把我放下。";
        if(kind==Act.Idle){Home(a);return "回到自己的座位。";}
        if(Busy(a))return "先處理手上的任務吧。";
        if(kind==Act.Chat) return Pair(a)?"去找同事聊聊。":"現在沒有空閒搭檔或討論位置。";
        for(int i=6;i<Spots.Length;i++)
            if(Spots[i].Use==kind&&Available(i,a)&&Go(a,i,kind))return kind switch {
                Act.Coffee=>"去喝杯咖啡。",Act.Lunch=>"點心時間！",Act.Rest=>"沙發借我一下。",_=>"出發。"
            };
        if(kind==Act.Coffee || kind==Act.Lunch || kind==Act.Rest){
            BreakPair(a);a.Route.Clear();a.Reservation=-1;a.QueueFor=kind;
            a.Pose(Act.Idle,1);
            return "有人在用，我排一下隊。";
        }
        return "位置有人，晚一點再去。";
    }
    public void React(Actor a,Act act){
        if(a.IsHeld)return;
        BreakPair(a);a.Route.Clear();a.Pose(act,2.5);
    }
    public void Pick(Actor a) {
        BreakPair(a);a.Route.Clear();a.Reservation=-1;a.Pose(Act.Held,double.PositiveInfinity);
    }
    public string Drop(Actor a,Point p) {
        var other=Actors.FirstOrDefault(b=>b!=a&&!b.IsHeld&&(b.Feet-p).Length<74);
        if(other!=null && !Busy(a)&&!Busy(other)&&other.Partner<0&&!other.IsMoving){
            foreach(var dx in new[]{120,-120,100,-100}){
                var beside=Floor.Snap(other.Feet+new Vector(dx,0));
                if(!Map.Open(beside)||Actors.Any(b=>b!=a&&b!=other&&(b.Feet-beside).Length<85))continue;
                a.Feet=beside;StartTalk(a,other);return "";
            }
        }
        if(other!=null){Home(a);return "小心撞到同事！";}
        var nearest=Enumerable.Range(0,Spots.Length).OrderBy(k=>(Spots[k].Pos-p).Length).First();
        var spot=Spots[nearest];
        bool sofa=p.X>=690&&p.X<=961&&p.Y>=639&&p.Y<=800;
        if(sofa){
            nearest=new[]{5,11}.FirstOrDefault(k=>Available(k,a),-1);
            if(nearest<0){Home(a);return "沙發滿座啦。";}
            spot=Spots[nearest];
        }
        if(sofa||(spot.Pos-p).Length<=55){
            if(!Available(nearest,a)){Home(a);return "這裡有人了。";}
            a.Feet=spot.Pos;a.Reservation=nearest;
            if(nearest==a.Index&&!sofa){ArriveHome(a);return "到位！";}
            a.Pose(spot.Use==Act.Chat?Act.Wave:spot.Use,Busy(a)?1.5:6);
            return sofa?"這張沙發剛剛好。":nearest<6?"借坐一下，不會換掉我的座位。":"在這裡停一下。";
        }
        if(!Map.Open(p)){Home(a);return "這裡站不住，回座位吧。";}
        a.Feet=Floor.Snap(p);a.Pose(Act.Wave,2);return "平安降落！";
    }

    bool Pair(Actor a){
        if(a.Partner>=0 || !Available(9,a)||!Available(10,a))return false;
        var b=Actors.Where(b=>b!=a&&!Busy(b)&&b.Partner<0&&b.Doing is Act.Idle or Act.Wander or Act.Study)
            .OrderBy(b=>(b.Feet-a.Feet).Length).FirstOrDefault();
        if(b==null)return false;
        int l=a.Feet.X<b.Feet.X?9:10,r=19-l;
        var first=Route(a,Spots[l].Pos);var second=Route(b,Spots[r].Pos);
        if(first==null||second==null)return false;
        a.Partner=b.Index;b.Partner=a.Index;
        Set(a,Spots[l].Pos,l,Act.Chat,first);Set(b,Spots[r].Pos,r,Act.Chat,second);return true;
    }

    void StartTalk(Actor a,Actor b) {
        a.Partner=b.Index;b.Partner=a.Index;
        a.Left=a.Feet.X>b.Feet.X;b.Left=!a.Left;
        bool debate=rng.Next(4)==0;
        a.Pose(debate?Act.Argue:Act.Chat,6);
        b.Pose(a.Doing,6);
        var first=Math.Min(a.Index,b.Index);var second=Math.Max(a.Index,b.Index);
        var now=DateTimeOffset.Now;
        if(!Studio.Encounters.Any(x=>x.First==first&&x.Second==second&&now-x.At<TimeSpan.FromMinutes(3))){
            Studio.Encounters.Add(new(now,first,second,debate));
            Changed?.Invoke();
        }
        var familiar=Studio.Encounters.Count(e=>e.First==first&&e.Second==second)>=3;
        Speak?.Invoke(first,debate?"最後那塊披薩是我的！":familiar?"老搭檔，還是老樣子？":Member.All[first].Tool switch {
            "Grok"=>"你覺得沙發加裝火箭怎樣？","Claude"=>"休息一下，一起喝杯咖啡？",
            "Antigravity"=>"來一局快棋？",_=>"要一起吃點心嗎？"
        });
    }
    void Arrive(Actor a){
        a.Feet=a.Goal;
        if(a.Partner>=0) {
            var b=Actors[a.Partner];
            a.Pose(Act.Idle,double.PositiveInfinity);
            if(!b.IsMoving)StartTalk(a,b);
            return;
        }
        if(a.Reservation==a.Index)ArriveHome(a);
        else a.Pose(a.OnArrival,a.OnArrival switch {
            Act.Bathroom=>5,Act.Rest=>rng.Next(9,17),Act.Wander=>rng.Next(2,6),_=>rng.Next(6,11)
        });
    }
    void Choose(Actor a,int hour){
        if(a.QueueFor is Act waiting){Request(a,waiting);return;}
        if(a.Partner>=0){BreakPair(a);Home(a);return;}
        if(Busy(a)){Home(a);return;}
        if(a.Doing is Act.Surprise or Act.Wave || a.Reservation<0){Home(a);return;}
        if(a.Reservation>=6 && rng.Next(10)<6){Home(a);return;}
        if(rng.Next(4)==0 && Pair(a))return;
        if(a.Index==5&&a.Reservation==5&&a.Doing!=Act.Rest){a.Pose(Act.Rest,9);return;}
        var preferred=hour switch{>=11 and <14 or >=18 and <20=>Act.Lunch,<7 or >=22=>Act.Rest,_=>Act.Coffee};
        var list=Enumerable.Range(6,Spots.Length-6).Where(k=>k!=9&&k!=10&&k!=a.Reservation&&Available(k,a))
            .OrderBy(k=>rng.NextDouble()-(Spots[k].Use==preferred?.34:0)).ToArray();
        foreach(int k in list)if(Go(a,k,Spots[k].Use))return;
        Home(a);
    }
    public void Step(double delta,int hour){
        foreach(var a in Actors){
            if(a.IsHeld)continue;
            a.Time+=delta;
            if(a.IsMoving){
                double budget=delta*(a.Index==1?91:113);
                while(budget>0&&a.Route.TryPeek(out var target)){
                    var d=target-a.Feet;
                    if(Math.Abs(d.X)>.5)a.Left=d.X<0;
                    var step=Math.Min(budget,d.Length);
                    if(d.Length<=budget){a.Feet=target;a.Route.Dequeue();}
                    else a.Feet+=d*(step/d.Length);
                    budget-=step;a.Distance+=step;
                }
                if(a.Route.Count==0)Arrive(a);
            }else{
                if(a.Partner>=0 && a.Index> a.Partner && a.Remaining>3 && a.Remaining-delta<=3)
                    Speak?.Invoke(a.Index,a.Doing==Act.Argue?"好啦，一人一半。":"好，等我拿杯咖啡！");
                a.Remaining-=delta;
                if(a.Remaining<=0)Choose(a,hour);
            }
        }
    }
}

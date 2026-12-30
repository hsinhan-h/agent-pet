using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AgentPet;

// Positions are feet, in the same 1000 x 1000 coordinates as the room canvas.
internal sealed class Floor
{
    const int Step=20;
    static readonly Rect[] Solid = [
        new(0,0,1000,188), new(0,0,124,240), new(164,224,171,144),
        new(354,160,100,90), new(539,140,182,125), new(715,120,235,89),
        new(865,213,135,152), new(0,400,159,292),
        new(0,515,176,170), new(0,611,275,68),
        new(0,710,168,168), new(0,809,290,70),
        new(392,447,210,190), new(676,489,324,151),
        new(642,640,358,78), new(595,778,405,102)
    ];
    readonly HashSet<Point> free=[];
    public static Point Snap(Point p)=>new(Math.Round(p.X/Step)*Step,Math.Round(p.Y/Step)*Step);
    public bool Open(Point p)=>free.Contains(Snap(p));
    public bool CanPlace(Point p) => Open(p)&&Life.Spots.All(x=>(x.Pos-p).Length>58);
    public Floor(IEnumerable<Purchase> items) {
        var props=items.Where(x=>x.Visible).Select(x=>new Point(x.X,x.Y+15)).ToArray();
        for(int x=80;x<=920;x+=Step)
            for(int y=200;y<=900;y+=Step){
                var p=new Point(x,y);
                if(!Solid.Any(r=>r.Contains(p))&&props.All(f=>(f-p).Length>49)) free.Add(p);
            }
    }

    public bool AllReachable() {
        var seen=new HashSet<Point>();
        var frontier=new Queue<Point>();
        frontier.Enqueue(Life.Spots[0].Pos);
        while(frontier.TryDequeue(out var p)){
            if(!free.Contains(p)||!seen.Add(p))continue;
            foreach(var v in Moves)frontier.Enqueue(p+v);
        }
        return Life.Spots.All(s=>seen.Contains(s.Pos));
    }

    static readonly Vector[] Moves=[new(Step,0),new(-Step,0),new(0,Step),new(0,-Step),
        new(Step,Step),new(-Step,Step),new(Step,-Step),new(-Step,-Step)];

    // A* avoids furniture corners, and prefers paths with room around coworkers.
    public Queue<Point>? Route(Point start, Point goal, Point[] neighbors) {
        start=Snap(start); goal=Snap(goal);
        if(!free.Contains(goal)||!free.Contains(start))return null;
        var costs=new Dictionary<Point,double>{{start,0}};
        var prev=new Dictionary<Point,Point>();
        var open=new PriorityQueue<Point,double>();
        open.Enqueue(start,0);
        while(open.TryDequeue(out var here,out _)){
            if(here==goal) {
                var rev=new Stack<Point>();
                while(here!=start){rev.Push(here);here=prev[here];}
                return new Queue<Point>(rev);
            }
            foreach(var d in Moves) {
                var q=here+d;
                if(!free.Contains(q))continue;
                if(d.X!=0 && d.Y!=0 && (!free.Contains(new Point(here.X,q.Y))||!free.Contains(new Point(q.X,here.Y))))continue;
                double cost=costs[here]+d.Length;
                foreach(var n in neighbors) if((q-n).LengthSquared<4900)cost+=35;
                if(costs.TryGetValue(q,out var old)&&old<=cost)continue;
                prev[q]=here;costs[q]=cost;
                open.Enqueue(q,cost+(q-goal).Length);
            }
        }
        return null;
    }
}

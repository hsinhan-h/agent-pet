using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgentPet;

public record Member(string Tool, string Name, string Role, string Color, double X, double Y,
    string Intro, string Mallet, string Water, string Treat)
{
    public static readonly Member[] All = [
        new("Grok","Grok","狂人發明家","#FFCD51",.207,.234,"等我擰緊這顆螺絲。你想先看哪個任務？","槌子歸我了。還有扳手嗎？","嘿！我的水槍可是加壓版。","吃完這個，火箭就能升空了。"),
        new("Claude","Claude","執行長","#FF9465",.498,.222,"我把目前的紀錄整理好了。","剛才是閉門會議。你為什麼帶槌子進來？","請把眼鏡布交給我。","先把最後一塊留給同事。"),
        new("Antigravity","Antigravity","反重力棋士","#CEABFF",.795,.211,"先找出最容易驗證的那一步。","有趣。現在你要怎麼敲第二下？","你看，水珠也能繞行。","等我找一下，方糖又飄走了。"),
        new("Codex","Codex","程式設計師","#56E2CE",.195,.521,"在看螢幕，還是在看我？","親愛的，你要看剛才的結果嗎？","等一下，別弄濕我的耳機。","這塊蛋糕倒是挺有品味。"),
        new("Codex","小測","測試工程師","#56E2CE",.19,.737,"遇到需要決定的事，我會舉手。","我醒著。先看看最近一筆紀錄？","防水測試？這次沒過。","我先替你做個口味測試。"),
        new("Grok","火箭哥","休息區常客","#FFCD51",.827,.711,"沙發的承重測試還在進行。","被你抓到了。槌子借我一下。","好啦，這下完全醒了！","再一片披薩就起床。")
    ];
}

public record Signal(string Tool, string Id, string Event, string Project, string Action, DateTimeOffset When);
public record Entry(DateTimeOffset At, string Note);
public record Reward(string Task, string Tool, string Project, DateTimeOffset Completed, DateTimeOffset? Accepted);
public record Purchase(string Item, int Price, DateTimeOffset At, double X, double Y, bool Visible = true);

public enum Phase { Idle, Working, Approval, Review, Interrupted, Failed, Done, Closed }

public sealed class Job
{
    public string Id { get; set; } = "";
    public int Seat { get; set; }
    public string Project { get; set; } = "";
    public string TaskId { get; set; } = "";
    public Phase Phase { get; set; }
    public List<Entry> Log { get; set; } = [];
    [JsonIgnore] public bool Attention => Phase is Phase.Review or Phase.Approval or Phase.Failed or Phase.Interrupted;
    [JsonIgnore] public bool Stale => Phase == Phase.Working && Log.Count>0 && DateTimeOffset.Now - Log[^1].At > TimeSpan.FromMinutes(15);
    [JsonIgnore] public string Status => Phase switch {
        Phase.Working => Stale ? "狀態未知" : "工作中", Phase.Approval => "等授權", Phase.Review => "待確認",
        Phase.Interrupted => "已中斷", Phase.Failed => "有錯誤", Phase.Done => "已完成",
        Phase.Closed => "已離線", _ => "待命"
    };
}

public sealed class Studio
{
    public Dictionary<int,string> Names { get; set; } = [];
    public List<Job> Jobs { get; set; } = [];
    public List<Reward> Rewards { get; set; } = [];
    public List<Purchase> Items { get; set; } = [];
    public List<Encounter> Encounters { get; set; } = [];
    public bool Pinned { get; set; } = true;
    public double MiniSize { get; set; } = 312;
    [JsonIgnore] public int Coins => Rewards.Sum(r=>r.Accepted==null ? 10 : 15) - Items.Sum(i=>i.Price);
    public string Name(int seat) => Names.GetValueOrDefault(seat,Member.All[seat].Name);
    public IEnumerable<Job> At(int seat) => Jobs.Where(j=>j.Seat==seat).OrderByDescending(j=>j.Attention)
        .ThenByDescending(j=>j.Phase==Phase.Working).ThenByDescending(j=>j.Log.LastOrDefault()?.At);

    public bool Apply(Signal e)
    {
        if(!Member.All.Any(m=>m.Tool==e.Tool) || string.IsNullOrWhiteSpace(e.Id)) return false;
        var id=e.Tool+"/"+e.Id;
        var j=Jobs.Find(j=>j.Id==id);
        if(j!=null && j.Log.Count>0 && e.When<=j.Log[^1].At) return false;
        if(j==null) {
            var seat=Enumerable.Range(0,Member.All.Length).Where(i=>Member.All[i].Tool==e.Tool)
                .OrderBy(i=>At(i).Count(x=>x.Phase is not (Phase.Closed or Phase.Done)))
                .ThenBy(i=>At(i).Count()).First();
            j=new Job {Id=id,Seat=seat,Project=e.Project};
            Jobs.Add(j);
        }
        if(e.Project.Length>0) j.Project=e.Project;
        if(e.Event=="UserPromptSubmit" || j.TaskId=="" || (j.Phase==Phase.Done && e.Event=="PreToolUse"))
            j.TaskId=id+"/"+e.When.UtcTicks;
        var (phase,note)=e.Event switch {
            "SessionStart" => (Phase.Idle,"工作階段已連線"),
            "UserPromptSubmit" => (Phase.Working,"已收到任務"),
            "PermissionRequest" => (Phase.Approval,"請回原工具確認授權"),
            "PreToolUse" => (Phase.Working,"使用工具 · "+e.Action),
            "PostToolUse" => (Phase.Working,"工具已回傳 · "+e.Action),
            "PostToolUseFailure" => (Phase.Failed,"工具回報錯誤 · "+e.Action),
            "Interrupt" => (Phase.Interrupted,"工作已中斷"),
            "StopFailure" => (Phase.Failed,"本輪發生錯誤"),
            "Stop" => (j.Phase==Phase.Done?Phase.Done:Phase.Review,"本輪結束，請確認成果"),
            "SessionEnd" => (j.Phase is Phase.Done or Phase.Review ? j.Phase : Phase.Closed,"工作階段已關閉"),
            _ => (j.Phase,"")
        };
        if(note.Length==0) return false;
        j.Phase=phase;
        j.Log.Add(new(e.When,note));
        if(j.Log.Count>16) j.Log.RemoveAt(0);
        return true;
    }

    public bool Complete(Job j) {
        if(!Jobs.Contains(j) || j.Phase!=Phase.Review || Rewards.Any(r=>r.Task==j.TaskId)) return false;
        Rewards.Add(new(j.TaskId,Member.All[j.Seat].Tool,j.Project,DateTimeOffset.Now,null));
        j.Phase=Phase.Done;
        return true;
    }
    public bool Accept(string task) {
        int i=Rewards.FindIndex(r=>r.Task==task && r.Accepted==null);
        if(i<0) return false;
        Rewards[i]=Rewards[i] with {Accepted=DateTimeOffset.Now};
        return true;
    }
    public bool Buy(Purchase item) {
        if(item.Price<=0 || Coins<item.Price || Items.Any(x=>x.Item==item.Item)) return false;
        Items.Add(item); return true;
    }

    public static Studio Open(string file) => File.Exists(file)
        ? JsonSerializer.Deserialize<Studio>(File.ReadAllBytes(file)) ?? throw new InvalidDataException("存檔格式錯誤")
        : new();
    public void Save(string file) {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllBytes(file+".new",JsonSerializer.SerializeToUtf8Bytes(this));
        File.Move(file+".new",file,true);
    }
}

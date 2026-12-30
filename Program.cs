using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Windows;

namespace AgentPet;

static class Program
{
    internal static readonly string Home=Environment.GetEnvironmentVariable("AGENTPET_DATA_DIR") is string root && Path.IsPathFullyQualified(root)
        ? root : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AgentPet");

    const string StudioName=@"Local\AgentPet.Studio", OpenName=@"Local\AgentPet.Open";

    [STAThread]
    static int Main(string[] args)
    {
        if(args.Length==2 && args[0]=="--hook") {
            try {
                var at=DateTimeOffset.Now;
                using var input=Console.OpenStandardInput();
                var sig=Hooks.Read(args[1],input,at);
                if(sig!=null) Hooks.Publish(Home,sig);
            } catch { /* A disconnected companion must never block the source tool. */ }
            return 0;
        }
        var test=args.Length==1 && args[0]=="--check";
        try {
            using var guard=new Mutex(true,test?null:StudioName,out bool first);
            if(!first) {
                using var focus=EventWaitHandle.OpenExisting(OpenName);
                focus.Set(); return 0;
            }
            using var open=new EventWaitHandle(false,EventResetMode.AutoReset,test?null:OpenName);
            var app=new Application();
            if(test) { CheckNames(); MainWindow.Check(); return 0; }
            return app.Run(new MainWindow(Home,open));
        } catch(Exception ex) {
            if(test) File.WriteAllText("check-error.txt",ex.ToString());
            else MessageBox.Show("無法啟動工作室，請檢查本機存檔與執行環境。\n"+ex.Message,"Agent Pet");
            return 1;
        }
    }

    // Windows rejects a bad kernel object name only when it is created; the suffix avoids a running studio.
    static void CheckNames()
    {
        var suffix=Guid.NewGuid().ToString("N");
        using var guard=new Mutex(false,StudioName+suffix);
        using var open=new EventWaitHandle(false,EventResetMode.AutoReset,OpenName+suffix);
    }
}

static class Hooks
{
    public static Signal? Read(string tool,Stream stream,DateTimeOffset now)
    {
        if(tool!="Codex" && tool!="Claude") return null;
        using var payload=JsonDocument.Parse(stream);
        var root=payload.RootElement;
        string Get(string key) => root.TryGetProperty(key,out var v) && v.ValueKind==JsonValueKind.String ? v.GetString()! : "";
        var evt=Get("hook_event_name");
        if(evt is not ("SessionStart" or "SessionEnd" or "PreToolUse" or "PostToolUse" or "PostToolUseFailure"
            or "PermissionRequest" or "UserPromptSubmit" or "Stop" or "StopFailure" or "Interrupt")) return null;
        var id=Get("session_id");
        if(id.Length is 0 or >160 || !id.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-')) return null;
        var project=Path.GetFileName(Get("cwd").TrimEnd('/','\\'));
        var action=Get("tool_name") switch {
            "Bash" or "PowerShell" or "shell_command" or "exec_command" or "shell" => "終端機",
            "Read" or "read_file" => "讀取檔案",
            "Write" or "Edit" or "apply_patch" => "修改檔案",
            "Glob" or "Grep" or "WebSearch" => "搜尋",
            "Task" or "Agent" or "spawn_agent" => "委派",
            _ => "其他工具"
        };
        return new(tool,id,evt,project[..Math.Min(64,project.Length)],action,now);
    }

    public static void Publish(string home,Signal signal)
    {
        var dir=Directory.CreateDirectory(Path.Combine(home,"inbox"));
        string target=Path.Combine(dir.FullName,$"{signal.When.UtcTicks:D19}-{Guid.NewGuid():N}.json");
        File.WriteAllBytes(target+".tmp",JsonSerializer.SerializeToUtf8Bytes(signal));
        File.Move(target+".tmp",target);
    }

    public static bool Drain(string home,Studio studio)
    {
        var inbox=Directory.CreateDirectory(Path.Combine(home,"inbox"));
        var files=inbox.GetFiles("*.json").OrderBy(f=>f.Name).Take(150).ToArray();
        if(files.Length==0) return false;
        foreach(var f in files) {
            try {
                var signal=JsonSerializer.Deserialize<Signal>(File.ReadAllBytes(f.FullName));
                if(signal is { Id:not null, Project:not null, Event:not null }) studio.Apply(signal);
            } catch(JsonException) { f.MoveTo(f.FullName+".invalid"); }
        }
        studio.Save(Path.Combine(home,"studio.json"));
        foreach(var f in files) if(f.Extension==".json") f.Delete();
        return true;
    }
}

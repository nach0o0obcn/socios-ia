// Elección por tarea. No hay llamadas de prueba que gasten tokens.
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

static partial class Socios
{
    static string CodexExe;
    static readonly object HealthLock = new object();
    static DateTime HealthUntil;
    static volatile bool HasClaude, HasCodex;
    static volatile string LocalModel = "";

    static string FindCodex()
    {
        var bin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OpenAI", "Codex", "bin");
        if (Directory.Exists(bin)) {
            var known = new DirectoryInfo(bin).GetFiles("codex.exe", SearchOption.AllDirectories)
                .OrderByDescending(f => f.LastWriteTimeUtc).FirstOrDefault();
            if (known != null) return known.FullName;
        }
        foreach (var dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';')) {
            if (!Path.IsPathRooted(dir.Trim())) continue;
            var exe = Path.Combine(dir.Trim(), "codex.exe");
            if (File.Exists(exe)) return exe;
        }
        return null;
    }

    static ProcessStartInfo Command(string file, string args, string dir)
    {
        var psi = new ProcessStartInfo(file,args) {
            UseShellExecute=false, CreateNoWindow=true, WorkingDirectory=dir,
            RedirectStandardInput=true, RedirectStandardOutput=true, RedirectStandardError=true,
            StandardOutputEncoding=Encoding.UTF8, StandardErrorEncoding=Encoding.UTF8
        };
        foreach (var name in psi.EnvironmentVariables.Keys.Cast<string>().ToList())
            if (Regex.IsMatch(name, "^(CLAUDE|ANTHROPIC|OPENAI_|CODEX_API_KEY)", RegexOptions.IgnoreCase))
                psi.EnvironmentVariables.Remove(name);
        return psi;
    }

    static bool SignedIn(bool codex)
    {
        string exe=codex ? CodexExe : ClaudeExe;
        if (exe==null) return false;
        try {
            using (var p = Process.Start(Command(exe, codex ? "login status" : "auth status", AppDir))) {
                p.StandardInput.Close();
                var stdout=p.StandardOutput.ReadToEndAsync();
                var stderr=p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(15000)) { p.Kill(); return false; }
                if (p.ExitCode!=0) return false;
                return codex ? (stdout.Result+stderr.Result).IndexOf("Logged in using ChatGPT", StringComparison.OrdinalIgnoreCase)>=0
                    : Regex.IsMatch(stdout.Result, "\"loggedIn\"\\s*:\\s*true");
            }
        } catch { return false; }
    }

    static void CheckEngines(bool force)
    {
        lock(HealthLock) {
            if(!force && HealthUntil>DateTime.UtcNow) return;
            var a=System.Threading.Tasks.Task.Run(()=>SignedIn(false));
            HasCodex=SignedIn(true);
            HasClaude=a.Result;
            LocalModel="";
            try {
                var response=Json.DeserializeObject(RequestText("http://127.0.0.1:11434/api/tags",null,null,1500)) as Dictionary<string,object>;
                foreach (Dictionary<string,object> model in (object[])response["models"]) {
                    var name=Str(model,"name");
                    if (name.Length>0 && !Regex.IsMatch(name,"cloud|embed|remote",RegexOptions.IgnoreCase) &&
                        !model.ContainsKey("remote_host") && !model.ContainsKey("remote_model")) {LocalModel=name;break;}
                }
            } catch {}
            HealthUntil=DateTime.UtcNow.AddMinutes(2);
        }
    }

    class Route
    {
        public string engine, model, why;
        public string label { get {return engine=="claude" ? "Claude "+char.ToUpper(model[0])+model.Substring(1) :
            engine=="codex" ? "Codex" : engine=="local" ? "Ollama · "+model : "Sin conexión";} }
    }

    static Route Choose(string text, string chat, bool files, bool source, Options prefs, bool claude, bool codex, string local)
    {
        var s=text.ToLowerInvariant().Trim();
        bool formal=s.StartsWith("/junta");
        bool complex=formal || Regex.IsMatch(s,@"\b(estrategia|auditoría|auditoria|rentabilidad|escenarios|viabilidad|plan de negocio|presupuesto anual)\b");
        bool office=files || formal || chat.StartsWith("ag_") || Regex.IsMatch(s,@"\b(archivos?|documentos?|actas?|carpeta|guarda|escribe en|agentes?|busca en internet|adjunt\w*)\b");
        bool technical=Regex.IsMatch(s,@"\b(código|codigo|programa[r]?|programación|depura|bug|python|javascript|typescript|sql|compila\w*|css|html|c#|git)\b");
        bool simple=s.Length<350 && Regex.IsMatch(s,@"^(hola|gracias|buenos días|resume|resumir|traduce|traducir|corrige|reescribe|saluda|clasifica)\b");
        bool plain=!office && !source && chat!="junta";
        if (plain && technical && codex && prefs.codex)
            return new Route{engine="codex",model="codex",why="Consulta técnica de solo lectura"};
        if (plain && prefs.local && local.Length>0 && (!claude || (simple && prefs.priority=="ahorro")))
            return new Route{engine="local",model=local,why="Consulta de texto en este PC"};
        if (!claude)
            return new Route{engine="none",model="",why="Inicia sesión en Claude para esta tarea."};
        if (complex && prefs.priority=="calidad")
            return new Route{engine="claude",model="opus",why="Análisis complejo con prioridad de calidad"};
        if (!office && !source && !complex && chat!="junta" && (simple || (prefs.priority=="ahorro" && s.Length<500)) && prefs.priority!="calidad")
            return new Route{engine="claude",model="haiku",why="Consulta breve"};
        return new Route{engine="claude",model="sonnet",why=source?"Lectura aislada de una conexión":office?"Trabajo de oficina":complex?"Análisis y decisiones":"Uso general"};
    }

    static Route Plan(Dictionary<string,object> body)
    {
        CheckEngines(false);
        var files=body.ContainsKey("adjuntos") ? body["adjuntos"] as System.Collections.ICollection : null;
        return Choose(Str(body,"texto"),Safe(Str(body,"c")),files!=null && files.Count>0,
            Str(body,"source")!="",Settings(),HasClaude,HasCodex,LocalModel);
    }

    static readonly Dictionary<string,HttpWebRequest> Requests=new Dictionary<string,HttpWebRequest>();
    static string TextOnly(Route plan,string c,string text)
    {
        const string role="Eres un asesor de Socios. Contesta en español solo a la consulta actual. No tienes acceso a la oficina ni a otras conversaciones. No ejecutes acciones externas.";
        if(plan.engine=="local") {
            var post=Json.Serialize(new { model=plan.model,stream=false,messages=new[]{new{role="system",content=role},new{role="user",content=text}} });
            var data=Json.Deserialize<Dictionary<string,object>>(RequestText("http://127.0.0.1:11434/api/chat",post,null,120000,c));
            return Str((Dictionary<string,object>)data["message"],"content");
        }

        string work=Path.Combine(AppDir,"Consulta-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try {
            var psi=Command(CodexExe,"exec --sandbox read-only --skip-git-repo-check --ignore-user-config --ignore-rules --ephemeral --json -",work);
            using(var p=Process.Start(psi)) {
                lock(Running) Running[c]=p;
                try {
                    p.BeginErrorReadLine();
                    var read=p.StandardOutput.ReadToEndAsync();
                    var bytes=Encoding.UTF8.GetBytes(role+"\n\n"+text);
                    p.StandardInput.BaseStream.Write(bytes,0,bytes.Length);
                    p.StandardInput.Close();
                    if(!p.WaitForExit(180000)){p.Kill();throw new TimeoutException();}
                    if(p.ExitCode!=0) throw new InvalidOperationException();
                    string answer="";
                    foreach(var line in read.Result.Split('\n')) {
                        if(!line.StartsWith("{")) continue;
                        var ev=Json.Deserialize<Dictionary<string,object>>(line);
                        if(Str(ev,"type")!="item.completed" || !ev.ContainsKey("item")) continue;
                        var item=ev["item"] as Dictionary<string,object>;
                        if(item!=null && Str(item,"type")=="agent_message") answer=Str(item,"text");
                    }
                    return answer;
                } finally {lock(Running) {Process x;if(Running.TryGetValue(c,out x) && x==p)Running.Remove(c);}}
            }
        } finally {try { Directory.Delete(work,false); } catch(IOException){}}
    }
}

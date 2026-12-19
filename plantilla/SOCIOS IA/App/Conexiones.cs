// Conexiones de lectura, independientes de la carpeta que Claude puede editar.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

static partial class Socios
{
    static string AppDir;
    static readonly object SettingsLock=new object();
    class Link {public string target, chat;}
    class Options {
        public string priority="equilibrado";
        public bool codex=false,local=false;
        public Dictionary<string,Link> links=new Dictionary<string,Link>();
        public string client, secret, refresh;
    }
    static string SettingsFile {get{return Path.Combine(AppDir,"ajustes.dat");}}
    static Options Settings()
    {
        lock(SettingsLock) {
            if(!File.Exists(SettingsFile)) return new Options();
            var plain=ProtectedData.Unprotect(File.ReadAllBytes(SettingsFile),null,DataProtectionScope.CurrentUser);
            return Json.Deserialize<Options>(Encoding.UTF8.GetString(plain));
        }
    }
    static void SaveOptions(Options o)
    {
        var encrypted=ProtectedData.Protect(Encoding.UTF8.GetBytes(Json.Serialize(o)),null,DataProtectionScope.CurrentUser);
        string file=SettingsFile;
        File.WriteAllBytes(file+".tmp",encrypted);
        if(File.Exists(file)) File.Replace(file+".tmp",file,null); else File.Move(file+".tmp",file);
    }

    class Snapshot { public string chat, key, content; public DateTime until; }
    static readonly Dictionary<string,Snapshot> Previews=new Dictionary<string,Snapshot>();
    static void Forget(string key)
    {
        foreach(var id in Previews.Where(x=>x.Value.until<DateTime.UtcNow || x.Value.key==key).Select(x=>x.Key).ToList())Previews.Remove(id);
    }
    static string TakeSnapshot(string id,string chat)
    {
        lock(SettingsLock) {
            Forget("");
            Snapshot shot;
            if(!Previews.TryGetValue(id,out shot) || shot.chat!=chat) return null;
            Previews.Remove(id);
            return shot.content;
        }
    }

    static object Overview()
    {
        var o=Settings();
        var login=Pending;
        return new { o.priority,o.codex,o.local,o.links, claude=HasClaude, codexReady=HasCodex,
            localModel=LocalModel, drivePending=login!=null && login.until>DateTime.UtcNow };
    }
    static void Control(HttpListenerContext ctx)
    {
        if(ctx.Request.HttpMethod!="POST") {TryError(ctx,405,"Usa POST.");return;}
        try {
            var d=Json.Deserialize<Dictionary<string,object>>(ReadBody(ctx.Request));
            string op=Str(d,"op"),key=Str(d,"key"),chat=Str(d,"c");
            if(op=="plan") {SendJson(ctx,Plan(d));return;}
            if(op=="status" || op=="refresh") {
                CheckEngines(op=="refresh");
                SendJson(ctx,Overview());return;
            }
            if(op=="preferences") {
                var priority=Str(d,"priority");
                if(!new[]{"equilibrado","ahorro","calidad"}.Contains(priority)) throw new ArgumentException("Prioridad desconocida.");
                lock(SettingsLock) {
                    var p=Settings();p.priority=priority;
                    p.codex=d.ContainsKey("codex") && true.Equals(d["codex"]);
                    p.local=d.ContainsKey("local") && true.Equals(d["local"]);
                    SaveOptions(p);
                }
                SendJson(ctx,Overview());return;
            }
            if(!new[]{"github","web","drive"}.Contains(key)) throw new ArgumentException("Conexión desconocida.");
            if(op=="remove") {
                lock(SettingsLock) {
                    var p=Settings();p.links.Remove(key);
                    if(key=="drive") {p.client=p.secret=p.refresh=null;Pending=null;}
                    SaveOptions(p);Forget(key);
                }
                SendJson(ctx,Overview());return;
            }
            if(op=="connect" || op=="grant") {
                if(!Regex.IsMatch(chat,@"^[a-zA-Z0-9_-]{1,80}$")) throw new ArgumentException("Elige una conversación.");
                if(op=="connect" && key=="drive") {
                    BeginDrive(Str(d,"client"),Str(d,"secret"),chat);
                    SendJson(ctx,Overview());return;
                }
                var cfg=Settings();
                Link link;
                if(op=="grant") {
                    if(!cfg.links.TryGetValue(key,out link))throw new ArgumentException("Conecta el servicio primero.");
                    link.chat=chat;
                } else {
                    link=new Link{target=Normalize(key,Str(d,"target").Trim()),chat=chat};
                    ReadLink(key,link,cfg); // no guardar una dirección que no se ha podido consultar
                }
                lock(SettingsLock) {
                    var p=Settings();
                    if(op=="grant" && (!p.links.ContainsKey(key) || p.links[key].target!=link.target || p.refresh!=cfg.refresh))throw new ArgumentException("Vuelve a conectar.");
                    p.links[key]=link; SaveOptions(p);Forget(key);
                }
                SendJson(ctx,Overview());return;
            }
            if(op!="read") throw new ArgumentException("Acción desconocida.");
            var prefs=Settings();
            Link l;
            if(!prefs.links.TryGetValue(key,out l))throw new ArgumentException("Primero conecta el servicio.");
            if(chat!="" && l.chat!=chat) {TryError(ctx,403,"Este chat no tiene acceso.");return;}
            var content=ReadLink(key,l,prefs);
            string ticket="";
            if(chat!="") lock(SettingsLock) {
                Link now;
                var current=Settings();
                if(!current.links.TryGetValue(key,out now) || now.chat!=chat || now.target!=l.target || current.refresh!=prefs.refresh)
                    throw new ArgumentException("Los permisos cambiaron. Repite la consulta.");
                Forget("");
                if(Previews.Count>=50) throw new ArgumentException("Hay demasiadas consultas pendientes. Espera unos minutos.");
                ticket=Guid.NewGuid().ToString("N");
                Previews[ticket]=new Snapshot{chat=chat,key=key,content=content,until=DateTime.UtcNow.AddMinutes(5)};
            }
            SendJson(ctx,new{content,ticket});
        } catch(ArgumentException e){TryError(ctx,400,e.Message);}
        catch(WebException){TryError(ctx,502,"No se pudo consultar el servicio. Revisa la dirección, los permisos y la conexión.");}
        catch(Exception){TryError(ctx,500,"No se pudo completar la operación. Revisa la conexión y los ajustes de esta oficina.");}
    }

    static string Normalize(string key,string target)
    {
        if(key=="github") {
            string repo=Regex.Replace(target.TrimEnd('/'),@"^https://github\.com/","",RegexOptions.IgnoreCase);
            repo=Regex.Replace(repo,@"\.git$","",RegexOptions.IgnoreCase);
            if(!Regex.IsMatch(repo,@"\A[a-zA-Z0-9-]{1,39}/[a-zA-Z0-9_.-]{1,100}\z") || repo.EndsWith("/.") || repo.EndsWith("/.."))
                throw new ArgumentException("Escribe usuario/repositorio o su enlace de GitHub.");
            return repo;
        }
        Uri url;
        if(target.Length>550 || !Uri.TryCreate(target,UriKind.Absolute,out url) || url.Scheme!="https" ||
            url.HostNameType!=UriHostNameType.Dns || !url.Host.Contains(".") || url.Port!=443 || url.UserInfo!="" ||
            url.Query!="" || url.Fragment!="" || url.IsLoopback || url.Host.EndsWith(".local"))
            throw new ArgumentException("Usa una URL pública HTTPS sin usuario, parámetros ni fragmento.");
        return url.AbsoluteUri;
    }

    static bool PublicIP(IPAddress a)
    {
        if(a.IsIPv4MappedToIPv6) a=a.MapToIPv4();
        var b=a.GetAddressBytes();
        if(b.Length==16) return (b[0]&224)==32 && !(b[0]==32 && (b[1]==2 || b[1]==1 && b[2]<32));
        return !(b[0]==0 || b[0]==10 || b[0]==127 || b[0]>=224 || b[0]==169 && b[1]==254 ||
            b[0]==172 && b[1]>=16 && b[1]<=31 || b[0]==192 && (b[1]==168 || b[1]==0) ||
            b[0]==100 && b[1]>=64 && b[1]<=127 || b[0]==198 && (b[1]==18 || b[1]==19));
    }
    static string RequestText(string url,string post=null,string bearer=null,int timeout=12000,string localChat=null,bool publicWeb=false)
    {
        var r=(HttpWebRequest)WebRequest.Create(url);
        r.Timeout=timeout;r.ReadWriteTimeout=timeout;r.AllowAutoRedirect=false;r.Proxy=null;
        r.KeepAlive=false;r.UserAgent="Socios-IA/1.0";r.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
        if(publicWeb) {
            if(Dns.GetHostAddresses(r.RequestUri.Host).Any(ip=>!PublicIP(ip)))
                throw new ArgumentException("La web debe ser pública.");
            r.ServicePoint.BindIPEndPointDelegate=(sp,remote,n)=>{
                if(!PublicIP(remote.Address)) throw new InvalidOperationException();
                return null;
            };
        }
        if(bearer!=null) r.Headers[HttpRequestHeader.Authorization]="Bearer "+bearer;
        if(localChat!=null)lock(Running)Requests[localChat]=r;
        try {
            if(post!=null) {
                r.Method="POST";
                r.ContentType=localChat!=null?"application/json":"application/x-www-form-urlencoded";
                byte[] blob=Encoding.UTF8.GetBytes(post);
                r.ContentLength=blob.Length;
                using(var output=r.GetRequestStream()) output.Write(blob,0,blob.Length);
            }
            using(var res=(HttpWebResponse)r.GetResponse()) {
                if(res.StatusCode!=HttpStatusCode.OK)throw new ArgumentException("Usa la dirección final de la página, sin redirecciones.");
                if(publicWeb && !Regex.IsMatch(res.ContentType,@"^(text/(plain|html)|application/json)\b",RegexOptions.IgnoreCase))
                    throw new ArgumentException("Solo se puede consultar HTML, texto o JSON.");
                using(var stream=new StreamReader(res.GetResponseStream(),Encoding.UTF8)) {
                    var buffer=new char[256*1024];int length=stream.ReadBlock(buffer,0,buffer.Length);
                    return new string(buffer,0,length);
                }
            }
        } finally { if(localChat!=null) lock(Running)Requests.Remove(localChat); }
    }

    static string ReadLink(string key,Link l,Options o)
    {
        if(key=="github") {
            var info=Json.Deserialize<Dictionary<string,object>>(RequestText("https://api.github.com/repos/"+l.target));
            return "GitHub · "+Str(info,"full_name")+"\n"+Str(info,"description")+"\nRama principal · "+Str(info,"default_branch")+
                "\nLenguaje · "+Str(info,"language")+"\nÚltimo envío · "+Str(info,"pushed_at")+"\nIncidencias y PR abiertos · "+Str(info,"open_issues_count");
        }
        if(key=="drive") return ReadDrive(o);
        var page=RequestText(l.target,publicWeb:true);
        var max=TimeSpan.FromSeconds(1);
        page=Regex.Replace(page,@"<(script|style|svg|noscript)\b[^>]*>.*?</\1\s*>"," ",RegexOptions.Singleline|RegexOptions.IgnoreCase,max);
        page=Regex.Replace(page,@"<[^>]+>"," ",RegexOptions.None,max);
        string plain=Regex.Replace(WebUtility.HtmlDecode(page),@"\s+"," ").Trim();
        if(plain.Length==0) throw new ArgumentException("No se encontró texto. Prueba otra página pública.");
        return l.target+"\n"+plain.Substring(0,Math.Min(3500,plain.Length));
    }

    // OAuth de escritorio. Recibimos el código solo en el puerto local de esta oficina.
    class GoogleLogin {public string state, verifier, client, secret, chat;public DateTime until;}
    static volatile GoogleLogin Pending;
    static string Redirect {get{return "http://127.0.0.1:"+PORT+"/";}}
    static string B64(byte[] bytes){return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+','-').Replace('/','_');}
    static string Esc(string s){return Uri.EscapeDataString(s);}
    static void BeginDrive(string client,string secret,string chat)
    {
        if(!Regex.IsMatch(client,@"\A[a-zA-Z0-9_-]+\.apps\.googleusercontent\.com\z") || secret.Length<1 || secret.Length>300)
            throw new ArgumentException("Selecciona el JSON de un cliente OAuth de escritorio de Google.");
        byte[] random=new byte[48];using(var gen=RandomNumberGenerator.Create()) gen.GetBytes(random);
        var flow=new GoogleLogin {client=client,secret=secret,chat=chat,state=Guid.NewGuid().ToString("N"),
            verifier=B64(random),until=DateTime.UtcNow.AddMinutes(5)};
        string challenge;
        using(var sha=SHA256.Create())challenge=B64(sha.ComputeHash(Encoding.ASCII.GetBytes(flow.verifier)));
        lock(SettingsLock)Pending=flow;
        string url="https://accounts.google.com/o/oauth2/v2/auth?response_type=code&access_type=offline&prompt=consent"+
            "&scope="+Esc("https://www.googleapis.com/auth/drive.metadata.readonly")+"&client_id="+Esc(client)+
            "&redirect_uri="+Esc(Redirect)+"&state="+flow.state+"&code_challenge_method=S256&code_challenge="+challenge;
        Process.Start(new ProcessStartInfo(url){UseShellExecute=true});
    }
    static string GoogleToken(Options o,string args,string field)
    {
        var response=RequestText("https://oauth2.googleapis.com/token",args+"&client_id="+Esc(o.client)+"&client_secret="+Esc(o.secret));
        string result=Str(Json.Deserialize<Dictionary<string,object>>(response),field);
        if(string.IsNullOrEmpty(result))throw new InvalidOperationException();
        return result;
    }
    static void GoogleReturn(HttpListenerContext ctx)
    {
        var flow=Pending;
        ctx.Response.Headers["Cache-Control"]="no-store";
        if(flow==null || flow.until<DateTime.UtcNow || ctx.Request.QueryString["state"]!=flow.state) {
            TryError(ctx,403,"Solicitud caducada.");return;
        }
        try {
            string code=ctx.Request.QueryString["code"];
            if(string.IsNullOrEmpty(code))throw new InvalidOperationException();
            var o=new Options{client=flow.client,secret=flow.secret};
            o.refresh=GoogleToken(o,"grant_type=authorization_code&code="+Esc(code)+"&redirect_uri="+Esc(Redirect)+
                "&code_verifier="+Esc(flow.verifier),"refresh_token");
            ReadDrive(o);
            lock(SettingsLock) {
                if(Pending!=flow)throw new InvalidOperationException();
                var p=Settings();p.client=o.client;p.secret=o.secret;p.refresh=o.refresh;
                p.links["drive"]=new Link{target="Google Drive",chat=flow.chat};
                SaveOptions(p);Forget("drive");Pending=null;
            }
            SendText(ctx,"Google Drive conectado. Cierra esta pestaña y vuelve a Socios.","text/plain; charset=utf-8");
        } catch {
            lock(SettingsLock)if(Pending==flow)Pending=null;
            SendText(ctx,"Google Drive no se ha conectado. Revisa los permisos y que Drive API esté activa.","text/plain; charset=utf-8");
        }
    }
    static string ReadDrive(Options o)
    {
        var token=GoogleToken(o,"grant_type=refresh_token&refresh_token="+Esc(o.refresh),"access_token");
        var result=Json.DeserializeObject(RequestText("https://www.googleapis.com/drive/v3/files?pageSize=10&q=trashed%3Dfalse&orderBy=modifiedTime%20desc&fields=files(name,modifiedTime)",null,token)) as Dictionary<string,object>;
        var summary=new StringBuilder("Google Drive · Últimos archivos modificados");
        foreach(Dictionary<string,object> f in (object[])result["files"])summary.Append("\n"+Str(f,"modifiedTime")+" · "+Str(f,"name"));
        return summary.ToString();
    }
}

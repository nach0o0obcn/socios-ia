// Pruebas sin cuentas, tráfico de red ni consumo de IA.
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Linq;
using System.Collections.Generic;

static class ControlTests
{
    static int Main(string[] args)
    {
        // El proceso de prueba actúa como un proveedor local ficticio.
        if(args.Length>0) {
            if(args[0]=="auth") { Console.WriteLine("{\"loggedIn\":true}");return 0; }
            var text=Console.In.ReadToEnd();
            if(text.IndexOf("prueba",StringComparison.Ordinal)<0)return 5;
            if(args[0]=="exec") {
                if(!args.Contains("read-only")||!args.Contains("--ignore-user-config"))return 6;
                Console.WriteLine("{\"type\":\"item.completed\",\"item\":{\"type\":\"agent_message\",\"text\":\"OK\"}}");
            } else {
                if(!args.Contains("--strict-mcp-config")||!args.Contains("sonnet"))return 7;
                if(text.Contains("aislada") && (!args.Contains("--no-session-persistence")||!args.Contains("")))return 8;
                Console.WriteLine("{\"type\":\"result\",\"result\":\"OK\"}");
            }
            return 0;
        }
        Socios.Pruebas();
        Console.WriteLine("OK. Motores, credenciales, permisos y consultas aisladas.");
        return 0;
    }
}

static partial class Socios
{
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);}
    public static void Pruebas()
    {
        var p=new Options();
        Check(Choose("Hola","ana",false,false,p,true,true,"").model=="haiku","tarea sencilla");
        Check(Choose("/junta tema","junta",false,false,p,true,true,"").model=="sonnet","junta");
        Check(Choose("Revisa el código","ana",false,false,p,true,true,"").engine=="claude","Codex requiere activación");
        p.priority="calidad";p.codex=true;
        Check(Choose("/junta ventas","junta",false,false,p,true,true,"").model=="opus","análisis");
        Check(Choose("Explica SQL","ana",false,false,p,true,true,"").engine=="codex","técnica");
        Check(Choose("Explica SQL","ana",true,false,p,true,true,"").engine=="claude","adjuntos");
        Check(Choose("Explica SQL","ana",false,true,p,true,true,"").engine=="claude","fuente");
        Check(Choose("Explica SQL","ag_tecnico",false,false,p,false,true,"").engine=="none","agente");
        p.priority="ahorro";p.local=true;
        Check(Choose("Traduce hola","ana",false,false,p,true,false,"modelo").engine=="local","local");
        Check(Choose("Hola","ana",false,false,p,false,false,"").engine=="none","sin cuenta");
        Check(Normalize("github","https://github.com/usuario/demo.git")=="usuario/demo","repo");
        foreach(var url in new[]{"http://example.com","https://localhost","https://127.0.0.1/","https://a.com/?key=abc","https://u@a.com/"}){
            bool rejected=false;try {Normalize("web",url);}catch(ArgumentException){rejected=true;}
            Check(rejected,url);
        }
        foreach(var ip in new[]{"127.0.0.1","169.254.169.254","10.3.2.1","::1","fc00::1","::ffff:192.168.1.1"})
            Check(!PublicIP(IPAddress.Parse(ip)),ip);
        Previews["a"]=new Snapshot{chat="ana",key="github",until=DateTime.UtcNow.AddMinutes(1),content="test"};
        Check(TakeSnapshot("a","klaus")==null,"permiso");
        Check(TakeSnapshot("a","ana")=="test" && TakeSnapshot("a","ana")==null,"uso único");
        Previews["b"]=new Snapshot{chat="ana",key="drive",until=DateTime.UtcNow.AddMinutes(-1),content="old"};
        Check(TakeSnapshot("b","ana")==null,"caducidad");

        AppDir=Oficina=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(AppDir);
        try {
            p.refresh="valor-de-prueba-sin-credenciales";SaveOptions(p);SaveOptions(p);
            Check(Settings().refresh==p.refresh && !Encoding.UTF8.GetString(File.ReadAllBytes(SettingsFile)).Contains(p.refresh),"configuración protegida");
            ClaudeExe=CodexExe=typeof(ControlTests).Assembly.Location;
            foreach(bool isolated in new[]{true,false}){
                var output=new List<string>();
                RunClaude("ana",isolated?"prueba aislada":"prueba","",null,"sonnet",isolated,output.Add);
                Check(output.Count==1 && output[0].Contains("OK"),"argumentos de Claude");
            }
            Check(TextOnly(new Route{engine="codex"},"ana","prueba")=="OK","salida de Codex");
        } finally {File.Delete(SettingsFile);Directory.Delete(AppDir,false);}
    }
}

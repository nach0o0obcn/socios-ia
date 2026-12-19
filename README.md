# Socios · tu oficina virtual con una junta de socios IA

Una sala de consejo en 3D con **6 socios IA** (cada uno con su personalidad, su voz y su robot) y **15 agentes** a su cargo. Les hablas desde un móvil en pantalla: te responden, debaten entre ellos, encargan trabajo a sus agentes y guardan todo en carpetas ordenadas. Funciona en tu PC con **Claude Code**.

Se instala **vacía**: sin datos de ninguna empresa. La primera vez te pide el nombre de la tuya y los socios empiezan a trabajar con eso.

![La sala de consejo con el móvil de chat a la izquierda](docs/sala.jpg)

## Descargar (Windows 10/11)

| | |
|---|---|
| **[⬇️ Instalador (recomendado)](https://github.com/nach0o0obcn/socios-ia/releases/latest/download/Socios-IA.zip)** | Eliges la carpeta de tu oficina y crea el icono **Socios** en el escritorio. |
| [⬇️ Socios-IA.exe (un solo archivo)](https://github.com/nach0o0obcn/socios-ia/releases/latest/download/Socios-IA.exe) | Sin instalar: doble clic y la oficina se crea en `Documentos\Oficina Socios`. |

### Instalar en 4 pasos
1. **Descarga** el instalador con el enlace de arriba.
2. **Descomprímelo**: clic derecho en el ZIP → *Extraer todo…* (no lo abras sin extraer).
3. Abre la carpeta extraída y haz **doble clic en `INSTALAR.cmd`**. Pulsa Enter para instalar en `Escritorio\Mi Oficina` o escribe otra carpeta.
4. Al terminar, contesta **S** para abrir la oficina (o abre luego el icono **Socios** del escritorio).

> Si Windows muestra *"Windows protegió tu PC"*, pulsa **Más información → Ejecutar de todas formas**. Sale porque el archivo viene de internet y no está firmado. El instalador no descarga nada: copia la oficina y compila la app en tu PC con el .NET que trae Windows. Puedes leerlo entero en `instalar.ps1`.

### Antes de empezar necesitas
- **Windows 10 u 11.** Usa .NET Framework 4.5 o superior y Microsoft Edge con WebGL 2, que ya vienen con Windows.
- **Claude Code** con tu cuenta de Claude (es lo que hace pensar a los socios). Instala la [app de Claude](https://claude.ai/download), o Claude Code abriendo PowerShell y escribiendo `irm https://claude.ai/install.ps1 | iex`. La primera vez, Socios te ofrece un botón para iniciar sesión.
- **Internet** para conversar con Claude. La sala 3D funciona sin conexión (Three.js r170 va incluido, licencia MIT en `plantilla/SOCIOS IA/Sala/three/LICENSE`).

## La primera vez
![Bienvenida en el móvil](docs/bienvenida.jpg)

Escribe el nombre de tu empresa (es lo único obligatorio) y, si quieres, tu nombre, a qué os dedicáis y, en **Más datos de la empresa**, qué vendes, dónde, tu mercado y tu objetivo. Al pulsar **Abrir la oficina**:
- se crea `CLAUDE.md` con esos datos: es lo que los socios leen siempre;
- la sala, la TV y los socios pasan a usar el nombre de tu empresa;
- se abre el chat de la junta para que les escribas lo primero.

Puedes completar o cambiar los datos cuando quieras con el botón **⚙** del móvil.

## Qué puedes hacer
- **Hablar con la junta** (chat de grupo): intervienen los socios a los que afecta el tema, cada uno con su estilo, y a veces discrepan.
- **Hablar con cada socio o agente** por separado. Los socios encargan trabajo a sus agentes, y en la sala ves cómo se ponen a escribir o a leer.
- **Enviar archivos** con el botón **+**: fotos, documentos o cualquier archivo.
- **Escuchar** cada mensaje con el altavoz 🔊: cada socio tiene su voz y su robot gesticula mientras habla.
- **Juntas formales**: escribe `/junta` y el tema en el chat de la junta. Hay debate, votación, decides tú y queda un acta que se ve en la TV de la sala (botón **Actas**).
- **Abrir los documentos** que crean los socios con un clic en el chat, o con el botón **Resultados**.
- **Mover la cámara**: arrastra para girar, rueda para acercar. **Sala** vuelve a la vista inicial, **Mesa** acerca la cámara a los socios y **Nombres** muestra u oculta las etiquetas. Selecciona un robot para ver su ficha (Esc la cierra).

| Socio | Área | Agentes |
|---|---|---|
| Klaus Brenner (COO) | Operaciones y cumplimiento | Archivista, Inventario, Cumplimiento |
| Elena Vidal (CFO) | Finanzas | Contable, Impuestos, Márgenes |
| Lena Hoffmann (CMO) | Marketing, SEO y conversión | Keywords, Traductor, Voz del Cliente |
| Sofía Marín (CCO) | Marca y creatividad | Brief de Diseño, Identidad de Marca |
| Marco Rossi (CGO) | Crecimiento y ventas | Publicidad, Competencia |
| Ana Chen (CPO) | Producto y proveedores | Investigación, Proveedores |

## Conexiones desde el móvil

Abre **Conexiones e IA** en la lista de chats o **Configurar conexiones e IA** durante la bienvenida. La oficina se entrega sin cuentas de terceros vinculadas. Elige un servicio y una conversación autorizada. En el chat, pulsa **Fuente**, luego **Consultar ahora** y revisa la vista previa. **Añadir al mensaje** deja los datos preparados hasta que pulses Enviar. Para quitarlos, pulsa la × junto al nombre de la fuente.

| Fuente | Datos disponibles | Configuración |
|---|---|---|
| GitHub | Descripción, rama, lenguaje, último envío y cantidad de incidencias y PR abiertos | Escribe `usuario/repositorio` o su URL pública. La API puede limitar las consultas anónimas. |
| Web o API | Extracto de hasta 3500 caracteres de una página, texto o JSON | Usa la URL HTTPS pública final. Se excluyen parámetros, claves, redirecciones y páginas que requieren iniciar sesión. No se ejecuta JavaScript de la web. |
| Google Drive | Nombres y fechas de los diez últimos archivos modificados | Activa Drive API en tu proyecto de Google Cloud, configura el consentimiento y crea un [cliente OAuth de escritorio](https://developers.google.com/identity/protocols/oauth2/native-app). Elige el JSON de ese cliente desde el móvil y completa la autorización en el navegador. |

El permiso de Google es [drive.metadata.readonly](https://developers.google.com/workspace/drive/api/guides/api-specific-auth). Permite leer metadatos de Drive. Socios solicita nombres y fechas, sin descargar el contenido de los archivos. Guarda el JSON original en una ubicación privada, fuera de la oficina y del repositorio. Al desconectar Drive se elimina la autorización guardada en esta oficina. Para revocar el permiso en Google, visita [Conexiones de la cuenta](https://myaccount.google.com/connections).

Cada fuente admite un destino activo por oficina. Cambiarlo invalida las vistas previas anteriores. Las menciones a GitHub, Drive o «mi web» en el mensaje pueden mostrar una sugerencia de conexión antes de enviarlo. Las lecturas son independientes del historial de Claude, caducan en cinco minutos y se usan una sola vez. La respuesta se conserva en el historial local del chat. No combines una fuente con un adjunto o con `/junta` en el mismo envío.

## IA automática

El selector usa reglas locales según el tipo de consulta, el chat, las fuentes y los adjuntos. Mientras escribes puedes ver qué modelo propone y pulsar su nombre para abrir los ajustes. El modo inicial es **Equilibrado**. Una sesión disponible indica que la herramienta reconoce la cuenta. El acceso a cada modelo y su cuota dependen del proveedor.

- **Equilibrado** utiliza Claude Haiku para consultas sencillas y Sonnet para el resto del trabajo de oficina.
- **Calidad** permite Claude Opus para juntas formales y análisis complejos. Puede consumir más cuota.
- **Ahorro** prioriza modelos ligeros en consultas breves.
- **Codex** es opcional. Si lo activas y el programa detecta una sesión de ChatGPT en Codex CLI, puede enviar automáticamente consultas técnicas individuales a Codex en modo de solo lectura.
- **Ollama** es opcional. Con un modelo local en `127.0.0.1:11434`, puede resolver consultas de texto simples en Ahorro o atenderlas cuando Claude no está disponible.

Las consultas a Codex y Ollama reciben solo el mensaje actual. Para juntas, agentes, adjuntos y lecturas de conexiones se usa Claude. El selector no reenvía un mensaje a otro proveedor tras un error. Los ajustes se guardan por oficina en `%LOCALAPPDATA%\SociosApp`, protegidos por Windows para el usuario actual. Los permisos de las conexiones regulan el uso de estas fuentes desde el móvil. Los socios siguen compartiendo la carpeta de la oficina y las funciones de búsqueda de Claude.

## Tu carpeta de oficina
```
Mi Oficina/
  CLAUDE.md                 lo que los socios saben de tu empresa
  Documentos/00_Entrada/    deja aquí tus documentos; el Agente Archivista los ordena
  Resultado de Reuniones/   lo que hacen los socios y agentes (una carpeta por cada uno)
  Decisiones.md             acciones que salen de las juntas
  SOCIOS IA/                la sala, las actas, los chats y la app
```
Los archivos de tu empresa se quedan en esta carpeta, en tu PC; nunca se suben a este repositorio. Al enviar mensajes, Claude Code procesa la conversación y los documentos que consulte.

## Actualizar a una versión nueva
- **Con el instalador**: descarga el ZIP nuevo y ejecuta `INSTALAR.cmd` eligiendo **la misma carpeta**. Solo cambia el código (la app y la sala). Tus socios, actas, chats y documentos se quedan como estaban, y el código anterior se guarda en `Documentos/99_Archivo_Historico/`. Si la app está abierta, el instalador la cierra para actualizarla.
- **Con Socios-IA.exe**: sustituye el archivo por el nuevo. Tu oficina de `Documentos\Oficina Socios` se conserva.

## Problemas frecuentes
| Lo que ves | Qué hacer |
|---|---|
| Un aviso dice que **falta Claude Code** | Instala la app de Claude o Claude Code (ver *Antes de empezar*) y vuelve a abrir Socios. |
| Un aviso pide **iniciar sesión** | Pulsa el botón: se abre una ventana para entrar con tu cuenta de Claude. Al terminar, el aviso desaparece solo. |
| *"Parece que lo abriste sin descomprimir el ZIP"* | Clic derecho en el ZIP → *Extraer todo…* y ejecuta `INSTALAR.cmd` desde la carpeta extraída. |
| La sala se ve negra o sin 3D | Actualiza Microsoft Edge y los controladores de la tarjeta gráfica (hace falta WebGL 2). |
| Los socios no se oyen o suenan en inglés | Instala las voces en español en *Configuración → Hora e idioma → Voz*. |
| El antivirus avisa de `Socios.exe` | La app se compila en tu PC durante la instalación a partir de `SOCIOS IA/App/*.cs`, que puedes leer. Puedes permitirla. |
| *"No encuentro un puerto libre"* | Cierra las ventanas de Socios abiertas y vuelve a abrirlo. Socios usa un puerto entre 47800 y 47940 y, si uno está ocupado, prueba el siguiente. |
| Otra cosa | Abre un [Issue](https://github.com/nach0o0obcn/socios-ia/issues) con lo que pone el mensaje. |

## Desinstalar
Borra la carpeta de tu oficina (guarda antes tus documentos si los quieres), el icono **Socios** del escritorio y la carpeta `%LOCALAPPDATA%\SociosApp`. Con la edición de un solo archivo, la oficina está en `Documentos\Oficina Socios`.

## Seguridad
- La app solo escucha en tu propio PC (`127.0.0.1`), con una clave nueva en cada arranque.
- Los socios trabajan con las herramientas de Claude Code (leer, escribir, buscar en la web) dentro de la carpeta de la oficina. No borran archivos ni envían correos, mensajes o pagos: preparan borradores y decides tú.
- Las contraseñas y claves nunca se guardan en la oficina.

## Personalizar
- **Socios**: edita `SOCIOS IA/junta.js` en tu oficina (nombre, cargo, personalidad, color, agentes). La sala y el chat se adaptan solos.
- **Agentes**: edita o añade archivos en `.claude/agents/`, o pide a la junta que contrate uno nuevo.
- **Datos de la empresa**: botón ⚙ del móvil.

## Para desarrolladores
```
INSTALAR.cmd / instalar.ps1   instalador (copia plantilla/, compila y crea el icono)
CREAR_EXE.cmd                 compila la edición de un solo archivo (Socios.exe con la plantilla dentro)
plantilla/                    la oficina vacía que se copia al instalar
  SOCIOS IA/App/              Socios.cs, Motores.cs, Conexiones.cs y build.ps1 (C#, .NET Framework 4)
  SOCIOS IA/Sala/             socios.html (móvil), sala3d.html (Three.js), plano.html, avatares, three/
  SOCIOS IA/junta.js          socios y agentes
  .claude/agents/             los 15 agentes;  .claude/skills/junta/  las juntas formales
  Documentos/, Resultado de Reuniones/, Decisiones.md
pruebas/                      pruebas automáticas
docs/                         capturas del README
```
- **Probar una instalación sin icono**: `powershell -ExecutionPolicy Bypass -File instalar.ps1 -Destino "C:\ruta\Prueba" -SinAcceso`.
- **Pruebas**: `powershell -NoProfile -ExecutionPolicy Bypass -File .\pruebas\control.ps1`. Usan procesos locales simulados para comprobar la selección de modelos, los permisos, la caducidad de vistas previas, la protección de los ajustes y el tratamiento de las respuestas. No requieren cuentas de IA ni conexión a internet.
- **Edición de un solo archivo**: `CREAR_EXE.cmd` en una copia limpia del repositorio (o `build.ps1 -Escritorio`). El paquete incluye los archivos de `plantilla/`: no añadas datos privados a la plantilla. La variable `SOCIOS_OFICINA` cambia la carpeta de datos para pruebas, y `SOCIOS_PUERTO` fija el puerto.
- **Publicar una versión**: sube el ZIP del repositorio como `Socios-IA.zip` y el ejecutable como `Socios-IA.exe` en una *Release*; los enlaces de descarga apuntan siempre a la última.

## Licencia
[MIT](LICENSE): puedes usarlo, copiarlo, modificarlo y compartirlo libremente, también con fines comerciales, manteniendo el aviso de copyright. Se ofrece tal cual, sin garantías. Three.js, incluido en la sala, tiene su propia licencia MIT (`plantilla/SOCIOS IA/Sala/three/LICENSE`).

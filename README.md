# Socios · oficina virtual con junta de socios IA

Una sala de consejo en 3D con **6 socios IA** (robots con su propia personalidad y voz) y **15 agentes** a su cargo, para dirigir tu empresa hablando con ellos desde un móvil en pantalla. Funciona con **Claude Code** en tu PC: los socios leen y escriben en la carpeta de tu oficina.

La instalación es una **oficina vacía**: sin datos de ninguna empresa. La primera vez que la abres te pide los datos de la tuya y los socios empiezan a trabajar con eso.

## Qué incluye
- **Sala 3D** con la mesa de consejo: los socios se mueven, gesticulan y hablan cuando responden; la TV muestra la última junta.
- **Móvil a la izquierda**: chat con la junta (grupo), con cada socio y con cada agente. Botón **+** para enviar fotos, documentos o archivos, y altavoz 🔊 en cada mensaje para escucharlo con la voz de cada socio.
- **Juntas formales** con `/junta tema`: debate, votación, decisión del Presidente (tú) y acta.
- **Resultado de Reuniones/**: cada agente guarda su trabajo en su carpeta y se pasan documentos por `Compartido/`.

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

## Ejecutable de escritorio

En Windows, abre **Socios IA.exe** con doble clic. Esta edición incluye los gráficos 3D, los avatares y la plantilla inicial. Crea la oficina en `Documentos\Oficina Socios` y conserva los datos en los siguientes arranques. Solo el nombre de la empresa es obligatorio. Configura la cuenta de Claude para recibir respuestas.

- **Sala** recupera la cámara inicial. **Mesa** acerca la cámara a los socios. Usa la rueda o los botones − y + para ajustar el zoom.
- **Nombres** muestra u oculta las etiquetas. Puedes seleccionar un robot directamente y cerrar su ficha con Esc.
- Para compilar esta edición con doble clic, usa **CREAR_EXE.cmd** en una copia limpia del repositorio. También puedes ejecutar `powershell -ExecutionPolicy Bypass -File ".\plantilla\SOCIOS IA\App\build.ps1" -Escritorio` y copia el `Socios.exe` resultante al escritorio con el nombre `Socios IA.exe`. El paquete incluye los archivos de la plantilla. No añadas datos privados a la plantilla.
- Para pruebas, la variable de entorno `SOCIOS_OFICINA` permite cambiar el directorio de datos del ejecutable de escritorio.
- La instalación clásica con `INSTALAR.cmd` sigue disponible para elegir otra carpeta y crear un acceso directo.

## Requisitos
- Windows 10 u 11 (usa .NET Framework 4.5 o superior y Microsoft Edge con WebGL 2, que ya vienen con Windows).
- **Claude Code** con tu cuenta de Claude: instala la [app de Claude](https://claude.ai/download) o Claude Code (`irm https://claude.ai/install.ps1 | iex`). La primera vez, la app Socios te ayuda a iniciar sesión.
- Internet para conversar con Claude. La sala se carga localmente con Three.js r170 (licencia MIT en `plantilla/SOCIOS IA/Sala/three/LICENSE`).

## Instalar
1. Descarga el repositorio: botón verde **Code → Download ZIP** y descomprímelo (o `git clone`).
2. Doble clic en **`INSTALAR.cmd`**.
3. Elige la carpeta de tu oficina (por defecto `Escritorio\Mi Oficina`).
4. Abre el icono **Socios** del escritorio y rellena los datos de tu empresa.

Con PowerShell: `powershell -ExecutionPolicy Bypass -File instalar.ps1 -Destino "D:\Mi Oficina"`

## Actualizar
Descarga la versión nueva y vuelve a ejecutar `INSTALAR.cmd` con la **misma carpeta**: solo se actualiza el código (la app, la sala y los avatares). Tus socios, actas, chats y documentos no se tocan; la versión anterior del código se guarda en `Documentos/99_Archivo_Historico/`.

## Tus datos
- Los archivos de la oficina se guardan fuera del repositorio. Al enviar mensajes, Claude Code puede procesar el contenido de la conversación y los documentos que consulte.
- La app solo escucha en `127.0.0.1` (tu propio PC), con una clave distinta en cada arranque.
- Los socios trabajan con las herramientas de Claude Code (leer, escribir, buscar en la web) dentro de la carpeta de la oficina. No borran archivos, no envían correos ni pagan nada: preparan borradores y decides tú.

## Pruebas

Ejecuta `powershell -NoProfile -ExecutionPolicy Bypass -File .\pruebas\control.ps1` desde la raíz del proyecto. Las pruebas usan procesos locales simulados para comprobar la selección de modelos, los permisos, la caducidad de vistas previas, la protección de los ajustes y el tratamiento de las respuestas. No requieren cuentas de IA ni conexión a internet.

## Estructura del repositorio
```
CREAR_EXE.cmd                   compilar la edición de escritorio
INSTALAR.cmd / instalar.ps1     instalador
plantilla/                      la oficina vacía que se copia al instalar
  SOCIOS IA/App/                Socios.cs, Conexiones.cs, Motores.cs y build.ps1
  SOCIOS IA/Sala/               socios.html (móvil + sala), sala3d.html (Three.js), plano.html, avatares
  SOCIOS IA/junta.js            socios y agentes (puedes cambiarlos)
  .claude/agents/               los 15 agentes
  .claude/skills/junta/         cómo se celebra una junta
  Documentos/, Resultado de Reuniones/, Decisiones.md
```

## Personalizar
- **Socios**: edita `SOCIOS IA/junta.js` en tu oficina (nombre, cargo, personalidad, color, agentes).
- **Agentes**: edita o añade archivos en `.claude/agents/`, o pide a la junta que contrate uno nuevo.
- **Datos de la empresa**: botón ⚙ junto a "Socios" en el móvil.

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

## Requisitos
- Windows 10 u 11 (usa .NET Framework 4 y Microsoft Edge, que ya vienen con Windows).
- **Claude Code** con tu cuenta de Claude: instala la [app de Claude](https://claude.ai/download) o Claude Code (`irm https://claude.ai/install.ps1 | iex`). La primera vez, la app Socios te ayuda a iniciar sesión.
- Conexión a internet (la sala 3D carga su motor y los socios usan Claude).

## Instalar
1. Descarga el repositorio: botón verde **Code → Download ZIP** y descomprímelo (o `git clone`).
2. Doble clic en **`INSTALAR.cmd`**.
3. Elige la carpeta de tu oficina (por defecto `Escritorio\Mi Oficina`).
4. Abre el icono **Socios** del escritorio y rellena los datos de tu empresa.

Con PowerShell: `powershell -ExecutionPolicy Bypass -File instalar.ps1 -Destino "D:\Mi Oficina"`

## Actualizar
Descarga la versión nueva y vuelve a ejecutar `INSTALAR.cmd` con la **misma carpeta**: solo se actualiza el código (la app, la sala y los avatares). Tus socios, actas, chats y documentos no se tocan; la versión anterior del código se guarda en `Documentos/99_Archivo_Historico/`.

## Tus datos
- Todo lo de tu empresa se queda en **la carpeta de tu oficina**, fuera de este repositorio: nunca se sube a GitHub.
- La app solo escucha en `127.0.0.1` (tu propio PC), con una clave distinta en cada arranque.
- Los socios trabajan con las herramientas de Claude Code (leer, escribir, buscar en la web) dentro de la carpeta de la oficina. No borran archivos, no envían correos ni pagan nada: preparan borradores y decides tú.

## Estructura del repositorio
```
INSTALAR.cmd / instalar.ps1     instalador
plantilla/                      la oficina vacía que se copia al instalar
  SOCIOS IA/App/                Socios.cs (servidor local + puente con Claude Code) y build.ps1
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

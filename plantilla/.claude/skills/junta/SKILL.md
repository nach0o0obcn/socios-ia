---
name: junta
description: Celebra una junta de socios en la sala de consejo (SOCIOS IA). Úsalo cuando el usuario escriba /junta, "convoca junta", "reunión de socios", o pida que la junta decida algo sobre la empresa. Los 6 socios debaten, votan, el presidente decide, y se guarda el acta y se actualiza la sala 3D.
---

# Junta de socios

El usuario es el **Presidente**, con voto decisivo. La empresa está descrita en `CLAUDE.md` y en `SOCIOS IA/empresa.js`. Los socios y sus agentes están en `SOCIOS IA/junta.js`: léelos siempre antes de empezar, porque pueden haber cambiado.

## 0. Antes de empezar
- **Tema**: lo que el usuario escribió después de `/junta`. Si no hay tema, pregunta cuál es y no sigas.
- Lee `SOCIOS IA/actas.js` (juntas anteriores y acciones abiertas) y `Decisiones.md`.
- **Recopila datos reales** en la carpeta de la oficina. Si un socio necesita trabajo de un agente **contratado** (`estado: "contratado"` en junta.js), delega en ese agente (herramienta Agent) y usa su informe. Ningún socio inventa cifras: lo que falte, se pide al Presidente.

## 1. Desarrollo (en español)
1. **Datos sobre la mesa**: qué se sabe, con su fuente (archivo), y qué falta.
2. **Ronda de apertura**: cada socio afectado habla desde su área en 2 a 4 frases, con su personalidad.
3. **Debate**: al menos 2 choques reales entre socios, con sus réplicas. Quien no tenga razón, cede.
4. **Propuestas y votación**: cada propuesta se vota (`si` / `no` / `abs`) con una línea de motivo.
5. **Decisión**: termina con una pregunta al Presidente. **No la des por aprobada** hasta que conteste.
6. **Contratar agentes**: si la junta aprueba un agente nuevo, crea `.claude/agents/<nombre>.md` con el formato de los existentes, su carpeta en `Resultado de Reuniones/<Socio>/<Agente>/`, y añádelo a junta.js con `"estado": "contratado"` y `"archivo"`.

Reglas de siempre: los textos para clientes van en el idioma de los clientes (ver CLAUDE.md) y los revisa Lena. Las normas de plataformas o leyes que no estén verificadas se marcan "verificar". Las promesas de seguridad, salud o legales pasan por Klaus.

## 2. Al cerrar la junta
1. **Acta** en `SOCIOS IA/Actas/AAAA-MM-DD_junta-N_<tema-corto>.md`: Datos · Apertura · Debate · Votación (tabla) · Decisión · Acciones (qué, responsable, plazo).
2. **Índice de la sala**: añade la junta **al principio** de `window.ACTAS` en `SOCIOS IA/actas.js`:
```json
{ "id": "junta-1", "fecha": "2026-01-15", "titulo": "Tema corto", "tipo": "junta",
  "archivo": "Actas/2026-01-15_junta-1_tema.md", "resumen": "Lo decidido en una o dos frases.",
  "propuestas": [ { "texto": "Propuesta", "votos": { "klaus": "si", "elena": "no", "lena": "abs", "sofia": "si", "marco": "si", "ana": "si" }, "resultado": "aprobada" } ],
  "acciones": [ { "que": "Acción", "quien": "klaus", "plazo": "2026-01-31", "estado": "abierta" } ] }
```
   `resultado`: aprobada, rechazada o aplazada. `estado`: abierta o hecha. `quien`: id de socio, `presidente` o id de agente.
3. Marca como `"hecha"` las acciones anteriores ya cumplidas. Añade las nuevas a `Decisiones.md`.
4. Documentos de trabajo de la junta: `Resultado de Reuniones/Juntas/`, y una fila en `Resultado de Reuniones/00_Indice.md`.
5. Comprueba que actas.js sigue siendo JSON válido.

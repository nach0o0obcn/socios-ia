# Oficina de {{EMPRESA}}

Oficina virtual con una junta de 6 socios IA y 15 agentes. Se abre con el icono **Socios** del escritorio.

<!-- empresa:inicio -->
<!-- empresa:fin -->

## Cómo está organizada
- `Documentos/`: los documentos de la empresa (ver `Documentos/00_LEEME.md`). Lo nuevo se deja en `Documentos/00_Entrada/` y el Agente Archivista lo ordena.
- `Resultado de Reuniones/`: lo que producen los socios y sus agentes, una carpeta por socio y agente, `Compartido/` para pasarse documentos y `00_Indice.md` con todo.
- `Decisiones.md`: acciones abiertas y hechas de las juntas.
- `SOCIOS IA/`: la sala (junta.js, actas.js, empresa.js, Actas/, la app).
- `.claude/agents/`: los agentes; `.claude/skills/junta/`: cómo se celebra una junta (`/junta tema`).

## La junta
| Socio | Área | Agentes |
|---|---|---|
| Klaus Brenner (COO) | Operaciones y cumplimiento | Archivista, Inventario, Cumplimiento |
| Elena Vidal (CFO) | Finanzas | Contable, Impuestos, Márgenes |
| Lena Hoffmann (CMO) | Marketing, SEO y conversión | Keywords, Traductor, Voz del Cliente |
| Sofía Marín (CCO) | Marca y creatividad | Brief de Diseño, Identidad de Marca |
| Marco Rossi (CGO) | Crecimiento y ventas | Publicidad, Competencia |
| Ana Chen (CPO) | Producto y proveedores | Investigación, Proveedores |

## Reglas
1. Nadie inventa cifras: si falta un dato, se pide al Presidente.
2. Nunca se borra nada: lo antiguo va a `Documentos/99_Archivo_Historico/`.
3. Lo que no esté verificado (leyes, normas de plataformas, tarifas) se marca "verificar".
4. Promesas de seguridad, salud o legales: pasan por Klaus antes de publicarse.
5. Nada de correos, pagos ni publicaciones en nombre del Presidente: se preparan borradores y él los envía.
6. Contraseñas y claves nunca se guardan en esta carpeta.

# Resultado de Reuniones

Lo que producen las juntas y los agentes: informes, borradores, tablas y encargos.
Cada agente tiene **su carpeta** dentro de la de su socio, y hay una carpeta **Compartido** para pasarse documentos.

| Socio | Carpeta | Agentes |
|---|---|---|
| Klaus Brenner (COO) | `Klaus_Operaciones/` | Archivista, Inventario, Cumplimiento |
| Elena Vidal (CFO) | `Elena_Finanzas/` | Contable, Impuestos, Margenes |
| Lena Hoffmann (CMO) | `Lena_Marketing/` | Keywords, Traductor, Voz_del_Cliente |
| Sofía Marín (CCO) | `Sofia_Marca/` | Brief_Diseno, Identidad_de_Marca |
| Marco Rossi (CGO) | `Marco_Crecimiento/` | Publicidad, Competencia |
| Ana Chen (CPO) | `Ana_Producto/` | Proveedores, Investigacion |
| Todos | `Compartido/` | Documentos de un agente para otro agente, un socio o el Presidente |
| La junta | `Juntas/` | Documentos de trabajo de cada junta (las actas están en `SOCIOS IA/Actas/`) |

## Reglas
1. **Nombre**: `AAAA-MM-DD_<tipo>_<tema>.ext`. En Compartido: `AAAA-MM-DD_de-<quién>_para-<quién>_<tema>.ext`.
2. **Nunca se borra ni se sobrescribe**: si el nombre existe, `_v2`.
3. **Todo documento nuevo se apunta en `00_Indice.md`**.
4. Los documentos oficiales (facturas, certificados, contratos) van a `Documentos/`, no aquí.
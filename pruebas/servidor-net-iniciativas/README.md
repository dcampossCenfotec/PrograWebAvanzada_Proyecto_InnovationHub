# Verificador de consultas y escrituras de iniciativas

Ejecutable HTTP/SQL real de consultas EF07 y escrituras EF08. [Guía, comandos, resultados esperados y guardas](../../docs/iniciativas-consultas-net.md). [Resultados ejecutados y capturas](../../docs/evidencias/entrega-final/ef07-verificacion.md).

Ejecutar desde servidor-net para respetar global.json. Requiere SQL Server y secretos locales; el modo normal solo acepta `--confirm=InnovationHub_Final_Test`, seed limpio y migraciones completas. Prepara sesiones/relaciones sintéticas, verifica 111 respuestas, cuenta comandos SQL y limpia solo sus filas. `--export=<ruta-temporal>` permite comparar las mismas respuestas con Express/Mongo sin exportar tokens ni credenciales.

`--verify-migration` vuelve de la segunda a la migración vigente (quinta en EF08) exclusivamente en Test y prueba backfill/idempotencia. `--verify-upgrade=baseline|demo` con confirmación exacta compara campos originales de las 14 tablas al actualizar sin reconstruir. `--normalize-lines` no conecta a SQL; lo usa el comparador de normalización. `--ui-audit=prepare|cleanup` tiene guardas específicas para el recorrido de dos cuentas demo; no ejecutar cleanup fuera de una preparación propia.

Exigir build correcto antes de --no-build. La paridad de lecturas no implica CRUD, solicitudes, equipo ni equivalencia de todo Unicode.

EF08: `--verify-writes --confirm=InnovationHub_Final_Test` ejecuta creación/edición con límites, permisos, estados, rollback SQL y dos PUT concurrentes. `--write-export=<archivo>` y `--write-sql=<archivo>` guardan datos sintéticos de paridad y comandos sin parámetros secretos. El script `verify-initiative-writes.mjs` compara 94 casos secuenciales en Mongo replica set efímero; no presenta rollback/carreras SQL como paridad de concurrencia Mongo. [Guía](../../docs/iniciativas-escrituras-net.md).

`--write-ui=prepare|verify|cleanup --confirm=InnovationHub_Final_Dev` audita exclusivamente una iniciativa sintética creada/editada desde React y su sesión Ana. Su estado privado está en el directorio temporal del sistema; no usar cleanup para cuentas o iniciativas propias.


EF09: --verify-removal --confirm=InnovationHub_Final_Test ejecuta 79 respuestas y SQL con archivo/DELETE independientes, historia, rollback y carreras forzadas. --removal-export=<ruta> genera los fixtures/casos sintéticos para scripts/verify-initiative-removal.mjs: 73 comparaciones secuenciales exactas. [Guía y límites](../../docs/iniciativas-archivo-net.md).

--removal-ui=prepare|verify|cleanup --confirm=InnovationHub_Final_Dev prepara/audita dos fixtures propios para el recorrido React. --removal-ui=cancel solo retira una preparación nunca utilizada, con cero sesiones y estado inicial exacto. Prepare/cancel fueron ejecutados tras fallar el host del navegador; verify/cleanup están compilados y siguen pendientes del recorrido auténtico. No usar estos modos como limpiadores generales.

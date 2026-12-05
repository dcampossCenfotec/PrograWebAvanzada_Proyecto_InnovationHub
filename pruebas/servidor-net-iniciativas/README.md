# Verificador de consultas de iniciativas

Ejecutable HTTP/SQL real de EF07. [Guía, comandos, resultados esperados y guardas](../../docs/iniciativas-consultas-net.md). [Resultados ejecutados y capturas](../../docs/evidencias/entrega-final/ef07-verificacion.md).

Ejecutar desde servidor-net para respetar global.json. Requiere SQL Server y secretos locales; el modo normal solo acepta `--confirm=InnovationHub_Final_Test`, seed limpio y migraciones completas. Prepara sesiones/relaciones sintéticas, verifica 111 respuestas, cuenta comandos SQL y limpia solo sus filas. `--export=<ruta-temporal>` permite comparar las mismas respuestas con Express/Mongo sin exportar tokens ni credenciales.

`--verify-migration` vuelve de la segunda a la cuarta migración exclusivamente en Test y prueba backfill/idempotencia. `--verify-upgrade=baseline|demo` con confirmación exacta compara campos originales de las 14 tablas al actualizar sin reconstruir. `--normalize-lines` no conecta a SQL; lo usa el comparador de normalización. `--ui-audit=prepare|cleanup` tiene guardas específicas para el recorrido de dos cuentas demo; no ejecutar cleanup fuera de una preparación propia.

Exigir build correcto antes de --no-build. La paridad de lecturas no implica CRUD, solicitudes, equipo ni equivalencia de todo Unicode.

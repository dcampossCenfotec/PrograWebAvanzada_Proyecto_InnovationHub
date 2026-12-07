# EF11 — recepción técnica y handoff externo

Fecha: 6 de diciembre de 2026, Costa Rica. Referencia de código comprobada: 0d27968, EF10 publicada después de EF09 7d846d6. EF11 cambia documentación/evidencia, no la implementación funcional.

## Qué se ejecutó

Se hizo git clone --no-hardlinks --local a un directorio nuevo de /private/tmp; git status estaba limpio y el handoff final no existía en la copia. Es una copia nueva del commit, sin bin/obj/node_modules/.env locales del original. Se usó el mismo equipo, SQL Server y almacén User Secrets privados ya configurados; no demuestra que Francisco haya configurado o probado su equipo.

| Comprobación | Resultado observado | Evidencia |
| --- | --- | --- |
| Clone y referencia | Copia limpia de 0d27968; handoff no incluido | [Clone](ef11-clone.log) |
| SDK/EF | SDK 10.0.404, herramienta 10.0.15 | [SDK](ef11-sdk.log), [EF](ef11-ef-version.log) |
| Herramienta/restore bloqueado/build | API restaurada y compilada sin advertencias/errores | [Tool](ef11-tool-restore.log), [restore](ef11-restore.log), [build](ef11-build.log) |
| Verificadores | Datos e iniciativas restaurados/compilados en la copia limpia | [Datos restore](ef11-servidor-net-datos-restore.log), [datos build](ef11-servidor-net-datos-build.log), [iniciativas restore](ef11-servidor-net-iniciativas-restore.log), [iniciativas build](ef11-servidor-net-iniciativas-build.log) |
| SQL y datos | Reconstrucción doble de Test, cinco migraciones, guardas, restricciones e idempotencia; Dev preservada | [Datos](ef11-datos.log) |
| Archivo/borrado | 79 respuestas HTTP/SQL y carreras/rollback aprobados desde la copia; limpieza de 14 tablas exacta | [Archivo](ef11-archivo.log) |
| HTTP del host | 18 comprobaciones de infraestructura/paridad aprobadas | [Host](ef11-host.log) |
| HTTP demo real | Siete lecturas .NET/SQL: health/catálogos/listado/detalle 200, me 401 y desconocida 404; sin escribir sesiones | [Demo HTTP](ef11-demo-http.log) |
| npm ci | Instalación desde lock con caché corregida en ambos proyectos | [Cliente](ef11-npm-ci-cliente.log), [Express](ef11-npm-ci-servidor-js.log) |
| Pruebas cliente | 211 aprobadas, 23 omitidas por configuración; npm test termina fallido en lint | [npm test completo](ef11-cliente-test.log) |
| Build cliente separado | Build Vite aprobado después del fallo de lint; no se presentó como npm test aprobado | [Build](ef11-cliente-build.log) |

Cada restore/build se comprobó con exit 0 antes de --no-build. Las 23 pruebas omitidas pertenecen a tres suites optativas de integración, habilitadas por VITE_RUN_API_INTEGRATION=true; no se presentan como casos ejecutados. El recorrido real del navegador de EF09 sigue pendiente por host indisponible. Tampoco se declara completo el CRUD B.

## Fallo reproducido del cliente congelado

npm test ejecutó unitarias y falló después en ESLint: preserve-caught-error en src/api/external/github.js, líneas 158 y 164. Ambos catch reemplazan el error original por new Error sin adjuntar cause.

Se comparó el árbol cliente completo con 49eadaf y no hay diferencias, incluyendo fuente/configuración/lock. Por tanto, el defecto ya pertenece al cliente conservado; no fue introducido por la migración .NET. No se modificó React ni se desactivó una regla para ocultar el fallo. Build fue ejecutado por separado y sí aprobó. El estado actual es “unitarias aprobadas con suites omitidas + lint fallido + build aprobado”, no “npm test aprobado”.

La consigna y el plan conservan el cliente. Corregir esas líneas o sus dependencias requeriría declarar un cambio del cliente y valorar el requisito correspondiente; no se ejecuta una modificación ajena al alcance para cambiar este resultado.

## Dependencias auditadas

npm audit se ejecutó sobre los locks instalados; devolvió exit 1 por hallazgos. Son alertas del inventario, no una prueba de explotación de la aplicación:

- [Cliente](ef11-audit-cliente.json): cuatro hallazgos, tres moderados y uno crítico; cross-spawn es transitiva.
- [Express de referencia](ef11-audit-servidor-js.json): cinco hallazgos, tres moderados, uno alto y uno crítico; Mongoose figura como directa alta.

No se ejecutó npm audit fix/--force ni se cambiaron locks/versiones del cliente o Express congelados. Los informes incluyen los paquetes, avisos y opciones propuestas por npm para revisión; no se afirma que toda la entrega esté libre de vulnerabilidades. El handoff los incluye como limitación abierta y no los omite al preparar EF17.

## Handoff y autorización vigente

Daniel indicó ahora que sus tareas deben llevar commit/push autónomos y que el handoff se entrega personalmente, fuera de GitHub. Esto sustituye la decisión anterior de versionarlo. Se retiró del árbol actual en EF09, se agregó la regla exacta /docs/handoff-francisco-entrega-final.md y se preparó una copia externa portable. No se reescribió el historial ya publicado.

La guía externa contiene el hash técnico final, estado y límites reales, arranque/configuración privada, mapa documental, interfaces efectivas, reglas de revisión/transacción y las tareas EF12–EF17 con cambios, checklist, esperado y prompt por commit. No incluye contraseñas/conexiones/tokens ni depende de la conversación.

La recepción por Francisco sigue pendiente. Sus seis tareas conservan autoría y responsabilidad propias; no se implementaron en nombre suyo. El pendiente visual EF09 está señalado para completarse cuando el host esté disponible, antes de la aceptación EF16. No crear entrega-3 en este bloque parcial.

## Huellas finales y alcance del cierre

[Dev](ef11-huella-demo.log), [Baseline](ef11-huella-baseline.log) y [Test](ef11-huella-test.log) se comparan con el final de EF08/EF09. No queda actividad sintética ni sesión de la recepción; el host efímero se detuvo. Cliente/contrato/Express/migraciones permanecen intactos. La [auditoría documental final](ef11-auditoria-final.log) aprobó extractos, enlaces, valores privados configurados, archivos ignorados y ausencia del handoff en Git; mantiene declarados los resultados fallidos/pendientes.

EF11 cierra la preparación técnica y documentación del bloque de Daniel, con el pendiente visual y el lint/dependencias existentes declarados. No equivale a aceptación completa de la entrega académica.

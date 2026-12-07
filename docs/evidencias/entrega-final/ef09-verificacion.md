# EF09 — backend verificado; recorrido React pendiente

Fecha: 6 de diciembre de 2026, Costa Rica. Base publicada de EF08: 6372c03. Este incremento aún no declara cierre completo.

## Alcance y ambiente

SDK .NET 10.0.404 / EF Core 10.0.15, SQL Server local en sqlserver, Node 24.21.0 y Mongo replica set efímero mongo:8.0.34-noble sin volúmenes para comparación. Secretos privados; cero credenciales/tokens en exportaciones.

Implementados POST /api/initiatives/{id}/archive y DELETE /api/initiatives/{id} mediante controlador → servicio DI → EF/SQL. [Guía con comandos reproducibles](../../iniciativas-archivo-net.md). Modelo conserva cinco migraciones; React, Express y contrato congelados no se modifican. Solicitudes/aceptación/cancelación/retiro HTTP permanecen en EF12–14.

## Casos realmente ejecutados

| Casos | Esperado y observado | Evidencia |
| --- | --- | --- |
| IN05 parcial | Archivo desde published/forming_team/converted/draft/archived → 200 DTO exacto; repetición sin cambiar fecha/revisión; relaciones intactas | [79 HTTP/SQL](ef09-http-sql.log) |
| IN05/CT03 | Archivada no aparece en catálogo, detalle dueño sigue disponible, ajeno/anónimo 404, PUT 409 y access coherente | [HTTP/SQL](ef09-http-sql.log) |
| IN06 | Pública/privada/borrador/archivada elegibles → 204 vacío; agregado inicial/listas ausentes y posterior 404 | [HTTP/SQL](ef09-http-sql.log) |
| IN07 | Cualquier solicitud pending/accepted/rejected/cancelled, miembro retirado, eventos extra/incoherentes/faltantes, periodo faltante, proyecto o converted sin proyecto → 409 INITIATIVE_HAS_HISTORY | [HTTP/SQL](ef09-http-sql.log) |
| IN07/DB05 | Rechazo de DELETE deja huella idéntica: no archiva ni cambia fechas/revisión | [HTTP/SQL](ef09-http-sql.log) |
| CT02/03/04, DT01 | UUID/query/body/sintaxis, sesión/actor, 200 record de archivo y 204 sin envoltorio; fields contractual | [HTTP/SQL](ef09-http-sql.log) |
| DB03/DB05 | Trigger AFTER DELETE falla después de retirar evento/periodo; rollback de todo. CHECK induce fallo de archivo; rollback de estado/fecha/revisión. Trigger/CHECK retirados | [HTTP/SQL](ef09-http-sql.log) |
| IN08 parcial | Relación confirma primero: DELETE revalida y da 409 con historia intacta. DELETE confirma primero: escritor de revisión anterior pierde sin relación huérfana | [HTTP/SQL](ef09-http-sql.log) |
| Concurrencia compartida | Archive/PUT leyeron misma revisión: un 200 y un 409 CONCURRENT_MODIFICATION | [HTTP/SQL](ef09-http-sql.log) |
| CT06 de estas acciones | 73 respuestas status/JSON/Location exactamente iguales a Express; incluye 204 sin cuerpo | [Paridad](ef09-paridad.log) |
| Regresiones | Escrituras 100, lecturas 111, auth 51, perfiles 87, HTTP 39 y host 18 aprobados | [Escrituras](ef09-escrituras-regresion.log), [lecturas](ef09-lecturas-regresion.log), [auth](ef09-auth-regresion.log), [perfiles](ef09-perfiles-regresion.log), [HTTP](ef09-http-regresion.log), [host](ef09-host-regresion.log) |
| Compilación/modelo | API y verificador compilados con --warnaserror, cero advertencias/errores; sin cambios pendientes del modelo | [Build](ef09-compilacion.log), [modelo](ef09-modelo.log) |

La suite usa solo Final_Test, valida seed limpia y crea sus propios IDs. Su finally retira exactamente sus filas y compara las 14 tablas originales. No se borran datos ajenos. Las 79 respuestas incluyen dos 500 intencionales por fallo SQL inducido y cuatro respuestas de carreras; esos seis casos no se presentan como paridad secuencial Mongo/SQL. Las carreras de futuras rutas HTTP de solicitudes no se han probado todavía.

Las barreras están solo en el proyecto de verificación: una pausa antes del primer SaveChanges fuerza que la relación confirme primero; otra antes del DELETE final deja a un escritor con revisión anterior competir con la eliminación; barrera doble fuerza archive/PUT. No se añadió un endpoint de prueba ni un mock de persistencia.

## Diferencia detectada y corregida

El [primer comparador](ef09-paridad-inicial.log) detectó fields.force con «Este parámetro no está permitido.» en .NET y «Este campo no está permitido.» en Express. Se corrigió únicamente la validación de query vacía del servicio nuevo, conservando INVALID_QUERY/status y sin cambiar el contrato o el validador compartido. Se recompiló y repitieron las 79 respuestas, las 73 comparaciones y regresiones; aprobaron.

## Bloqueo visual real

Se prepararon dos iniciativas sintéticas en Final_Dev, pero CUA no logró obtener Google Chrome. Dos intentos devolvieron «Sky Computer Use native pipe startup failed» y el inventario devolvió apps/browsers vacíos y «The browser access host is unavailable». [Registro del bloqueo](ef09-navegador-bloqueado.log).

No se interactuó con React, no se ingresó ninguna cuenta ni se obtuvieron screenshots de EF09. No se reutilizaron las capturas de EF08 para afirmar esta verificación.

La [preparación](ef09-ui-preparacion.log) se [canceló de forma protegida](ef09-ui-cancelacion.log): cero sesiones, dos fixtures publicados/revisión cero con IDs/relaciones iniciales exactos; se retiraron solo esos datos. Las 14 tablas originales quedaron idénticas. Los servidores de demostración y Vite se detuvieron.

Pendiente: diálogos separados, cancelar sin mutar, archivar y recargar, borrar elegible archivada con 204/aviso/404, DELETE con historia y posterior archivo explícito, capturas auténticas y auditoría SQL del recorrido. El helper --removal-ui está compilado; prepare/cancel ejecutados, verify/cleanup pendientes. Los pasos y resultados esperados están en la guía. No marcar UI02/EF09 completos hasta ejecutarlos.

## Huellas y auditoría final

Después de pruebas y cancelación de la preparación, comparar con las huellas finales de EF08:

- [Dev](ef09-huella-demo.log): 0514427CBED1E7EBF0A2C689A764A05A994EF184FE9017AC1B478957BD5D73DF.
- [Baseline](ef09-huella-baseline.log): C76FD72AAB02331D70FE3E5109CFCBD133061A09D2A2EE172768BEDFB59B3627.
- [Test](ef09-huella-test.log): C76FD72AAB02331D70FE3E5109CFCBD133061A09D2A2EE172768BEDFB59B3627.

No queda actividad sintética de EF09. La [auditoría final](ef09-auditoria-final.log) aprobó enlaces, formato, ausencia de valores privados configurados, huellas y diff del cliente/Express/contrato y migraciones; conserva explícitamente el pendiente visual.

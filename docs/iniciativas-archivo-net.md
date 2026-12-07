# Archivo y eliminación .NET — EF09

Estado: implementación y comprobaciones HTTP/SQL/paridad aprobadas. El recorrido React y las capturas siguen pendientes porque el host de acceso al navegador no está disponible. No marcar EF09 completa ni atribuirle screenshots de EF08. [Evidencia](evidencias/entrega-final/ef09-verificacion.md), [plan](plan-entrega-final.md), [contrato congelado](api-contract.md).

## Acciones independientes

| Ruta | Resultado esperado |
| --- | --- |
| POST /api/initiatives/{id}/archive | 200, data con únicamente id/state:archived/operation:archived. Conserva iniciativa e historia. Repetir ya archivada no cambia fecha ni revisión. |
| DELETE /api/initiatives/{id} | 204 sin cuerpo si solo hay propietario activo y evento joined inicial. Retira evento, periodo, iniciativa y listas. Archivada elegible también puede borrarse. |
| DELETE con historia | 409 INITIATIVE_HAS_HISTORY. No borra, no archiva y no cambia fechas ni revisión. Elegir archivo requiere otra acción explícita. |

Ambas requieren sesión/propietario: 401 ausente, 403 ajeno, 400 UUID inválido, 404 desconocido/borrado. Sin body ni query. Una query desconocida produce INVALID_QUERY con fields y texto igual a Express; cualquier cuerpo válido JSON o texto produce VALIDATION_ERROR de body. JSON mal formado sigue la política global INVALID_JSON.

Access.canDelete representa permiso de propietario, no elegibilidad definitiva. Una archivada conserva canDelete, pero pierde canEdit/canArchive. Desaparece del catálogo y sigue disponible para su propietario en detalle/mine. PUT responde 409 STATE_CONFLICT.

## Arquitectura y protección del historial

InitiativesController recibe IInitiativeRemovalService por constructor y traduce HTTP: UUID, query y presencia de body hacia el servicio; 200 con InitiativeArchiveDto record o 204 sin serializar un body. El controlador no consulta DbContext. El servicio usa EF async y transacción.

Después de autorización, archivo idempotente retorna sin escribir si ya está archivada. Las otras operaciones incrementan Revision y guardan primero la fila de iniciativa mediante tracking: EF incluye la revisión original en WHERE. La escritura coordina edición y los futuros escritores de relaciones durante la transacción.

DELETE inspecciona después de adquirir esa escritura común. Cualquier solicitud, sin filtrar estado, cualquier proyecto, estado converted, más/menos de un periodo, otro miembro/periodo retirado, evento extra/faltante/actor incorrecto o fecha incoherente impide borrar. Solo admite un periodo activo del propietario sin SourceRequestId y su único joined, mismo actor y fecha, sin RequestId.

Si falla la elegibilidad se dispone la transacción y se revierten incluso fecha/revisión provisionales. Si es elegible: ExecuteDeleteAsync del evento → periodo → Remove de la iniciativa por tracking/SaveChangesAsync; competencias/tags se eliminan por FK cascade. Cualquier fallo posterior revierte todo. No se editan migraciones ni se agrega una sexta.

DbUpdateConcurrencyException o deadlock SQL 1205 producen conflicto. Si DELETE pierde la revisión, tras rollback se limpia tracking y se relee la iniciativa/historia: una relación que confirmó primero produce INITIATIVE_HAS_HISTORY. No se reintenta un DELETE ni se convierte en archivo. Una carrera de archivo/PUT conserva un ganador y un 409 CONCURRENT_MODIFICATION.

Francisco debe incrementar/guardar esta misma Revision antes de insertar, decidir o retirar relaciones; una lectura previa sin esa escritura no coordina con DELETE. Las carreras SQL se prueban con un escritor relacional de prueba que sigue ese patrón. Las rutas HTTP de solicitudes/aceptación/cancelación todavía no están implementadas: sus carreras y bloqueos específicos se completan en EF12–15. La comprobación de archivo de EF09 no demuestra por sí sola el flujo B.

## Pruebas ejecutadas y cómo repetirlas

Desde servidor-net, con SQL local disponible y configuración privada existente:

```sh
dotnet build ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --verify-removal --confirm=InnovationHub_Final_Test --removal-export=/private/tmp/ef09-parity.json
node scripts/verify-initiative-removal.mjs --confirm=temporary-mongo --input=/private/tmp/ef09-parity.json
```

Exigir exit 0 antes del siguiente comando; no ejecutar --no-build tras un fallo de compilación. Restore inicial bloqueado si falta obj; SDK/EF fijados. Test debe estar limpia, cinco migraciones, cinco usuarios, ocho iniciativas, cero sesiones/hashes. La suite no borra actividad ajena: crea y retira exclusivamente sus IDs sintéticos y comprueba la huella original.

Esperado y observado: 79 respuestas HTTP/SQL, 73 comparaciones secuenciales exactas de status/JSON/Location, incluyendo 204 vacío. Archivo desde cinco estados, idempotencia, permisos/entradas, eliminación pública/privada/borrador/archivada, solicitudes de todos los estados, miembros retirados, eventos incoherentes/faltantes, proyecto y converted sin proyecto. Un trigger de prueba provoca fallo tardío del DELETE y un CHECK fuerza fallo de archivo; se retiran en finally y ambas operaciones revierten todo.

Carreras forzadas sin pausas arbitrarias: relación confirma antes → DELETE 409 con historia intacta; DELETE confirma antes → escritor de revisión anterior pierde, sin huérfanos; archive/PUT misma revisión → 200/409. Barreras/interceptores pertenecen solo al proyecto de verificación. No son endpoints o hooks de producción.

El comparador arranca Mongo replica set efímero sin volúmenes y carga los mismos fixtures sintéticos. Usa los servicios reales de Express y reloj inyectado solo en el host de prueba; no normaliza diferencias. Excluye los dos fallos SQL y cuatro respuestas de carreras de la comparación secuencial. EF15 sigue pendiente.

Regresiones ejecutadas después del cambio: escrituras 100, lecturas 111, auth 51, perfiles 87, infraestructura 39 y host 18. Modelo sin cambios pendientes. React, Express y contrato sin modificaciones.

## Recorrido React pendiente de ejecutar

El 6 de diciembre falló el acceso nativo dos veces; el inventario reportó apps/browsers vacíos y host de navegador no disponible. No se inició sesión ni se obtuvieron capturas. La preparación de dos fixtures se canceló de forma protegida; no reutilizar sus IDs eliminados.

Cuando la herramienta esté disponible, levantar .NET con --final-database=demo y React real apuntando a http://127.0.0.1:5080/api, abierto en http://localhost:5173. Ejecutar:

```sh
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --removal-ui=prepare --confirm=InnovationHub_Final_Dev
```

1. Ingresar Ana con la clave demo privada. Abrir el ID ELIGIBLE recién impreso: deben existir botones separados Archivar iniciativa y Eliminar iniciativa. Abrir cada diálogo y cancelar; comprobar que no cambia el detalle.
2. Archivar ELIGIBLE confirmando su diálogo: esperado Archivada, sin Editar/Archivar, con Eliminar y datos conservados tras recargar. Guardar captura auténtica.
3. Abrir Eliminar: comprobar texto y título específicos. La confirmación final es un borrado permanente; cumplir la política de confirmación del navegador antes de ejecutarla. Esperado 204, aviso de eliminación, regreso al catálogo y detalle posterior no disponible. Guardar capturas.
4. Abrir el ID HISTORY. Confirmar intento DELETE solo con autorización de la política del navegador: esperado «No se puede eliminar esta iniciativa» por historial, no un aviso de archivo. Consultar estado actual: sigue Publicada. Capturar resultado.
5. Elegir Archivar de forma independiente: esperado Archivada y relación preservada. Recargar y comprobar en Mis iniciativas; guardar captura.
6. Ejecutar --removal-ui=verify --confirm=InnovationHub_Final_Dev: debe comprobar ELIGIBLE ausente y HISTORY archivada con Revision 1 y solicitud/periodo/evento originales.
7. Cerrar Ana y ejecutar --removal-ui=cleanup con la misma confirmación: retirar solo HISTORY y sesión propias; 14 tablas deben volver a la huella anterior. No es un limpiador general.
8. Si no se inició ninguna sesión ni acción y hay que cancelar la preparación, usar --removal-ui=cancel. Solo acepta ambos fixtures publicados/revisión cero y relaciones iniciales conocidas. Este modo se ejecutó con éxito ante el bloqueo del navegador.

Los modos verify/cleanup del recorrido están preparados y compilan, pero aún no se ejecutaron porque falta el recorrido real. No utilizar HTTP directo como sustituto y luego afirmar que hubo interacción React.

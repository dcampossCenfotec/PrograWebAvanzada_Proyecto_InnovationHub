# Crear y editar iniciativas .NET — EF08

Estado: EF08 implementada y verificada con SQL real, paridad secuencial, regresiones y seis capturas React. [Evidencia completa](evidencias/entrega-final/ef08-verificacion.md). [Consultas EF07](iniciativas-consultas-net.md), [contrato congelado](api-contract.md) y [plan](plan-entrega-final.md).

## Contrato y resultados esperados

| Operación | Resultado |
| --- | --- |
| POST /api/initiatives | Sesión obligatoria; body completo válido → 201, Location relativa /api/initiatives/{id} y data de detalle. Publicación inmediata, propietario desde sesión, revisión inicial cero. |
| PUT /api/initiatives/{id} | Propietario y body completo válido → 200 con detalle. Conserva id, propietario, createdAt, estado y relaciones históricas; actualiza updatedAt, revisión, competencias, etiquetas y búsqueda. |

Sin sesión 401; UUID inválido 400; inexistente 404; ajeno 403; archivada 409 STATE_CONFLICT. Crear nunca acepta borrador ni estado enviado por el cliente; editar un borrador/convertida ya existente conserva ese estado. Una convertida mantiene su proyecto y equipo.

El body usa los once campos de §5 del contrato: title, type, summary, description, problem, beneficiaries, categoryId, skillIds, estimatedMembers, visibility y tags. Todos son obligatorios; PUT reemplaza todos los editables. No admite id/ownerId/state/fechas/revision/conteos/access ni derivados internos. Categoría y competencias deben existir y estar activas. El formato UUID admite mayúsculas, pero persiste y responde con UUID normalizados.

| Campo | Validación |
| --- | --- |
| title / summary | Texto recortado; 5..100 / 15..240 unidades UTF-16 |
| description / problem / beneficiaries | 20..2000 / 10..500 / 3..150 |
| type | idea / need / challenge |
| categoryId | Slug contractual; referencia activa |
| skillIds | Array de 1..10 UUID distintos; referencias activas, conservando orden |
| estimatedMembers | Número entero 1..100; 4.0 también es entero, como en JavaScript |
| visibility | public / institutional / restricted / private |
| tags | Array de 0..10 textos recortados, 1..40 cada uno; sin duplicados tras normalizar |

Errores 400 VALIDATION_ERROR con fields. Campos desconocidos/tipos incorrectos no se convierten silenciosamente. El recorte reproduce ECMAScript trim, incluida la eliminación de BOM y conservación de NEXT LINE, que difieren de string.Trim de .NET.

La reducción se rechaza únicamente si nueva estimación < anterior y nueva estimación < miembros activos. Tres miembros con estimación dos permiten mantener dos o aumentar; reducir a uno falla. No se añade un cupo duro y los espacios siguen siendo max0.

## Ejemplo seguro de body

POST y PUT reciben el mismo conjunto editable; reemplazar categoryId/skillIds por referencias activas del catálogo. No agregar ownerId/state/revision.

```json
{
  "title": "Huerto colaborativo",
  "type": "idea",
  "summary": "Crear un huerto para aprender y colaborar.",
  "description": "Organizar talleres y actividades para cultivar en comunidad.",
  "problem": "Faltan espacios para aprender sobre cultivo.",
  "beneficiaries": "Comunidad universitaria",
  "categoryId": "sostenibilidad",
  "skillIds": ["aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa"],
  "estimatedMembers": 4,
  "visibility": "public",
  "tags": ["huerto", "colaboración"]
}
```

El UUID del ejemplo solo ilustra formato; consultar /api/skills antes de enviar. Referencia inexistente produce 400 con fields.skillIds.

## Capas y transacciones

InitiativesController recibe CreateInitiativeDto/UpdateInitiativeDto por HTTP y llama IInitiativeWritesService mediante constructor DI; no accede a DbContext ni aplica reglas. Los dos records de entrada conservan presencia/tipo de cada campo JSON con JsonElement y un conversor local; el servicio valida y obtiene un record interno InitiativeWriteValues con tipos normalizados. Esto permite acumular los mismos errores de Express para campos ausentes/null/tipos incorrectos, sin cambiar la política JSON de otras rutas. Los DTO de entrada no se serializan como salida. La respuesta reutiliza InitiativeDto y la proyección segura de consultas.

Creación: validar estructura → transacción → resolver catálogos → Add iniciativa, competencias/tags y periodo/evento joined del propietario → SaveChangesAsync → consultar representación → commit. Un fallo del evento revierte el agregado entero.

Edición: validar UUID/body → transacción → entidad con tracking y listas → propiedad/estado/catálogos/estimación → cambiar campos y cuatro derivados → incrementar Revision → SaveChangesAsync con Revision original en WHERE → retirar listas anteriores y guardar → insertar listas ordenadas y guardar → consultar representación → commit. Separar retiro/inserción evita colisiones de posiciones e IDs al reordenar; todas las fases son atómicas.

DbUpdateConcurrencyException y deadlock SQL 1205 producen 409 CONCURRENT_MODIFICATION. No se reintenta una edición automáticamente ni se sobrescribe una revisión ganadora. Archivo, eliminación y decisiones de solicitudes deben escribir la misma fila/revisión antes de cambiar relaciones. La barrera del verificador fuerza dos lecturas de la misma revisión; solo existe en el proyecto de pruebas.

Un fallo SQL al reinsertar tags demuestra rollback de campos, Revision y ambas listas. No se omite el fallo ni se confirma una actualización parcial. Las respuestas 500 permanecen genéricas y sin SQL/secretos.

## Quinta migración y etiquetas Unicode

`20261207034529_ExpandInitiativeTagKey` amplía únicamente InitiativeTags.NormalizedValue a nvarchar(161) y su CHECK. La etiqueta visible conserva nvarchar(40) y límite público 1..40. No cambia filas, no modifica las cuatro migraciones anteriores ni altera el contrato. El prefijo temporal de EF es UTC.

Motivo verificado: cuarenta caracteres coreanos se expanden al normalizar NFD y la columna heredada de cuarenta producía 500. La clave necesita capacidad adicional y un terminador no blanco: `InitiativeSearch.TagKey(value)` devuelve Normalize(value) seguido de U+0001. Ese terminador distingue claves como «a» y «a + espacio + diacrítico» en el índice único SQL, que rellena espacios finales, y permite una normalización vacía sin aceptar etiquetas visibles vacías.

Los valores HasData antiguos conservan su representación anterior y sus bytes. Cada creación escribe todas sus claves con TagKey; cada edición retira/reemplaza el conjunto completo dentro de la transacción. No mezclar inserciones aisladas con claves antiguas ni usar Normalize directamente para guardar tags. No aceptar NormalizedValue desde body. Los cuatro derivados de búsqueda de la iniciativa se calculan con InitiativeSearch.Apply en la misma escritura; no requieren un backfill posterior.

Para actualizar cada base final, usar la operación protegida migrate de la [guía SQL](datos-sql-entrega-final.md), que también ejecuta el backfill de EF07. Cinco migraciones completas en Final_Dev/Baseline/Test; las bases históricas conservan dos. No editar migraciones aplicadas ni hacer downgrade de Dev con etiquetas largas.

## Verificaciones reproducibles

Desde servidor-net, SQL Server local disponible y secretos privados configurados:

```sh
dotnet restore ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --locked-mode
dotnet build ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-restore --warnaserror
dotnet run --no-build --launch-profile http -- --final-database=test --final-operation=migrate
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --confirm=InnovationHub_Final_Test --verify-writes --write-export=/private/tmp/ef08-parity.json --write-sql=/private/tmp/ef08-write.sql
node scripts/verify-initiative-writes.mjs --confirm=temporary-mongo --input=/private/tmp/ef08-parity.json
```

Exigir exit 0 antes del siguiente comando; no ejecutar --no-build después de un build fallido. Adaptar las rutas temporales al sistema operativo. La suite exige Test limpia, sin actividad ajena, con ocho iniciativas y cero sesiones/hashes. Prepara datos sintéticos, modifica/restaura solo los seeds usados para estados/estimación y limpia sus filas. No usar sobre Dev.

Esperado: 100 respuestas HTTP/SQL, límites mínimo/máximo, referencias/campos inválidos, orden/reemplazo de listas, Unicode, cuatro derivados inmediatos, conservación de estados/equipo/proyecto, dos rollback SQL y un ganador 200/conflicto 409 en dos PUT. Los fallos 500 de rollback son intencionales y sus CHECK temporales se retiran en finally. La huella de las 14 tablas antes/después coincide.

El comparador ejecuta 94 casos secuenciales sobre Express con Mongo replica set efímero sin volúmenes. Compara status, JSON y Location sin normalizar diferencias. Reutiliza únicamente IDs sintéticos y un reloj de prueba para hacer deterministas valores generados; no modifica el código de Express ni el servidor .NET de producción. Las carreras y fallos SQL inducidos se verifican en SQL, no se presentan como paridad equivalente de concurrencia Mongo. Esto amplía la evidencia sin sustituir EF15.

## Recorrido React ejecutado y reproducible

Levantar API demo con .NET y React real como en la guía de consultas; no modificar el cliente ni usar mock. El helper `--write-ui=prepare --confirm=InnovationHub_Final_Dev` registra la huella y un título sintético propio en un estado privado temporal, sin credenciales. Exige cero sesiones al comenzar.

1. Ingresar Ana con la clave demo privada y abrir /iniciativas/nueva. Completar título preparado, resumen/descripción/problema/beneficiarios válidos, categoría, dos competencias, estimación cuatro, visibilidad pública y tags pruebas/react.
2. Publicar: esperado aviso de publicación y regreso al catálogo; abrir Ver detalle para comprobar título, Publicada/Pública, Ana, un miembro y tres espacios; datos persistidos al recargar.
3. Editar el título agregando « actualizada», estimación cinco y visibilidad privada. Guardar: esperado detalle Privada/Publicada, cuatro espacios y datos persistidos al recargar. Conservar ambas competencias y tags ordenados.
4. En Mis iniciativas debe aparecer la iniciativa actualizada y el indicador Privada. No probar archivar/eliminar: son EF09.
5. Ejecutar `--write-ui=verify --confirm=InnovationHub_Final_Dev`: esperado revisión uno, estado published, datos/derivados correctos y solo periodo/evento inicial.
6. Cerrar Ana y ejecutar `--write-ui=cleanup --confirm=InnovationHub_Final_Dev`: esperado retira exclusivamente iniciativa/periodo/evento/sesión sintéticos y compara las 14 tablas con la huella anterior. No es un comando de mantenimiento general. Una pausa que venza la primera sesión requiere la opción explícita --include-expired-owner-session y permite solo una sesión vencida adicional.

Recorrido ejecutado el 6 de diciembre de 2026: publicación, edición única y recarga correctas. La auditoría SQL y limpieza pasaron; las 14 tablas volvieron a la huella anterior. Se guardaron seis JPEG originales, enlazados en la evidencia. Archivo/eliminación, solicitudes/equipo y aceptación integral permanecen en sus tareas.

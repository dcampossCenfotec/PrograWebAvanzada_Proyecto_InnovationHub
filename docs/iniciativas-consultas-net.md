# Consultas de iniciativas .NET — EF07

Implementación: controlador → `IInitiativeQueriesService` → `InnovationHubContext` → records de salida. La API no devuelve entidades. [Evidencia ejecutada](evidencias/entrega-final/ef07-verificacion.md). React y `api-contract.md` se conservan.

## Rutas y resultados esperados

| Ruta | Entrada y comportamiento |
| --- | --- |
| GET /api/initiatives | Catálogo; visitante solo públicas, con sesión también institucionales y resúmenes restringidos. Privadas solo si el actor puede leerlas. Excluye draft/archived. |
| GET /api/initiatives/mine | Sesión obligatoria; solo propias, incluidos borradores/archivadas/privadas. |
| GET /api/initiatives/{id} | Detalle completo autorizado; UUID inválido 400, inexistente/privada ajena 404, institucional/restringida anónima 401, restringida ajena autenticada 403. |

El propietario puede consultar todos sus estados. Un miembro activo puede leer una privada/restringida, pero draft/archived siguen reservadas al propietario. Un periodo retirado no concede acceso. Un Authorization presente pero vacío, inválido, inactivo, vencido o revocado produce 401; no se degrada a visitante. Para acceso anónimo, omitir el header.

El resumen restringido contiene únicamente id/title/type/summary/category/skills/estimatedMembers/memberCount/availableSpaces/visibility/state/access. Omite owner, tags, fechas y textos extensos. El filtro ownerId exige acceso completo para no revelar al propietario mediante resultados. La búsqueda del resumen usa solo título/resumen; tags únicamente cuando el actor puede leer el recurso.

`memberCount` cuenta periodos activos y `availableSpaces = max(0, estimatedMembers - memberCount)`. La estimación no es un cupo. Los ocho flags de `access` conservan la política contractual, aunque una ruta de escritura/equipo/proyecto todavía no esté migrada; no se alteran para esconder esos pendientes.

## Query permitida

| Ruta | Parámetros |
| --- | --- |
| Catálogo | type, category, skill, q, state, hasSpaces, ownerId, page, size, sort, order |
| Mine | page, size, sort, order |
| Detalle | Ninguno |

Catálogo: sort = createdAt/updatedAt/title/memberCount. Mine: createdAt/updatedAt/title/state. Default createdAt, desc; order asc/desc. Todos los empates usan UUID textual en la misma dirección, porque SQL uniqueidentifier tiene otro orden. page >= 1; size 1..50, default 12. Página posterior al total: 200 con data vacía y total real. Query desconocida/repetida, enums/UUID/rangos inválidos: 400 INVALID_QUERY con fields. q se recorta y admite 2..100 caracteres; hasSpaces acepta true/false. Las categorías/competencias con forma válida pero desconocidas devuelven cero resultados.

La autorización y filtros se aplican antes del total; SQL ejecuta COUNT y SELECT paginado con proyección. La comprobación representativa autenticada registra tres comandos: sesión, count y SELECT con OFFSET/FETCH, sin N+1. No se cargan tablas completas para filtrar después. El detalle revalida el acceso en su SELECT final para impedir una filtración si cambia estado/visibilidad entre consultas.

## Búsqueda, orden y migraciones

Conservar las dos migraciones originales. EF07 añade `20261204233733_InitiativeSearchIndex` (tres columnas de búsqueda) y `20261205000907_InitiativeTitleSortKey` (clave UTF-8). EF08 añade una quinta migración para la clave de etiquetas, sin nuevas tablas de dominio. Los resultados históricos EF07 corresponden a cuatro; el estado vigente usa cinco.

`TitleNormalized`, `PublicSearchText`, `SearchText` y `TitleSortKey` son derivados internos y nunca salen en JSON. La normalización sigue Express: NFD, eliminación de Diacritic y minúsculas españolas con Final_Sigma. No equipara Æ con AE, ø con o ni ß con ss. Las tablas Unicode se generan mediante `scripts/generate-initiative-search-unicode.mjs` y están versionadas; no requieren Node al ejecutar la API.

La collation CI_AI no conserva esas distinciones. La conversión UTF-8 aplicada a la columna SQL en este ambiente también produjo sustituciones; por eso el orden usa una clave varbinary generada por .NET y persistida. Se verificaron mayúsculas/tildes, títulos empatados, caracteres BMP y emoji contra Mongo real. El corpus de 3983 cadenas no demuestra equivalencia de todo Unicode.

Antes de iniciar HTTP, ejecutar desde servidor-net el comando de migración protegido de la [guía SQL](datos-sql-entrega-final.md):

```sh
dotnet build --no-restore --warnaserror
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=migrate
```

Esperado: cinco migraciones completas y backfill explícito de derivados. Este backfill usa lotes de 100 en transacción Serializable, conserva textos originales, fechas, Revision y relaciones, y su repetición no modifica filas. `dotnet ef database update` aislado no ejecuta el backfill de filas no seed: usar el comando protegido anterior. HTTP no migra ni rellena automáticamente.

**Implementado en EF08:** llamar `InitiativeSearch.Apply(initiative, tagsEnOrden)` al crear/editar, después de validar y junto con el guardado transaccional. No aceptar derivados en body ni confiar en que un backfill posterior arregle escrituras incompletas.

## Verificaciones reproducibles

Desde servidor-net, con SQL real y Final_Test limpia, sin cuentas/actividad propia:

```sh
dotnet restore ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --locked-mode
dotnet build ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --confirm=InnovationHub_Final_Test --verify-migration
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --confirm=InnovationHub_Final_Test --export=/private/tmp/ef07-parity.json
node scripts/verify-initiative-reads.mjs --confirm=temporary-mongo --input=/private/tmp/ef07-parity.json
node scripts/verify-initiative-normalization.mjs
```

Ejecutar cada comando solo si el anterior terminó con exit 0; nunca usar un ensamblado viejo después de un build fallido. Adaptar únicamente la ruta temporal al sistema operativo. La primera prueba baja solo Final_Test a la segunda migración y vuelve a actualizar: prohíbe Dev/Baseline. Comprueba seed editado/fila no seed, preservación e idempotencia. La segunda comprueba 111 respuestas HTTP y aserciones SQL y retira sus datos. El comparador requiere Docker y dependencias de servidor-js; crea Mongo efímero sin volúmenes y compara las mismas 111 respuestas, status y JSON exactos, sin normalizar diferencias. Se retira al terminar. No sustituye EF15 ni la prueba de operaciones de escritura.

Para auditar actualización no destructiva de las otras bases:

```sh
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --verify-upgrade=baseline --confirm=InnovationHub_Final_Baseline
dotnet run --project ../pruebas/servidor-net-iniciativas/InnovationHub.VerificacionIniciativas.csproj --no-build -- --verify-upgrade=demo --confirm=InnovationHub_Final_Dev
```

Esperado: cinco migraciones completas, derivados correctos, repetición sin escrituras y huella idéntica de los campos originales de las 14 tablas antes/después. Solo permite un prefijo conocido de dos, tres, cuatro o cinco migraciones. Esta auditoría migra/rellena, pero no reconstruye ni elimina las bases.

## Recorrido React y límites

Levantar demo con la guía SQL. Desde cliente:

```sh
npm ci --cache /private/tmp/innovation-hub-npm-cache
VITE_API_MODE=real VITE_API_BASE_URL=http://127.0.0.1:5080/api npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

Abrir http://localhost:5173 para coincidir con CORS. Usar la clave demo privada; los correos sintéticos están en la guía SQL, sin contraseñas versionadas.

1. Sin sesión, /iniciativas: tres públicas. Buscar HUERTOS: una; buscar MENTORÍAS: cero. Institucional/restringida por URL requiere sesión; privada ajena no disponible.
2. Carla: catálogo con cinco resultados. Reto de reciclaje aparece como resumen restringido, sin propietario/tags. URL directa: Acceso no permitido (403). Mentorías institucional: detalle completo (200); privada: Iniciativa no disponible (404).
3. Cerrar Carla e ingresar Ana: /mis-iniciativas contiene ocho, incluidas privada/borrador/archivada con sus indicadores. Detalles propios privados/borradores/archivados disponibles.
4. Cerrar Ana. Este recorrido EF07 no ejecuta mutaciones: creación/edición tienen su recorrido en EF08; archivo/borrado siguen en EF09; solicitudes/equipo EF12–14. No pulsar Ver equipo ni convertir/proyectos como aceptación de EF07.

El helper `--ui-audit=prepare|cleanup --confirm=InnovationHub_Final_Dev` guarda estado privado en el directorio temporal del sistema. Exige inicialmente cero sesiones; después exige exactamente una sesión nueva revocada de Ana y otra de Carla antes de retirarlas, y compara todos los datos originales. Si una pausa vence la primera sesión de Carla, `--include-expired-carla-session` permite exclusivamente una tercera sesión de Carla vencida sin revocar, además de las dos revocadas; los demás conteos/actores/fechas siguen siendo obligatorios. Es exclusivo de este recorrido, no una limpieza general de sesiones ni de actividad propia.

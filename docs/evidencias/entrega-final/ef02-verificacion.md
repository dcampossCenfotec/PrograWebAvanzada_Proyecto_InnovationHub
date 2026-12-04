# EF02 — traslado de Express y verificaciones ejecutadas

Fecha: 4 de diciembre de 2026, Costa Rica. Base documental: `2793198`, subida a origin/main. **EF02 implementada y verificada**, incluida la corrección de preparación de API07 aprobada por Daniel. Las cinco alertas de dependencias permanecen registradas y sin corregir: requieren un cambio separado autorizado.

## Cambio y límites

Se trasladaron 124 archivos versionados de `servidor/` a `servidor-js/`. En el traslado inicial, 123 conservaron exactamente su contenido y solo cambió el README. Después de la corrección autorizada, las únicas diferencias internas frente al servidor anterior son README y dos declaraciones de índice en una prueba; los otros 122 archivos siguen idénticos por SHA-256.

Los .env y .env.test locales se trasladaron sin modificar sus valores y no se incorporan a Git. Se actualizaron cinco referencias externas del comparador .NET (cuatro imports y createRequire), las guías operativas y los enlaces Markdown del handoff anterior.

El código React, docs/api-contract.md, la lógica Express, los modelos, package.json y el lockfile permanecen intactos. La única modificación de una prueba consiste en usar los nombres de índice reales en su preparación. No se eliminaron restricciones, no se omitieron casos y no se modificó la aplicación para hacer pasar la verificación.

## Ambiente y método

- Node v24.21.0; npm 12.2.0.
- Instalación con `npm ci --cache /private/tmp/innovation-hub-npm-cache`: 181 paquetes agregados, 182 auditados; salida 0.
- Docker Desktop se inició para las pruebas; inicialmente no había MongoDB ni SQL Server en sus puertos locales.
- MongoDB mongo:8.0.34-noble en contenedores exclusivos EF02, sin volúmenes propios, con tmpfs, puerto dinámico solo loopback y replica set innovationHubEf02.
- Las integraciones recibieron URI temporal y nombre de base exclusivo terminado en _test mediante variables de proceso. No usaron una base existente seleccionada por .env.test.
- El seed y npm start utilizaron otra base exclusiva y una contraseña aleatoria solo en memoria.
- La revalidación ejecutó API07 aislada sobre base nueva y después toda la suite sobre esa misma base, comprobando ambos contextos de preparación.
- Ambos contenedores temporales se retiraron después de recolectar evidencia; no se detuvieron contenedores propios ni se tocaron datos Dev.
- No se ejecutó el comparador completo .NET/SQL en EF02: sí se comprobaron sus cinco rutas, imports, resolución de mongoose y sintaxis.
- No se tomaron capturas UI porque el cambio no modifica pantallas; la evidencia de esta tarea son ejecuciones y respuestas HTTP reales. Las capturas de los flujos finales corresponden a EF10/EF16.

## Resultados

| Comprobación | Esperado | Observado |
| --- | --- | --- |
| npm run check antes del traslado | Sin fallos | 91 PASS, 0 FAIL, 8 integraciones omitidas por falta de configuración |
| npm ci con lockfile | Instalar sin alterar dependencias | Exit 0; package.json y lockfile idénticos; cinco alertas audit |
| npm run check después del traslado | Mismo resultado que antes | 91 PASS, 0 FAIL, 8 integraciones omitidas |
| Primera suite con Mongo real | Ocho archivos de integración aprobados | 7 PASS, 1 FAIL, 0 omitidas; conflicto en preparación API07 |
| API07 aislada, tras corrección aprobada | Completar escenarios de archivo/eliminación | Exit 0; 12 PASS contando prueba principal y subpruebas; 0 FAIL y 0 omitidas |
| Suite completa sobre misma base tras API07 | Todos los archivos y subpruebas aprobados | Exit 0; ocho archivos, 19 PASS contando subpruebas; 0 FAIL y 0 omitidas |
| ESLint después de corregir la preparación | Sin errores | Exit 0 |
| npm run seed en base nueva | Cargar fixtures desde nueva ruta | Exit 0; arranque posterior consultó ocho categorías e iniciativa conocida |
| npm start desde servidor-js | Escuchar con configuración aislada | Arranque real aprobado y proceso cerrado |
| GET /api/health | 200 con servicio esperado | 200, data.status=ok, data.service=innovation-hub-api |
| GET /api/categories | 200, ocho categorías | 200, ocho |
| GET /api/initiatives/10000000-0000-4000-8000-000000000001 | 200 e ID consultado | 200 e ID correcto |
| Imports/paquete del comparador .NET | Resolver rutas trasladadas | Cuatro módulos y mongoose resueltos; node --check aprobado |
| Hashes, cliente, contrato y env locales | Sin cambios ajenos al alcance | Aprobado; solo README y preparación de prueba difieren dentro de Express |

Los resultados 12 y 19 incluyen subpruebas del runner de Node; no significan 19 archivos ni 19 integraciones independientes.

## Hallazgo inicial y corrección aprobada

Archivo: `servidor-js/test/integration/initiative-removal.integration.test.js`, líneas 55–56.

Esperado: preparar la base y ejecutar escenarios de archivo/eliminación. La primera corrida se interrumpió antes de esos escenarios con MongoServerError 85 / IndexOptionsConflict:

```text
Index already exists with a different name: request_id_unique
```

La prueba creaba índices únicos {id:1} sin nombre. Otras integraciones ya inicializaban los índices reales `request_id_unique` en requests y `project_public_id_unique` en projects. La limpieza usa deleteMany y conserva índices. Mongo rechazaba crear un índice equivalente con otro nombre.

El archivo y los modelos eran idénticos al estado previo al traslado. Se informó el hallazgo y se esperó aprobación; Daniel autorizó ajustar únicamente las dos declaraciones de la preparación y repetir las integraciones.

Corrección aplicada:

```js
await connection.collection('requests').createIndex(
  { id: 1 }, { unique: true, name: 'request_id_unique' },
)
await connection.collection('projects').createIndex(
  { id: 1 }, { unique: true, name: 'project_public_id_unique' },
)
```

El fragmento está partido en líneas para lectura; el archivo conserva las dos llamadas en sus líneas originales. Se comprobó que el diff de la prueba contiene exclusivamente los dos nombres aprobados.

Revalidación: API07 aislada en base nueva; luego npm run test:integration en la misma base con --test-concurrency=1. Ambas terminaron sin fallos ni omisiones. Esto cubre el índice preparado por la prueba y la coexistencia con índices inicializados por los modelos. ESLint también terminó con salida 0.

Se conserva la [salida inicial fallida](ef02-integracion.log) como antecedente, junto con la [corrida aislada](ef02-api07-aislada.log), la [suite corregida](ef02-integracion-corregida.log) y el [resumen de revalidación](ef02-revalidacion.json). No presentar la corrida inicial como un fallo vigente ni eliminar su evidencia.

## Alertas de dependencias pendientes

npm audit informó cinco alertas: tres moderate, una high y una critical. No se ejecutó npm audit fix ni se cambió el lockfile. El reporte describe avisos de npm y no demuestra explotación de la aplicación.

- Mongoose: high, dependencia directa del servidor.
- cross-spawn: critical, dependencia transitiva.
- eslint, @eslint/config-array y minimatch: moderate en el árbol de herramientas.

Ver [resumen audit](ef02-audit-resumen.json), con rangos, referencias y correcciones disponibles. Cualquier actualización requiere propuesta y aprobación separadas, y pruebas de regresión. Esta aprobación solo cubrió los nombres de índice de la prueba.

## Evidencias conservadas

- [Lint, fixtures y pruebas posteriores al traslado](ef02-check.log).
- [Integración inicial fallida](ef02-integracion.log).
- [API07 aislada tras corrección](ef02-api07-aislada.log).
- [Integraciones completas tras corrección](ef02-integracion-corregida.log).
- [Resumen de revalidación y limpieza temporal](ef02-revalidacion.json).
- [ESLint tras corrección](ef02-lint-corregido.log).
- [Respuestas del arranque HTTP](ef02-arranque.json).
- [Índices reales recolectados durante el diagnóstico](ef02-indices.json).
- [Resultado resumido de npm audit](ef02-audit-resumen.json).

La siguiente tarea del plan es EF03. EF02 queda lista para revisión; sus resultados no implican que los flujos finales .NET ya estén implementados.

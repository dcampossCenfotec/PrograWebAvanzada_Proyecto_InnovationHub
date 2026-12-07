# SQL Server y cuentas de demostración — estado EF08

## Separación y seguridad de los destinos

| Perfil explícito | Base | Uso |
| --- | --- | --- |
| `demo` | `InnovationHub_Final_Dev` | Aplicación y demostración; conserva actividad y credenciales existentes |
| `baseline` | `InnovationHub_Final_Baseline` | Referencia estática HasData: 107 filas y cero sesiones/hashes |
| `test` | `InnovationHub_Final_Test` | Desechable: reconstrucciones y futuros datasets de integración |

Las bases históricas `InnovationHub_Tarea3_Dev` y `InnovationHub_Tarea3_Test` no son los destinos finales. Los nombres antiguos en antecedentes se conservan por trazabilidad. No ejecutar `verify-rebuild.mjs` para la entrega final: pertenece a la reconstrucción histórica.

`--final-database=demo|baseline|test` cambia solo InitialCatalog en memoria, después de exigir Development y una conexión privada identificada con alguno de los cinco nombres exclusivos. Conserva servidor, usuario, contraseña y el valor del secreto. No combinarlo con `--use-test-database`. Sin perfil se mantiene el comportamiento histórico; para levantar la aplicación final usar siempre `demo`.

El perfil no aplica migraciones ni inicializa cuentas al iniciar HTTP. Las operaciones de terminal necesitan además `--final-operation`. `reset-test` solo acepta `InnovationHub_Final_Test` y la confirmación exacta; rechaza Dev/Baseline. Antes de migrar una base preexistente o borrar Test se comprueba historial exacto y ausencia de objetos de aplicación ajenos. Una base existente vacía o con migración parcial requiere revisión: no se adopta ni se borra automáticamente.

## Preparación privada en cada equipo

Desde `servidor-net`, instalar SDK 10.0.404 y tener SQL Server accesible. En el equipo de Daniel basta iniciar su contenedor existente:

```sh
docker start sqlserver
dotnet tool restore
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
```

Esperado: contenedor en ejecución, EF 10.0.15 restaurado y build sin advertencias. No recrear contenedores ni borrar volúmenes. En el equipo de Francisco usar su propia instancia; el nombre del contenedor de Daniel no garantiza que exista allí.

Si todavía falta la conexión privada local a `127.0.0.1,1433`:

```sh
python3 scripts/configure-local-connection.py
python3 scripts/configure-final-demo.py
```

El primer helper guarda `ConnectionStrings:InnovationHub` por stdin y pregunta la contraseña sin mostrarla. Su catálogo inicial sigue siendo el nombre histórico por compatibilidad, pero no exige que esa base exista: el perfil final lo sustituye antes de conectar. Si ya tienes conexión válida, conservarla y ejecutar solo el segundo helper.

El segundo helper pregunta y confirma una clave local de 10–128 caracteres, con letra y número; guarda `Demo:Password` mediante User Secrets sin tocar SQL. Ambos requieren terminal interactiva. Para otro host/puerto configurar la conexión privadamente; no copiarla a archivos versionados, capturas ni conversación.

UserSecretsId sigue siendo `innovation-hub-servidor-net-tarea3`; renombrarlo desconectaría el almacén existente. Development carga los secretos. `dotnet user-secrets list` muestra valores sensibles: no usar su salida como evidencia. La clave `Token:Key` y su uso se implementaron en EF05; ver [guía auth](autenticacion-net.md).

## Crear la demostración y levantar HTTP

```sh
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=check
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=migrate
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=demo
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=verify-demo
dotnet run --no-build --launch-profile http -- --final-database=demo
```

Esperado, por comando:

1. `FINAL_TARGET InnovationHub_Final_Dev; conexión sin abrir.` No consulta SQL.
2. `MIGRATED InnovationHub_Final_Dev; cinco migraciones aplicadas; índices normalizados rellenados: N.` Crea desde cero o actualiza un prefijo conocido de dos/tres/cuatro; ejecuta después el backfill de búsqueda. N puede ser cero. No modifica migraciones aplicadas ni textos, fechas, Revision o relaciones existentes.
3. Primera ejecución: cinco credenciales inicializadas. Repeticiones: cero; conserva hashes, fechas y filas existentes. No inserta usuarios nuevos.
4. Cinco hashes comprobados sin imprimirlos; cuatro usuarios activos y uno inactivo. Una clave incorrecta se rechaza.
5. API en `http://127.0.0.1:5080`; health devuelve 200. No abre Swagger. El ingreso HTTP se implementó y comprobó en EF05: ver [evidencia](evidencias/entrega-final/ef05-verificacion.md); este comando aislado sigue comprobando solo los hashes.

El inicializador trabaja en transacción Serializable y solo completa PasswordHash nulo de los cinco IDs sintéticos. Actualiza UpdatedAt cuando escribe el hash. Rechaza Baseline, bases históricas y destinos ajenos. Una configuración inválida falla antes de escribir. Cambiar Demo:Password posteriormente **no restablece contraseñas existentes**; para recuperar una cuenta demo hay que revisar el caso explícitamente. No borrar Dev para resolverlo.

## Cuentas sintéticas

| Usuario | Correo | Escenario |
| --- | --- | --- |
| Ana Rojas | ana.owner@example.test | Propietaria de las iniciativas del seed |
| Luis Mora | luis.applicant@example.test | Solicitante con historial |
| Carla Vega | carla.outsider@example.test | Tercero activo |
| Elena Solís | elena.member@example.test | Miembro con participación previa |
| Diego Núñez | diego.inactive@example.test | Usuario inactivo: login responde 401 INVALID_CREDENTIALS |

Comparten la clave demo configurada privadamente, con una sal aleatoria distinta por cuenta. No hay contraseña utilizable fija en Git. La inicialización no cambia Active ni las relaciones históricas.

Scrypt usa N=16384, r=8, p=1, sal de 16 bytes y resultado de 64 bytes. `ScryptPasswordHasher` usa BouncyCastle.Cryptography 2.7.0, fijado en proyecto/bloqueos, y comparación de tiempo constante. El formato incluye parámetros/sal/resultado en base64url y es compatible con Express; no se implementa el algoritmo criptográfico a mano. Se comprobó interoperabilidad bidireccional con entradas Unicode y espacios.

## Baseline e integración

```sh
dotnet run --no-build --launch-profile http -- --final-database=baseline --final-operation=migrate
dotnet run --no-build --launch-profile http -- --final-database=baseline --final-operation=baseline
dotnet run --no-build --launch-profile http -- --final-database=baseline --final-operation=fingerprint
```

Esperado: cinco migraciones, 14 tablas de dominio más historial, 107 filas y cero sesiones. Se comprueban relaciones M:N, historial, 15 + 17 rechazos SQL y casos positivos con rollback. La huella incluye esquema/índices/restricciones/filas/historial; antes y después debe coincidir. Nunca inicializar credenciales ni usar esta base para actividad HTTP.

Test se reconstruye exclusivamente con confirmación. Después del verificador queda con HasData limpio y sin credenciales; no se conecta React a Test para demostración. Los datasets nuevos de integración se preparan en Test o transacciones propias, sin reinterpretar actividad de Dev como corrupción del seed.

Preparación de los verificadores desde servidor-net:

```sh
dotnet restore ../pruebas/servidor-net-datos/InnovationHub.VerificacionDatos.csproj --locked-mode
dotnet build ../pruebas/servidor-net-datos/InnovationHub.VerificacionDatos.csproj --no-restore --warnaserror
```

Ejecutar las pruebas finales completas:

```sh
node scripts/verify-final-data.mjs --confirm=InnovationHub_Final_Test
```

Esperado: exit 0 y `OK EF04`. No requiere que exista ninguna base histórica; basta la conexión privada aceptada y Demo:Password. Todas las pruebas de migraciones, reconstrucción doble, guardas, restricciones, credenciales e interoperabilidad siguen siendo obligatorias. El script conserva Dev, mantiene Baseline limpio y termina con Test reconstruido sin credenciales. Requiere Node y el helper criptográfico de Express, que no usa Mongo ni dependencias externas.

Solo si el equipo conserva `InnovationHub_Tarea3_Dev` con las dos migraciones y el catálogo del secreto apunta a ella, se puede añadir la comprobación de preservación histórica:

```sh
node scripts/verify-final-data.mjs --confirm=InnovationHub_Final_Test --verify-legacy
```

Esperado: las mismas pruebas completas más `PASS comparación histórica adicional: Dev permanece intacta.` La comparación adicional falla si no puede comprobarse; no se omite silenciosamente. Francisco no necesita crear una base histórica para usar el primer comando.

La corrección de portabilidad fue aprobada y las dos variantes completas se ejecutaron: el modo normal se probó con la conexión dirigida a Final_Dev solo en memoria, sin cambiar User Secrets. Logs y detalle en [evidencia EF04](evidencias/entrega-final/ef04-verificacion.md).

Para confirmar que no se necesita una migración nueva:

```sh
dotnet ef migrations has-pending-model-changes --no-build -- --environment=Development --final-database=test
```

Esperado: no hay cambios pendientes. EF04 conservó el modelo original; EF07 añadió dos migraciones reales con cuatro derivados internos, sin editar las dos originales. Ver [guía de consultas](iniciativas-consultas-net.md) para búsqueda, orden UTF-8 y backfill. Usar la operación migrate protegida: EF database update aislado no rellena derivados de las filas no seed. Las bases históricas conservan dos migraciones y no se actualizan con estos comandos.

EF08 añade `20261207034529_ExpandInitiativeTagKey`, que amplía solo la clave interna de etiquetas; el texto visible mantiene su límite de cuarenta. La actualización conserva los valores existentes y las cuatro migraciones anteriores. Ver [escrituras de iniciativas](iniciativas-escrituras-net.md) para el motivo Unicode, el terminador interno y la prueba de rollback/concurrencia. El estado actual tiene cinco migraciones; los resultados históricos de EF04/EF07 mantienen sus cantidades originales.

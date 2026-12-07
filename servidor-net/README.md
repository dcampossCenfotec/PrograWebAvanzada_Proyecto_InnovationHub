# Innovation Hub — servidor .NET

## Estado vigente: EF09 — backend verificado, recorrido React pendiente

Las cuatro rutas auth están implementadas con controlador/servicios/records, filtro de sesión y SQL real. Tokens opacos, HMAC-SHA-256 con Token:Key privada, expiración, revocación y sesiones independientes. Se verificaron 51 respuestas HTTP más aserciones SQL, regresión 39 + 18 y recorrido real desde React con capturas.

Configurar Token:Key solo si falta mediante `python3 scripts/configure-token-key.py`; genera y guarda una clave privada sin mostrarla. Ejecutarlo nuevamente rota la clave y deja de reconocer los tokens anteriores. Ver [guía auth](../docs/autenticacion-net.md) para arranque, pruebas y resultados esperados; [evidencia EF05](../docs/evidencias/entrega-final/ef05-verificacion.md) para logs/capturas.

Registro/login ya inician sesión y /perfil carga y guarda mediante EF06. Catálogos públicos, directorio y perfiles propios/terceros están implementados; PUT reemplaza campos/listas de forma atómica y el correo de terceros no se expone. Ver [guía EF06](../docs/perfiles-catalogos-net.md) y [evidencia EF06](../docs/evidencias/entrega-final/ef06-verificacion.md): 87 HTTP/SQL, regresiones 51 + 39 + 18, seis capturas React y limpieza. Perfil/directorio heredados solo piden 50 competencias; el formulario de iniciativas sí carga todas.

Catálogo, mine y detalle de iniciativas usan InitiativesController → IInitiativeQueriesService → SQL → records. Visibilidad, resumen restringido seguro, conteos activos, espacios max0, filtros y paginación SQL. [Guía EF07](../docs/iniciativas-consultas-net.md) y [evidencia](../docs/evidencias/entrega-final/ef07-verificacion.md): 111 HTTP/SQL, 111 comparaciones Express/Mongo, cuatro migraciones con backfill, regresiones y nueve capturas React. EF08 completa POST 201/Location y PUT 200 mediante IInitiativeWritesService, validaciones contractuales y transacciones: 100 HTTP/SQL, 94 comparaciones exactas, seis capturas React y limpieza comprobada. Ver [guía EF08](../docs/iniciativas-escrituras-net.md) y [evidencia](../docs/evidencias/entrega-final/ef08-verificacion.md). EF09 implementa archivo/borrado independientes con protección de historia/revisión: 79 HTTP/SQL y 73 comparaciones exactas; regresiones aprobadas. Recorrido React/capturas pendiente por host de navegador no disponible; no se considera cierre completo. [Guía EF09](../docs/iniciativas-archivo-net.md) y [evidencia](../docs/evidencias/entrega-final/ef09-verificacion.md). Solicitudes/equipo siguen en EF12–14. React y contrato sin cambios.

## SQL y cuentas EF04 conservados

EF04 separa `InnovationHub_Final_Dev`, `InnovationHub_Final_Baseline` e `InnovationHub_Final_Test`, preservando las bases históricas y las dos migraciones originales. EF07 suma dos migraciones de derivados internos, EF08 añade una quinta para ampliar solo la clave normalizada de etiquetas Unicode; usar migrate de la guía para aplicar también el backfill. El inicializador privado completa cinco hashes scrypt y no restablece contraseñas existentes. Cuatro cuentas activas y una inactiva; autenticación HTTP completada y verificada en EF05.

**Usar la [guía SQL final](../docs/datos-sql-entrega-final.md)** para crear/migrar/inicializar y ver resultados esperados. Para la aplicación final, después de preparar demo:

```sh
dotnet run --no-build --launch-profile http -- --final-database=demo
```

El perfil sustituye solo el catálogo en memoria y requiere Development. El arranque no migra ni inicializa automáticamente. Los comandos históricos sin perfil continúan usando el catálogo original del secreto.

La [evidencia EF04](../docs/evidencias/entrega-final/ef04-verificacion.md) registra dos reconstrucciones de Test, 32 rechazos SQL por pasada de restricciones, hashes verificables/idempotentes, interoperabilidad Express/.NET y regresión 39 + 18. La corrección de portabilidad aprobada se verificó en ambos modos: las pruebas finales no requieren la base histórica; `--verify-legacy` añade su comparación si existe y el secreto apunta a ella. Los comandos y requisitos están en la guía SQL.

## Infraestructura EF03 conservada

Se implementó la base de la entrega final: HealthController → IHealthService → HealthDto, resultados tipados, records de respuestas, errores JSON compartidos, X-Request-Id, parseo JSON y CORS explícito. Categorías se migró a CatalogsController en EF06 e iniciativas a InitiativesController en EF07; se retiró PublicReadEndpoints. Auth y perfiles/catálogos están implementados; creación/edición de iniciativas está completada en EF08; archivo/borrado tienen backend verificado en EF09 y recorrido React pendiente; solicitudes siguen pendientes.

`Client:Origin` está en appsettings.json y usa por defecto `http://localhost:5173`. Para abrir React mediante `http://127.0.0.1:5173`, configurar ese origen exacto mediante `Client__Origin` o configuración local; no usar comodines. Sin Origin la API responde normalmente: CORS no sustituye autenticación.

Las carpetas nuevas tienen estas responsabilidades:

| Carpeta | Responsabilidad |
| --- | --- |
| Controllers | Recibir HTTP, obtener servicio por constructor y traducir el resultado |
| Servicios | Resultados tipados, validaciones y operaciones; health no consulta la base |
| Dtos | Records de data, listado, paginación, error y health |
| Infraestructura | Configuración JSON, middleware de parseo/errores/CORS y binding |
| Modelos / Datos / Migrations | Modelo SQL y migraciones conservados, sin cambios en EF03 |

Los errores de sintaxis/tamaño son INVALID_JSON; un cuerpo requerido ausente/incompatible, un campo desconocido o tipo incorrecto produce VALIDATION_ERROR. Nunca se devuelve ProblemDetails, HTML de error ni detalles SQL. Fechas de salida UTC con milisegundos y Z; null se conserva.

Desde servidor-net:

```sh
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet run --launch-profile http -- --final-database=demo
```

Esperado: build sin advertencias; servidor en 127.0.0.1:5080. GET /api/health devuelve 200 y data.status=ok, sin comprobar la disponibilidad de SQL. Una ruta desconocida devuelve el error NOT_FOUND con fields:{}.

Verificaciones ejecutables sin SQL:

```sh
dotnet restore ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --locked-mode
dotnet build ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --no-build
node scripts/verify-http-foundation.mjs
```

Esperado: 39 y 18 comprobaciones aprobadas. El comparador usa las dependencias de servidor-js. Detalle y evidencias: [EF03](../docs/evidencias/entrega-final/ef03-verificacion.md). No se necesita Swagger ni una instancia SQL para estas comprobaciones de infraestructura.

## Antecedentes técnicos conservados

> Referencia histórica: las secciones siguientes reflejan el código de `49eadaf` y las pruebas de noviembre; no son instrucciones vigentes sobre las bases históricas con el código actual. El host actual tiene cinco migraciones, lecturas y creación/edición nuevas: usar las guías finales enlazadas arriba y siempre `--final-database=demo` para HTTP. No ejecutar los antiguos database update/rebuild/read-contract sobre las bases históricas con esta versión. Esas bases se conservan con dos migraciones. El trabajo actual y sus verificaciones están en el [plan final](../docs/plan-entrega-final.md), [matriz](../docs/matriz-evaluacion-entrega-final.md) y el handoff que Daniel entrega personalmente fuera de Git.

Estado: **T3B-05 verificado en el equipo de Daniel; bloque listo para revisión y commit**. Modelo relacional completo, dos migraciones/HasData, dos GET públicos y reconstrucción comprobada en SQL Server. La recepción en el equipo de Francisco y sus tareas 06–08 siguen pendientes. Esta API parcial no sustituye Express ni cambia el cliente React. No incluye Swagger porque la consigna no lo exige.

## Versiones y compilación

Ejecutar dentro de `servidor-net`. Instalar el SDK **10.0.404**, fijado por `global.json` (el runtime solo no basta). Paquetes EF Core y herramienta local `dotnet-ef`: **10.0.15**. No instalar/actualizar EF globalmente ni cambiar a EF 11.

```sh
dotnet --version
dotnet tool restore
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet ef --version
```

Esperado: SDK 10.0.404, herramienta 10.0.15, restauración y compilación sin errores/advertencias. NuGet requiere conexión la primera vez; `packages.lock.json` fija también las dependencias transitivas.

## Configurar SQL Server local y user-secrets

La clave es **`ConnectionStrings:InnovationHub`**. El proyecto tiene el identificador público `UserSecretsId=innovation-hub-servidor-net-tarea3`; ASP.NET Core carga el almacén local automáticamente en **Development**. El valor no pertenece a appsettings, código, .env ni Git.

En el equipo de Daniel existe el contenedor Docker **sqlserver** con puerto `1433:1433`. Antes de conectar:

```sh
docker start sqlserver
docker ps --filter name=sqlserver
```

Esperado: el contenedor aparece en ejecución, con el puerto publicado. No crear otro ni borrar volúmenes para levantarlo. En otro equipo se necesita una instancia propia accesible; el nombre del contenedor no garantiza que exista.

Opción asistida (Python 3, terminal interactiva):

```sh
python3 scripts/configure-local-connection.py
```

Pide usuario (Enter usa `sa`) y contraseña oculta, y guarda la conexión a `127.0.0.1,1433`, base **InnovationHub_Tarea3_Dev**, en user-secrets mediante JSON por stdin. No deja la contraseña en argumentos ni historial de la terminal y no crea/modifica la base. `TrustServerCertificate=True` corresponde solo a esta configuración local de desarrollo.

Si ya tienes una cadena configurada en privado, también puedes usar `dotnet user-secrets set "ConnectionStrings:InnovationHub" "<CADENA_LOCAL>"`. Debe apuntar a una base exclusiva de Tarea 3; no pegar su valor en documentación, capturas ni conversación. Para verla localmente existe `dotnet user-secrets list`, que muestra la contraseña: no compartir esa salida.

Antes de ejecutar migraciones, comprobar el destino sin abrir la conexión:

```sh
dotnet run --no-build --launch-profile http -- --check-sql-target=true
```

Esperado: `Destino permitido: InnovationHub_Tarea3_Dev. No se ha ejecutado ninguna consulta.` También se permite `InnovationHub_Tarea3_Test` para pruebas. Cualquier otro destino se rechaza en este modo; no continuar con una migración si falla. Los comandos EF estándar no incorporan esa protección: comprobar siempre primero el destino.

## Aplicar y verificar las dos migraciones

Migraciones versionadas: **InicialUsuariosIniciativas** (núcleo) y **AgregarSolicitudesEquiposProyectos** (solicitudes, equipos, historia y proyectos). Añaden FK, índices únicos/filtrados, CHECK y HasData estático, sin `EnsureCreated`. La segunda agrega cinco tablas y no modifica ni elimina las filas del núcleo. El arranque HTTP no aplica migraciones automáticamente.

Dentro de servidor-net, después de confirmar el destino exclusivo:

```sh
dotnet ef database update -- --environment Development
dotnet ef migrations list -- --environment Development
dotnet ef migrations has-pending-model-changes -- --environment Development
```

Esperado: actualización finaliza con `Done.`, la lista muestra las dos migraciones aplicadas (sin Pending) y no hay cambios de modelo pendientes. Repetir `database update` no duplica la siembra. El prefijo de fecha del archivo de migración lo genera EF en UTC; el nombre lógico es el mostrado arriba.

La base tiene **14 tablas de dominio**, más `__EFMigrationsHistory`:

| Tabla | Filas HasData |
| --- | ---: |
| Users | 5 |
| Categories | 8 |
| Skills | 10 |
| Initiatives | 8 |
| UserSkills | 7 |
| UserInterests | 7 |
| InitiativeSkills | 16 |
| InitiativeTags | 13 |
| Sessions | 0 |
| ParticipationRequests | 5 |
| Memberships | 12 |
| MembershipEvents | 13 |
| Projects | 1 |
| ProjectTechnologies | 2 |

Son **107 filas sintéticas** sin contraseñas ni sesiones. El núcleo aporta 74 y la segunda etapa 33. Hay 11 membresías activas y una retirada; el proyecto conserva tres activos, un periodo retirado y estimado 2 (espacios calculados cero). El equipo y dueño del proyecto se obtienen de su iniciativa, sin duplicarlos. La descripción de columnas, índices, CHECK, cardinalidades y borrado está en la [sección Modelo relacional](../docs/modelo-datos.md#modelo-relacional).

Verificación del núcleo, sin iniciar HTTP:

```sh
dotnet run --no-build --launch-profile http -- --verify-core=true
```

Esperado: comprobaciones PASS de totales, competencias M:N, nivel/orden, **15 rechazos SQL esperados** (duplicados, FK, enums, tamaños, posiciones, borrado y fechas), límite UTF-16 y Cascade en listas propias. Finaliza con `OK T3B-02`. Cada escritura se revierte y se comprueba que no queda alterada la siembra. Ejecutar solo sobre una base exclusiva sin datos añadidos: los totales exactos corresponden a seed limpio.

Esta prueba del núcleo sigue cubriendo las nueve tablas originales (74 filas). Para el modelo completo, ejecutar además:

```sh
dotnet run --no-build --launch-profile http -- --verify-domain=true
```

Esperado: pasa primero el núcleo y después el dominio completo (107 filas), **17 rechazos adicionales**, intentos históricos permitidos y reincorporación con otro ID tras conversión. Finaliza con `OK T3B-03`. Cada escritura se revierte. La prueba demuestra el modelo SQL; no significa que existan ya endpoints .NET para aceptar solicitudes o convertir proyectos.

Estas pruebas no sustituyen `sql/consultas.sql` de Francisco ni las comparaciones de los GET. El procedimiento de reconstrucción completa aparece más abajo; su ejecución SQL de cierre fue aprobada el 13 de noviembre de 2026.

## Comparar actualización incremental y construcción desde cero

La base Dev contiene la evolución desde el núcleo. Para aplicar ambas migraciones a una base de prueba independiente sin cambiar el secreto, se permite el argumento **`--use-test-database=true`** solo en Development. Cambia únicamente el nombre a **InnovationHub_Tarea3_Test**, conservando el servidor/autenticación privados. Confirmar el destino antes de migrar:

```sh
dotnet run --no-build --launch-profile http -- --check-sql-target=true --use-test-database=true
dotnet ef database update -- --environment Development --use-test-database=true
dotnet run --no-build --launch-profile http -- --verify-domain=true --use-test-database=true
dotnet run --no-build --launch-profile http -- --compare-databases=true
```

Esperado por paso: destino Test permitido; migraciones aplicadas y siembra cargada; `OK T3B-03` sobre Test; comparación con columnas/tipos/nullabilidad, FK/borrado, CHECK, índices, **todos los valores de las 14 tablas y el historial** iguales entre Dev/Test. La comparación es de lectura y no imprime datos ni cadenas. Debe ejecutarse desde la configuración Dev, sin el argumento use-test-database.

Si Test ya existe, update solo aplica lo pendiente: eso **no demuestra por sí solo** que se creó desde cero. Para comparar la siembra, ambas bases deben estar sin datos añadidos por el usuario. Usar el procedimiento T3B-05 únicamente tras confirmar que Test es exclusiva y descartable.

## Reconstrucción y cierre del bloque Daniel (T3B-05)

La ejecución completa de referencia terminó con **OK T3B-05** el 13 de noviembre de 2026 en el equipo de Daniel: Test reconstruida, dos migraciones/14 tablas/107 filas idénticas, update repetido sin cambios, 42 comparaciones HTTP y Dev intacta. Ejecutar **solo cuando Test sea una base exclusiva y descartable**, sin datos de trabajo de nadie. Se elimina únicamente **InnovationHub_Tarea3_Test**. Dev no se borra ni se migra con este script. Detener otros procesos que utilicen Test durante la comprobación; las huellas requieren datos estables.

Requisitos: SDK/EF fijados, Node, Docker activo, dependencias Express instaladas y ambas bases Dev/Test con las dos migraciones y siembra equivalentes. Si Test todavía no existe en tu equipo, primero confirmar su destino y ejecutar el update de la sección anterior; no apuntar el secreto a otra base para evitar una guarda. El secreto debe apuntar a **InnovationHub_Tarea3_Dev** para comparar y comprobar que Dev queda intacta.

Desde `servidor-net`:

```sh
node scripts/verify-rebuild.mjs --confirm=InnovationHub_Tarea3_Test
```

Procedimiento y resultado esperado:

1. Restaura herramienta/paquetes con lockfile, verifica versiones y compila con advertencias como errores.
2. Demuestra que la guarda de reconstrucción rechaza Dev. En Test comprueba el nombre exacto, las dos migraciones y ausencia de tablas/vistas/procedimientos/funciones/triggers/secuencias/sinónimos ajenos al modelo. Compara esquema y todas las filas con Dev y ejecuta las pruebas de restricciones con rollback. Si algo difiere, se detiene **antes de drop**; no desactivar la guarda ni cambiar los resultados para continuar.
3. Guarda en memoria huellas SHA-256 de esquema, datos e historial, sin imprimir sus valores privados. Ejecuta el comando EF que exige la consigna:

   ```sh
   dotnet ef database drop --force --no-build -- --environment Development --use-test-database=true
   ```

4. Confirma mediante `master` que Test ya no existe. Inicia un host .NET temporal, sin hacer peticiones, y vuelve a comprobar que Test sigue ausente: arrancar el host no crea ni migra la base. Cierra ese host.
5. Ejecuta `dotnet ef database update --no-build -- --environment Development --use-test-database=true`; comprueba las dos migraciones y que el esquema, las 107 filas y el historial coinciden exactamente con la huella previa. Repite update y exige la misma huella, sin duplicados.
6. Repite el núcleo/dominio (32 rechazos esperados y casos positivos, siempre con rollback). Ejecuta dos veces el verificador de contrato, cada vez con servidores nuevos: **42 comparaciones HTTP/JSON** en total. Test conserva la misma huella tras cada ejecución; Dev debe conservar su huella original.
7. Compara finalmente Dev/Test y comprueba que no hay cambios pendientes del modelo. Esperado al terminar: **`OK T3B-05`**. Ese resultado no equivale a la aceptación en el equipo de Francisco ni completa SQL/investigación/etiqueta.

Los pasos se ejecutan secuencialmente y se detienen ante un fallo. Una invocación sin la confirmación exacta o con argumentos adicionales se rechaza antes de lanzar herramientas. El script no recibe ni modifica credenciales; los procesos usan el secreto local. Los logs externos se capturan sin volcarlos al fallar para evitar exponer datos de conexión. Si hay error, revisar localmente el comando de la etapa indicada y compartir solo el mensaje redactado.

Si se interrumpe **después de drop**, Test puede quedar ausente o con migraciones pendientes; Dev permanece como referencia. Tras resolver la causa, comprobar el destino Test y aplicar el update anterior para recuperar la siembra. No ejecutar un drop sobre Dev ni cambiar user-secrets como recuperación. La huella cubre columnas/tipos/nulabilidad/defaults, FK/borrado, CHECK, índices y valores de las 14 tablas más historial; no sustituye un respaldo ni certifica configuraciones externas del servidor SQL.

Las guardas y las huellas reutilizan la conexión abierta de EF. SqlClient oculta la contraseña al leer ConnectionString después de abrirla con `Persist Security Info=false`; por eso se conserva esa protección y se evita construir una segunda conexión desde esa cadena saneada.

La verificación espera exactamente las dos migraciones actuales. Una futura corrección legítima del modelo exige actualizar el verificador y la documentación con su migración real, no ocultar diferencias ni editar migraciones ya compartidas. La aceptación y las tareas restantes están en la [guía de Francisco](../docs/handoff-francisco-tarea3.md).

## Ejecutar el host HTTP actual

```sh
dotnet run --no-build --launch-profile http
```

Esperado: escucha en **http://127.0.0.1:5080**. Los dos GET siguientes responden según contrato. No se aplica una migración por arrancar el host; cada GET consulta SQL Server. Swagger no está implementado. Detener con Ctrl+C.

## Dos GET del contrato (T3B-04)

| Ruta | Resultado |
| --- | --- |
| GET `/api/categories` | 200, `{data:[{id,name}]}`, categorías activas ordenadas por NameNormalized/Id, sin paginación. |
| GET `/api/initiatives/{id}` | 200 para iniciativa pública visible; incluye competencias M:N ordenadas, dueño seguro, etiquetas, fechas UTC, capacidades de visitante, miembros activos y espacios calculados ≥0. |

Para el detalle, institucional/restringida anónima devuelve **401**; privada/borrador/archivada/inexistente **404**; UUID inválido o query no admitida **400**. El mínimo de validación/errores está acotado a estas dos rutas: no se ha construido el middleware ni la capa de validación de la API final.

Consumir el detalle **sin Authorization**: todavía no hay autenticación .NET y cualquier encabezado de ese tipo devuelve 401. No se simula un dueño ni se validan tokens del servidor Express. El catálogo de categorías es público y no intenta autenticar ese encabezado, como Express. Esta fase no sustituye Express ni cambia el cliente React/CORS.

Abrir `requests.http` con un cliente HTTP compatible, o ejecutar la comparación automática que lo usa como fuente de casos. Con HasData limpio se esperan: Huertos (`...001`) 1 miembro/4 espacios; Accesibilidad (`...002`) 2/2; Orientación laboral convertida (`...008`) 3/0, excluyendo al periodo retirado. Cada uno devuelve dos competencias en el orden original; capacidades de edición, borrado, solicitud y conversión en false para visitante.

`Select` limita las columnas; `AsNoTracking` evita rastreo de lecturas y `AsSingleQuery` resuelve las dos listas pequeñas acotadas en una consulta, sin N+1. Las fechas se formatean a milisegundos UTC con Z; System.Text.Json representa Guid como texto canónico. La consulta exitosa filtra visibilidad/estado en SQL. Si no hay resultado, otra proyección mínima de visibilidad/estado decide 401/404 sin cargar contenido privado. Referencias: [proyección eficiente](https://learn.microsoft.com/ef/core/performance/efficient-querying), [consultas asíncronas](https://learn.microsoft.com/ef/core/querying/async).

## Verificación automática del contrato HTTP

Requiere Docker activo, Node compatible con `servidor-js/package.json`, dependencias Express instaladas, binario .NET compilado y las dos migraciones aplicadas en **InnovationHub_Tarea3_Test**. El secreto local sigue siendo el mismo; el script selecciona Test en memoria. Si faltan dependencias JS, desde servidor-net:

```sh
cd ../servidor-js
npm ci --cache /private/tmp/innovation-hub-npm-cache
cd ../servidor-net
```

Preparación de .NET y de la base exclusiva (comprobar el nombre antes de update):

```sh
dotnet build --no-restore --warnaserror
dotnet run --no-build --launch-profile http -- --check-sql-target=true --use-test-database=true
dotnet ef database update -- --environment Development --use-test-database=true
node scripts/verify-read-contract.mjs
```

El script levanta MongoDB **8.0.34-noble** temporal, sin volumen y publicado solo en loopback con puerto libre; Express y el binario .NET usan también puertos locales libres. Inserta fixtures sin contraseña para lecturas en una base Mongo temporal (no prueba logins), crea los módulos/controladores/servicios/repositorios reales de Express y consulta .NET contra SQL Server Test. No usa mocks ni cambia bases Mongo de desarrollo.

Ejecuta los **14 casos de requests.http** y siete adicionales: UUID versión/variante incorrecta, UUID con letras mayúsculas inexistente, query repetida/no admitida, precedencia de errores y encabezados de autenticación inválidos. Compara status y JSON completo; comprueba campos privados, fechas, flags, orden, miembros y espacios. Inspecciona las trazas reales del host: una consulta por lectura exitosa, sin columnas privadas ni N+1; los fallos de acceso pueden usar una segunda consulta mínima.

Esperado: **21 comparaciones aprobadas** y `OK T3B-04`. Cierra .NET, Express, conexión Mongo y su propio contenedor mediante finally. No modifica la siembra SQL ni escribe secretos. La primera ejecución puede descargar la imagen Mongo; no requiere ejecutar el compose de desarrollo. El script usa binario Debug `bin/Debug/net10.0/InnovationHub.ServidorNet.dll`, por lo que hay que compilar después de cambiar el código.

## Organización

- `Program.cs`: host, DI, modos de terminal y registro de las dos lecturas públicas.
- `Modelos/`: catorce entidades; navegaciones y claves públicas.
- `Datos/Configuraciones/`: límites, índices, CHECK, M:N y delete behaviors explícitos.
- `Datos/CoreSeed.cs` y `DomainSeed.cs`: HasData fijo, independiente de JSON/rutas externas en ejecución.
- `Datos/InnovationHubContext.cs`: DbSet y aplicación de configuración/seed.
- `Migrations/`: dos migraciones evolutivas reales, metadatos y snapshot generados por EF.
- `Verificacion/`: pruebas SQL del núcleo/dominio, comprobación de destino, comparación incremental/limpia y guardas/huellas de reconstrucción.
- `scripts/configure-local-connection.py`: configuración privada asistida de la conexión.
- `.config/dotnet-tools.json`, `global.json`, csproj y lockfile: versiones reproducibles.
- `Lecturas/PublicReadEndpoints.cs`: Select asíncrono, proyección contractual y controles mínimos de acceso anónimo.
- `requests.http`: 14 casos ejecutables contra el host.
- `scripts/verify-read-contract.mjs`: comparación HTTP/JSON real con Express+MongoDB temporal y .NET+SQL Server Test; controla su limpieza.
- `scripts/verify-rebuild.mjs`: cierre secuencial con destino Test explícito, drop/update, huellas y dos ejecuciones del contrato.
- Próximos: revisión/commit de 05 y recepción de Francisco; después `sql/consultas.sql`, experimentos y cierre (06–08).

Plan/criterios/checklists: [Tarea 3, parte B](../docs/tarea3-parte-b.md). Incorporación del compañero: [guía de Francisco](../docs/handoff-francisco-tarea3.md). La fuente PDF ya está [extraída y cacheada](../docs/fuentes/consigna-tarea3.md); no reconvertirla para retomar.

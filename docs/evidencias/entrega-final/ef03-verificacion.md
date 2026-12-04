# EF03 — base por capas y contrato HTTP compartido

Fecha: 4 de diciembre de 2026, Costa Rica. Base: EF02, commit `4e872fc` subido a origin/main. **EF03 implementada y verificada**, sin conectar a SQL Server ni modificar datos.

## Alcance entregado

- Controllers/HealthController recibe IHealthService por constructor; el controlador base traduce resultados tipados y permite 200/201 con Location/204 y errores contractuales.
- Servicios contiene HealthService, ServiceResult/ServiceError y validación reutilizable de nombres, multiplicidad y ventana de paginación.
- Dtos contiene records para data, listado/paginación, errores y health.
- Infraestructura configura JSON camelCase estricto, fechas UTC con milisegundos, errores sin detalles, X-Request-Id, límite JSON 100 KiB y CORS con origen explícito.
- Program configura y registra la base compartida, mapea controladores y conserva las dos lecturas anteriores.
- El GET de health es operativo: solo vida del proceso, sin afirmar que SQL está disponible.
- Los GET anteriores de categorías y detalle todavía conservan su estructura transitoria. Su conversión completa a controladores, servicios y records corresponde a EF06/EF07. EF03 no completa autenticación, permisos de dominio ni CRUD.

La lógica Express, React, contrato, modelo relacional, migraciones y dependencias del servidor .NET no se modificaron. El ejecutable de pruebas reutiliza los paquetes transitivos del proyecto y el framework instalado, sin incorporar xUnit/TestHost ni un proveedor de base en memoria.

## Comandos ejecutados

Desde servidor-net, SDK fijado en global.json:

```sh
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet restore ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj
dotnet build ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --no-build
node scripts/verify-http-foundation.mjs
```

El lockfile nuevo del verificador permite repetir su restore con --locked-mode. Sus scripts de prueba abren puertos efímeros loopback y los cierran al terminar. El ejecutable aislado no registra DbContext ni carga User Secrets; el script del host principal fuerza Testing y una conexión ficticia que no se consulta.

## Resultados observados

| Comprobación | Resultado |
| --- | --- |
| Restore bloqueado y build del servidor | Aprobados; cero advertencias/errores |
| Build final del ejecutable con referencia al servidor | Aprobado; cero advertencias/errores |
| Ejecutable HTTP/configuración | 39 PASS; cierre normal |
| Host principal y comparación con Express | 18 PASS; cierre normal |
| Errores 400/401/403/404/409/500 | Formato contractual, fields objeto; sin ProblemDetails ni trazas |
| Creación y eliminación del fixture de pruebas | 201 con Location; 204 sin cuerpo |
| JSON inválido/escalar/excesivo | 400 INVALID_JSON |
| Cuerpo ausente/vacío/incompatible y campos desconocidos/tipos incorrectos | 400 VALIDATION_ERROR |
| CORS | Origen permitido, 204 de preflight y headers explícitos; ajeno 403; sin cookies |
| Paginación compartida | Defaults, size máximo, duplicados, desconocidos, enteros seguros y desbordamiento comprobados |
| Fechas y serialización | CamelCase, UUID textual, null conservado y UTC fffZ para DateTime/DateTimeOffset |
| Fallo controlado del servicio | 500 genérico; dependencia reemplazada solo en el host de pruebas |
| Ruta __verification/probe en host principal | 404; no forma parte del servidor publicado |
| Lecturas anteriores con ID/query/token inválidos | Códigos previos conservados sin consultar SQL |

39 y 18 son comprobaciones de esta infraestructura; no representan 57 endpoints ni pruebas de autenticación o persistencia ya implementadas.

## Discrepancias y aprobación antes de corregir

La primera ejecución aprobó 13 casos y se detuvo en cuerpo ausente: esperaba 400 VALIDATION_ERROR y recibió 400 INVALID_JSON. Un diagnóstico temporal conservó todas las aserciones y continuó para recolectar el resto: 36 PASS y ese único FAIL. No se cambió la prueba para hacerla pasar.

Causa: ASP.NET clasifica ese fallo de binding como 415; la primera adaptación lo confundía con sintaxis JSON rota. Se informó y Daniel aprobó cambiar la traducción del 415 a 400 VALIDATION_ERROR con indicación de body. JSON roto y exceso de tamaño mantienen INVALID_JSON. Se añadieron regresiones de cuerpo vacío y Content-Type incompatible.

Al agregar la segunda regresión se introdujo un literal JSON mal escapado en la prueba. Impidió compilar el verificador, sin afectar la compilación del servidor. Se informó y Daniel aprobó corregir exclusivamente el literal usando una cadena raw C#. La aserción permaneció igual. La compilación y las 39 comprobaciones finales se ejecutaron después de ambas correcciones.

La evidencia inicial se conserva como antecedente; los resultados finales aprobados están en archivos separados. No afirmar que el diagnóstico temporal fue una suite aprobada.

## Evidencias

- [Corrida HTTP inicial, detenida en cuerpo ausente](ef03-http-inicial.log).
- [Diagnóstico temporal con todas las aserciones y 36 PASS / 1 FAIL](ef03-diagnostico-inicial.log).
- [Compilación final](ef03-compilacion.log).
- [39 comprobaciones finales](ef03-http-final.log).
- [18 comprobaciones del host principal](ef03-host-principal.log).

No se tomaron screenshots UI porque EF03 no cambia pantallas y sus pruebas son de infraestructura HTTP. Las capturas de los flujos implementados y respuestas finales corresponden a EF10/EF16. Las alertas npm de EF02 siguen pendientes de una decisión separada; no se actualizaron dependencias.

## Referencias técnicas consultadas

Estas fuentes orientan la configuración del framework; los resultados anteriores provienen de las ejecuciones del proyecto:

- [Controladores y comportamiento de ApiController](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0).
- [Orden del middleware y CORS](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0).
- [CORS explícito en ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-10.0).
- [Propiedades JSON no declaradas](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/missing-members).

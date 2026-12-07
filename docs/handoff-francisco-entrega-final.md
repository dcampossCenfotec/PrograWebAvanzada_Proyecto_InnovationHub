# Handoff para Francisco — entrega final Innovation Hub

Estado: **guía inicial del plan aprobado; el bloque de Daniel está en progreso; no está completo**. No iniciar EF12 a partir de este archivo sin comprobar recepción de EF02–EF11. Fecha de actualización: 6 de diciembre de 2026.

Este archivo debe conservarse en Git y publicarse con el repositorio. No excluirlo mediante .gitignore. Es independiente de los handoffs históricos de Avance 2 y Tarea 3.

## 1. Qué se entrega y qué significa este estado

Consigna final ajustada: registro/login + CRUD A de iniciativas + CRUD B de solicitudes, desde React de Avance 2 sin cambios de código, sobre ASP.NET Core, EF Core y SQL Server. Autorización completa. Entrega el 9 de diciembre de 2026 a las 23:55, Costa Rica.

Daniel comunicó que el profesor sustituyó la presentación/defensa por respuestas con screenshots. Se mantienen docs/respuestas.md, las cinco explicaciones y los extractos de código real. No preparar presentación o defensa.

La implementación .NET preexistente se hizo para una consigna anterior de Tarea 3, nunca evaluada ni necesaria para la verdadera Tarea 3. Se conservó y ahora se reutiliza selectivamente. No seguir tareas antiguas T3B-06/07/08 como obligaciones de esta entrega.

Daniel: EF01–EF11. Francisco: EF12–EF17. Dependencias permitidas. Un autor real por tarea y revisión del compañero; no suplantar autoría ni crear cambios vacíos.

**Recepción todavía pendiente:**

- Base de código inspeccionada: `49eadaf`, rama `main`.
- Commit real de cierre Daniel/EF11: pendiente de producir y comunicar.
- Pruebas Daniel: EF02–EF08 ejecutadas y enlazadas; EF09–EF11 pendientes. No confundir con pruebas históricas del 13 de noviembre.
- Autenticación final: EF05 implementada y verificada. Consultas de iniciativas: EF07 verificadas; creación/edición EF08 verificadas; archivo/borrado EF09 pendientes.
- Respuestas escritas: EF10 pendiente. Capturas auténticas parciales: auth, perfiles, lecturas y creación/edición EF05–EF08 disponibles; faltan los demás flujos.
- EF02 trasladó Express a `servidor-js/` y quedó verificada: 91 pruebas generales; después de la corrección autorizada de dos nombres de índice, API07 aislada aprobó 12 resultados y la suite completa 19 contando subpruebas, sin omisiones. Lógica y dependencias intactas; cinco alertas audit pendientes de decisión separada. Ver [evidencia EF02](evidencias/entrega-final/ef02-verificacion.md).
- EF03 añadió health por controlador/servicio, records y base HTTP compartida; 39 + 18 comprobaciones aprobadas sin SQL. Se conservan los dos GET anteriores, que se refactorizan en EF06/EF07. Auth se completó después en EF05; los CRUD siguen pendientes. Ver [evidencia EF03](evidencias/entrega-final/ef03-verificacion.md).

- EF04 preparó las tres bases finales y credenciales demo privadas; SQL, reconstrucción e interoperabilidad scrypt verificados. El verificador integral funciona sin base histórica; `--verify-legacy` añade esa comparación en equipos que la conservan. Ambas variantes completas fueron verificadas después de la corrección aprobada. Ver [guía SQL](datos-sql-entrega-final.md) y [evidencia EF04](evidencias/entrega-final/ef04-verificacion.md).

- EF05 implementó registro/login/me/logout, filtro reutilizable y actor scoped, con Token:Key privada usada en HMAC-SHA-256. 51 respuestas HTTP verificadas más aserciones SQL y regresión 39 + 18; React real con capturas, cuentas efímeras eliminadas y huellas SQL intactas. Ver [guía auth](autenticacion-net.md) y [evidencia EF05](evidencias/entrega-final/ef05-verificacion.md). Perfil se completó posteriormente en EF06.

## 2. Lectura y organización de documentación

Leer en este orden:

1. [Plan aprobado](plan-entrega-final.md): alcance, decisiones, todos los commits y checklists.
2. [Matriz de evaluación](matriz-evaluacion-entrega-final.md): 13 criterios, instrucciones adicionales, casos y evidencias.
3. [Consigna final en texto](fuentes/consigna-entrega-final.md): fuente por páginas y aclaraciones diferenciadas.
4. [Contrato HTTP congelado](api-contract.md): cuerpos, formatos, rutas, estados y permisos exactos.
5. [Modelo de datos](modelo-datos.md): incluye Mongo y sección relacional; EF17 lo sincroniza con el cierre.
6. README raíz y [README .NET](../servidor-net/README.md): instrucciones existentes y estado parcial.
7. Este handoff: recepción, interfaces y tus incrementos.

Documentos históricos: plan-avance2.md, bitacora-avance2.md, handoff-francisco.md, tarea3-parte-b.md y handoff-francisco-tarea3.md. Conservarlos como antecedentes; no usarlos como lista actual de pendientes. La afirmación histórica de un verificador aprobado no implica que una entrega académica fue evaluada.

- EF06 completó catálogos, directorio y perfil propio/público con PUT atómico. 87 HTTP/SQL + regresiones 51/39/18 y React real con seis capturas; datos efímeros limpiados, huellas intactas. Ver [guía](perfiles-catalogos-net.md) y [evidencia](evidencias/entrega-final/ef06-verificacion.md). Perfil/directorio heredados cargan solo 50 skills; el formulario de iniciativas sí carga todas. No confundir selector de propietarios aprobado con listado de iniciativas, completado posteriormente en EF07.

Documento futuro: `docs/respuestas.md` se desarrolla en EF10. `docs/capturas/entrega-final/` ya contiene capturas genuinas de auth recolectadas en EF05; EF10/16 completan y enlazan las evidencias finales.

EF07 completó catálogo, mine y detalle: 111 HTTP/SQL + 111 paridad Express/Mongo, regresiones, reconstrucción y nueve capturas React; datos temporales retirados y huellas intactas. [Guía de consultas](iniciativas-consultas-net.md) y [evidencia](evidencias/entrega-final/ef07-verificacion.md). Disponibles `IInitiativeQueriesService.ListAsync/GetAsync`, `InitiativeAccess.CanRead/RequireDetails/Capabilities`, `OptionalSessionAttribute` y records `InitiativeDto/InitiativeAccessDto/InitiativeOwnerDto`. Las consultas cuentan activos y calculan espacios max0; resumen restringido omite propietario/tags/fechas. No reutilizar una proyección completa para un resumen.

Los cuatro campos internos se calculan con `InitiativeSearch.Apply(initiative, tagsEnOrden)` en creación/edición (implementado y verificado en EF08) y nunca se aceptan por body. El backfill es migración explícita, no sustituto del cálculo al guardar. El orden por título usa TitleSortKey UTF-8 en SQL y desempata por UUID textual. Los flags access conservan capacidades reales aunque la ruta correspondiente aún esté pendiente; no equivale a haber migrado equipo/proyectos.

EF08 completó POST/PUT de iniciativas: [guía](iniciativas-escrituras-net.md) y [evidencia](evidencias/entrega-final/ef08-verificacion.md). Disponibles IInitiativeWritesService.CreateAsync/UpdateAsync, CreateInitiativeDto/UpdateInitiativeDto y validación manual compatible con Express. Creación guarda iniciativa, listas, periodo y evento inicial en una transacción. Edición escribe primero la Revision común con tracking, luego reemplaza listas dentro de la misma transacción. EF09 y las decisiones de solicitudes deben competir por esa fila antes de modificar relaciones; no basta releer y guardar sin revisión.

La quinta migración amplía InitiativeTags.NormalizedValue a 161. Guardar nuevas claves mediante InitiativeSearch.TagKey (normalización + U+0001); nunca Normalize directamente. Cada edición reemplaza el conjunto completo. HasData anterior y migraciones aplicadas no cambian. Se verificaron 100 HTTP/SQL, 94 paridad secuencial y seis capturas; dos fallos SQL revierten todo y dos PUT producen 200/409. La paridad secuencial no demuestra equivalencia de todas las carreras Mongo/SQL: EF15 sigue pendiente. Los helpers --write-ui auditan únicamente su fixture sintético; no son mantenimiento general.

## 3. Código disponible y responsabilidades

| Ruta actual | Uso |
| --- | --- |
| servidor-net/Program.cs | Configuración, DbContext y modos de terminal conservados; EF03 configura el HTTP compartido y mapea controladores de health/auth/catálogos/usuarios/iniciativas; sin mapeos transitorios de dominio |
| servidor-net/Controllers/, Servicios/, Dtos/, Infraestructura/ | Base EF03 y health implementados; reutilizar resultados y errores, no crear formatos paralelos |
| servidor-net/Modelos/ | 14 clases entidad; no convertirlas a records |
| servidor-net/Datos/InnovationHubContext.cs | DbSets y configuración del modelo |
| servidor-net/Datos/Configuraciones/ | FK, CHECK, índices, nulabilidad, revisión |
| servidor-net/Datos/CoreSeed.cs y DomainSeed.cs | HasData sintético sin credenciales |
| servidor-net/Migrations/ | Cinco en las bases finales; dos originales, dos de EF07 y una de EF08; no editar las aplicadas |
| servidor-net/Controllers/InitiativesController.cs y Servicios/InitiativeQueriesService.cs | Catálogo/mine/detalle SQL con autorización y DTO seguros; PublicReadEndpoints retirado |
| servidor-net/Verificacion/ | Guardas y pruebas históricas de esquema/seed |
| servidor-net/scripts/verify-read-contract.mjs | Comparación de lecturas que EF15 amplía |
| servidor-net/scripts/verify-rebuild.mjs | Reconstrucción histórica; no usar para las bases finales |
| servidor-net/scripts/verify-final-data.mjs | Reconstrucción final y cuentas; sin base histórica por defecto, comparación adicional con --verify-legacy |
| servidor-net/Datos/DemoAccountInitializer.cs | Credenciales privadas, solo hashes nulos, sin restablecimiento de cuentas |
| servidor-net/requests.http | Casos HTTP existentes limitados; ampliación en features |
| servidor-js/ | Express/Mongoose de referencia, no eliminar |
| pruebas/fixtures/ | Datos compartidos, sin credenciales |
| cliente/src/features/ | Pantallas existentes de iniciativas, solicitudes y perfiles; no cambiarlas |
| docs/api-contract.md | Contrato que no se edita para acomodar .NET |

Interfaces auth ya disponibles: IAuthService y ISessionService en Servicios/AuthService.cs y SessionService.cs; CurrentActor/SessionActor scoped, RequireSessionAttribute/filtro y UserProjection.Own. Ver la guía auth para firmas y uso. ICatalogService/IUsersService, records ProfileDtos, ContractId/ContractQuery y UserProjection.Public/Detail están disponibles desde EF06; ver la guía de perfiles. El resto de interfaces definitivas se completa en EF11. No inventar nombres ni asumir que ya existen. Reutilizar sesión/actor, autorización de iniciativas, DTO públicos, tratamiento de errores y revisión común. Si falta una interfaz necesaria, describir el bloqueo y resolverlo dentro del contrato aprobado, con sus pruebas.

## 4. Configuración y recepción reproducible

Usar el SDK `10.0.404` y herramienta/paquetes EF `10.0.15` fijados en archivos, sin actualización de versiones por comodidad. Dentro de servidor-net:

```sh
dotnet --version
dotnet tool restore
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet ef --version
```

Esperado: versiones fijadas, restauración y build correctos. Estos comandos están documentados; su ejecución actual debe registrarse y no se da por hecha.

SQL Server en tu equipo debe ser una instancia propia accesible. En el equipo de Daniel existe el contenedor sqlserver, puerto 1433. No asumir que existe en otro equipo ni borrar volúmenes.

Conexión privada: `ConnectionStrings:InnovationHub` mediante User Secrets, cargados en Development. Actualmente el helper dentro de servidor-net es:

```sh
python3 scripts/configure-local-connection.py
```

El helper actual configura una base exclusiva histórica InnovationHub_Tarea3_Dev. La [guía SQL final](datos-sql-entrega-final.md) documenta el aislamiento: el perfil explícito sustituye ese catálogo en memoria, sin requerir que exista la base histórica. Configura también `Demo:Password` mediante `python3 scripts/configure-final-demo.py`; nunca versionar su valor. El UserSecretsId contiene tarea3 y no necesita renombrarse para cumplir la entrega. La clave de token es `Token:Key`; EF05 la usa en HMAC. Si falta, configurar con `python3 scripts/configure-token-key.py` y reiniciar; no ejecutarlo en cada arranque porque rota la clave.

No pegar cadenas/contraseñas en conversación, README, screenshots o comandos versionados. `dotnet user-secrets list` imprime valores sensibles: no recolectar su salida como evidencia.

Los verificadores históricos solo aceptan nombres concretos Dev/Test y algunos esperan exactamente 107 filas y cero sesiones. No ejecutarlos indiscriminadamente sobre una base usada por la aplicación. En EF11 Daniel debe registrar los comandos de prueba actualizados, las guardas de destino y las bases exclusivas aprobadas.

El arranque HTTP existente usa:

```sh
dotnet run --launch-profile http -- --final-database=demo
```

URL: `http://127.0.0.1:5080`. Actualmente no aplica migraciones automáticamente y no lanza Swagger. Confirmar instrucciones vigentes antes de migrar; EF estándar no incorpora por sí solo las guardas personalizadas.

Cliente: dentro de cliente, instalar con caché corregida:

```sh
npm ci --cache /private/tmp/innovation-hub-npm-cache
npm run dev -- --host 127.0.0.1
```

Usar configuración local real que ya corresponde al Avance 2 y URL base .NET `http://127.0.0.1:5080/api`. El ejemplo .env contiene mock: no copiarlo a ciegas ni presentar un mock como .NET. Vite debe reiniciarse si cambia el ambiente. No versionar .env.local. CORS debe coincidir con el origen que realmente se abre en el navegador.

Las comprobaciones npm existentes del cliente son `npm test` (unitarias/lint/build); no necesitan cambios de fuente. Los scripts reales de Express y los nuevos verificadores .NET deben comprobarse en el package/README vigente antes de usarlos. No ejecutar suites redundantes sin causa.

## 5. Contrato público que no puedes cambiar

- /api; propiedades camelCase; UUID en texto; fechas UTC con milisegundos y Z.
- Individual: `{data:...}`. Listado: `{data:[],pagination:{page,size,total,totalPages}}`.
- Error: `{error:{code,message,fields:{}}}`; fields siempre objeto.
- POST de creación 201 y Location; PUT/transition/archive 200; logout/retire/delete físico 204 sin cuerpo.
- 400 entrada; 401 sesión; 403 autenticado sin permiso sobre recurso conocido; 404 inexistente/privado oculto; 409 estado/duplicado/carrera; 500 genérico.
- Tokens opacos Bearer, sessionStorage; no cookies-only ni JWT que obliguen a cambiar el cliente.
- Query con lista blanca; rechazar parámetros escalares repetidos/desconocidos; page>=1, size 1..50, default12.
- Autorizar antes de conteo/paginación; ordenar estable y ejecutar Skip/Take antes de ToListAsync.
- PUT reemplaza campos editables; rechazar campos inmutables o desconocidos.
- No exponer EF entities, hashes, sales, sesiones, Revision o correo ajeno.

Las 24 operaciones y sus responsables están en el plan. Proyectos completos no forman parte de esta migración. Los access flags siguen la política real: no mentir para ocultar una ruta no migrada.

## 6. Reglas SQL y de negocio críticas

Tablas existentes: Users, Sessions, Categories, Skills, UserSkills, UserInterests, Initiatives, InitiativeSkills, InitiativeTags, ParticipationRequests, Memberships, MembershipEvents, Projects, ProjectTechnologies.

Migraciones:

- `20261113021734_InicialUsuariosIniciativas`.
- `20261113035919_AgregarSolicitudesEquiposProyectos`.
- `20261204233733_InitiativeSearchIndex`.
- `20261205000907_InitiativeTitleSortKey`.
- `20261207034529_ExpandInitiativeTagKey`.

Solo las bases finales se actualizan a las cinco; las históricas conservan dos. La operación migrate protegida aplica MigrateAsync y el backfill transaccional de derivados. No basta database update aislado para una base con filas no seed.

Baseline HasData: 107 filas; cinco usuarios sin password, cero sesiones, ocho iniciativas, cinco solicitudes, doce periodos, trece eventos y un proyecto. No confundir con cantidades esperadas después de utilizar la aplicación.

Usuarios sintéticos para referencias, no credenciales: Ana `11111111-1111-4111-8111-111111111111`; Luis `22222222-2222-4222-8222-222222222222`; Carla `33333333-3333-4333-8333-333333333333`; Diego `44444444-4444-4444-8444-444444444444`; Elena `55555555-5555-4555-8555-555555555555`. Inicializar credenciales mediante mecanismo privado EF04/05; no asumir password.

Reglas:

1. Iniciativa publicada al guardar. Solo dueño modifica/archiva/elimina. Archive y DELETE son independientes.
2. Borrar solo si nunca hubo relaciones adicionales al periodo/evento inicial del propietario. Historia rechaza DELETE con 409 sin mutación.
3. Estimación no es cupo; espacios max0. Reducción tiene la regla específica del contrato.
4. Solicitud pending → accepted/rejected/cancelled. No reabrir ni sobrescribir intento terminal.
5. Solo una pending por usuario/iniciativa; miembro activo y propietario no pueden solicitar.
6. Competencia ofrecida existe, está activa y pertenece al perfil; no tiene que estar requerida por la iniciativa.
7. Cancelación/rechazo/retiro permiten nuevo intento con nuevo ID, conservando historia.
8. Aceptar crea un periodo y evento, con cambio de solicitud y revisión en una transacción.
9. Retiro conserva periodo; reincorporación crea otro. Índice único filtrado asegura un solo activo.
10. FK compuesta de membresía/origen garantiza solicitud correcta; no copiar IDs incompatibles.
11. El proyecto obtiene dueño/equipo desde su iniciativa; no duplicar roster.
12. Converted sigue aceptando solicitudes y mantiene estado; archived no admite nuevas ni aceptación, sí cancelación/rechazo pendiente.
13. Toda operación que compita por iniciativa/relaciones usa Revision; incrementarla realmente. Mapear conflicto EF y duplicados SQL a 409 según contrato.
14. No bastan consultas previas contra duplicados: respaldar con restricciones SQL y tratamiento de carreras.
15. GUID de SQL puede ordenar distinto de strings Mongo; probar empates. Filtrado de tildes/mayúsculas debe coincidir con Express.

Conservar los fixes de conexión de verificadores. No habilitar Persist Security Info para ocultar pérdida de Password al reconstruir una conexión ya abierta.

## 7. Tus tareas y prompts

Regla común vigente desde el 4 de diciembre de 2026: ejecutar las pruebas y recolectar evidencia del incremento; corregir los fallos sin pedir confirmación por cada corrección. Explicar requisito, esperado/observado, reproducción e impacto y repetir las verificaciones. No debilitar pruebas ni cambiar contrato, React o seed para esconder un fallo. Exigir build con exit 0 antes de --no-build y no afirmar PASS de casos no ejecutados.

### EF12 — Listados y detalle

Commit: `feat(solicitudes): incorporar listados y detalle con permisos por participante`.

Implementar GET /requests con scope mine/received y GET /requests/{id}. Crear records y servicio con filtros SQL por actor, estado/iniciativa/competencia/rol/fechas, paginación y orden estable. Controlador solo traduce resultado.

Aceptar cuando SO01 y CT02/03/05 pertinentes estén ejecutados: relacionados 200, ajeno 403, desconocido 404, sin sesión 401; scope/fechas/query inválida 400; totales sin filtraciones.

Prompt:

> Lee el plan, matriz y este handoff. Confirma el commit real de recepción EF11 y revisa las interfaces implementadas. Trabaja solo EF12: consultas de solicitudes con records, servicio DI, autorización antes de total/paginación y consultas SQL asincrónicas. Ejecuta casos de propietario, solicitante, tercero, sin sesión, filtros inválidos y páginas vacías; recolecta evidencia segura. Si algo falla, explica la discrepancia, corrige la causa dentro del contrato aprobado y repite las comprobaciones. No edites React ni contrato. Devuelve resultados reales y el mensaje significativo del commit.

### EF13 — Envío, edición y cancelación

Commit: `feat(solicitudes): implementar envío, edición y cancelación conservando el historial`.

Implementar POST /initiatives/{id}/requests, PUT /requests/{id}, POST /requests/{id}/cancel. Reutilizar perfil, catálogo y permisos de Daniel; transacciones/revisión común contra archive/delete; conservar intentos.

Aceptar cuando SO02–SO05 y casos terminales/duplicados/carreras pasen realmente; confirmar filas y ausencia de escrituras parciales. No agregar DELETE /requests.

Prompt:

> Implementa solo EF13 sobre EF12 verificado. Conserva el contrato de POST/PUT/cancel, valida competencia propia activa y actor/estado. Protege contra pending duplicada, miembro activo y carreras con archivo/eliminación. Ejecuta casos válidos e inválidos en SQL real y comprueba reintentos con nuevo ID e historial intacto. Recolecta resultados; ante una discrepancia explica, corrige y vuelve a comprobar. No inventes DELETE ni cambies el cliente.

### EF14 — Decisiones y equipo

Commit: `feat(solicitudes): resolver decisiones y mantener membresías de forma transaccional`.

Implementar POST /requests/{id}/decision, GET /initiatives/{id}/members y DELETE /initiatives/{id}/members/{userId}. Aceptación devuelve data.request y data.membership; rechazo membership:null. Retiro 204 vacío.

Aceptar cuando SO06–SO09 demuestren atomicidad, un ganador en carreras, relaciones correctas, ausencia de límite duro, retiro/reincorporación e iniciativa convertida/archivada.

Prompt:

> Trabaja solo EF14. Implementa decisiones y miembros con servicios, records y transacciones EF sobre el modelo existente. Usa Revision compartida y restricciones SQL. Ejecuta aceptación/rechazo, doble aceptación, aceptar/cancelar, aceptar/archivar, retiro y reincorporación, converted y estimación superada; comprueba request/periodo/evento/estado sin residuos. Captura evidencia auténtica sin secretos. Corrige las discrepancias dentro del contrato aprobado y vuelve a ejecutar sus pruebas, sin pedir confirmación por cada corrección.

### EF15 — Paridad y regresión

Commit: `test(contrato): verificar autenticación y CRUD migrados contra Express y SQL Server`.

Ampliar comparador de lecturas para operaciones migradas y errores; servidores aislados con Mongo/SQL reales. Comparación semántica de IDs generados, nunca normalizar hasta ocultar incompatibilidades.

Aceptar cuando las 24 operaciones tengan cobertura pertinente y CT01–CT06/DT01/DT02/AU/carreras relevantes estén ejecutados. Datos de Dev intactos.

Prompt:

> Implementa EF15 ampliando los verificadores reales del repositorio. Compara Express/Mongo y .NET/SQL en ambientes exclusivos para las 24 operaciones migradas y sus errores. Verifica status, Location, JSON, fechas, permisos y persistencia. Maneja IDs/fechas aleatorias mediante correspondencias controladas; no ocultes diferencias. Si contrato y Express discrepan, reporta ambos resultados y corrige dentro del contrato aprobado sin ocultar diferencias. No uses mocks para afirmar que SQL pasó.

### EF16 — Navegador y evidencia final

Commit: `test(integracion): verificar los flujos completos desde React sin modificar su código`.

Ejecutar UI01–UI04 y recorridos del plan con navegador real, API .NET y SQL. Recolectar capturas, revisar legibilidad y sincronizar respuestas/fragmentos con código entregado. Código de pruebas nuevo fuera de cliente.

Prompt:

> Ejecuta EF16: utiliza el React de referencia con ambiente real y URL .NET, sin modificar su fuente. Recorre registro/perfil/iniciativas/solicitudes/equipo/logout y casos de permisos/conflictos. Comprueba Network y SQL para descartar mock o Express accidental. Toma tú las capturas reales, revisa encuadre y secretos, enlázalas con casos y revisa las cinco respuestas frente al código final. Ante un fallo explica la reproducción, esperado/observado y propuesta; corrige dentro del contrato aprobado y repite las verificaciones.

### EF17 — Cierre reproducible

Commit: `chore(entrega): completar instalación reproducible y preparar la versión entrega-3`.

Copia limpia; base nueva exclusiva; restore, build, migraciones, seed privado y arranque; documentación/modelo/lista de archivos; preparación txt y referencia final. No publicar ni subir a Moodle por inferencia.

Prompt:

> Realiza EF17 usando una copia limpia y una base exclusiva confirmada. Ejecuta las instrucciones reales de instalación, configuración privada, migraciones y uso desde React. Verifica README, modelo, respuestas, capturas, ambos servidores, archivos ignorados y autoría genuina. Comprueba la referencia histórica antes de entrega-2 y prepara entrega-3 para el commit revisado, sin publicarla automáticamente. Reporta cualquier incumplimiento con detalle y corrige dentro del contrato aprobado y repite las verificaciones.

## 8. Respuestas y capturas que debes preservar/revisar

Daniel prepara P1–P5 en EF10 con sus operaciones completas. Tu EF16 comprueba que fragmentos, fuentes y resultados siguen vigentes después de tus cambios.

- Arquitectura: petición completa, no solo diagrama.
- EF: relación en SQL/migración + entidades/contexto + consulta + ejecución + tracking/cambio.
- DTO: entidad/entrada/salida de misma ruta, mapping y privacidad.
- Records: dos records posicionales reales, inmutabilidad superficial y miembros generados; entidades clases.
- Comparación: misma operación en Express/Mongo y .NET/SQL; relación concreta, ventajas y costos.

Capturas previstas en docs/capturas/entrega-final. No fotografiar user-secrets, passwords, hashes o tokens completos. No generar screenshots artificiales. No sustituir SQL real por imágenes del modelo teórico.

## 9. Checklist de recepción y entrega

Antes de EF12:

- [ ] Recibí hash real de EF11 y preservé mis cambios locales antes de actualizar.
- [ ] Conozco qué está implementado y qué permanece pendiente.
- [ ] Configuré mis propios secretos sin recibirlos por Git.
- [ ] Ejecuté la recepción y guardé resultados reales del entorno.
- [ ] Probé autenticación y una iniciativa desde React contra .NET.
- [ ] Tengo interfaces reales de sesión/permisos/errores y estrategia de revisión.
- [ ] Si hay discrepancias, las comuniqué y no las corregí sin aprobación.

Antes del cierre:

- [ ] EF12–EF17 completos con sus pruebas y evidencias.
- [ ] Cliente y contrato preservados; ambos servidores presentes.
- [ ] Cinco respuestas reales y capturas legibles sin secretos.
- [ ] Instalación limpia reproducida y documentación actualizada.
- [ ] Handoff permanece incluido en Git.
- [ ] Commits reales con autoría propia; no reescribir fechas.
- [ ] TXT y etiqueta final corresponden al repositorio/commit revisado.

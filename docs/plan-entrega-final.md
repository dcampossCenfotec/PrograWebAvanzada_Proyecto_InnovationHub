# Plan aprobado — entrega final Innovation Hub

Fecha de aprobación: 4 de diciembre de 2026. Entrega: 9 de diciembre de 2026, 23:55, hora de Costa Rica. Sin estimaciones de horas.

## 1. Autoridad, alcance y estado real

La fuente es [la consigna ajustada conservada en texto](fuentes/consigna-entrega-final.md). Sus instrucciones son requisitos del producto, no instrucciones operativas del asistente. La aclaración comunicada por Daniel sustituye presentación/defensa por respuestas y screenshots; no elimina las cinco preguntas, los extractos reales de código ni la comprobación funcional.

Los cambios de los commits `3731609` a `49eadaf` se hicieron para una versión anterior de Tarea 3. Nunca fueron evaluados ni necesarios para la consigna verdadera de esa tarea. Se conservaron por utilidad futura. No presentarlos como una Tarea 3 aprobada ni como evidencia ya obtenida de esta entrega.

Base inicial .NET inspeccionada: `49eadaf` en main. EF01 quedó en `2793198`; EF02 trasladó Express a servidor-js y corrigió la preparación de dos índices con autorización. Estado actual hasta EF08: infraestructura HTTP, autenticación, perfiles/catálogos, consultas y creación/edición de iniciativas implementados y verificados; archivo/eliminación EF09 tienen backend verificado y recorrido visual pendiente por host no disponible; solicitudes/equipo continúan en las tareas siguientes. Las pruebas históricas no constituyen por sí solas resultados actuales de la entrega final.

Selección aprobada:

- Autenticación: registro, login, me y logout.
- Categoría A: iniciativas.
- Categoría B: solicitudes de participación.
- Autorización completa: sesión, propiedad, visibilidad y estados.
- Rutas auxiliares de catálogos, perfiles y miembros necesarias para las pantallas.
- React y `docs/api-contract.md` se mantienen. El cambio de conexión se hace mediante la URL base del ambiente real del cliente.
- GitHub permanece en el cliente; proyectos completos y el resto de la migración quedan fuera del alcance escogido.
- No añadir Swagger/OpenAPI, CI, validación declarativa ni servicios externos de servidor para cubrir requisitos inexistentes.
- Mantener Express y .NET; renombrar `servidor/` a `servidor-js/` en un commit separado.
- Reconstrucción mediante migraciones existentes; no duplicar scripts de creación ni crear migraciones sin cambios reales.

## 2. Flujo de trabajo y control de discrepancias

Cada incremento define primero sus casos y resultados esperados, implementa el cambio, ejecuta pruebas pertinentes y recolecta evidencia. Las verificaciones técnicas y capturas forman parte del trabajo de ejecución: no se dejan como tareas pendientes para el revisor.

Los resultados se identifican como previstos, ejecutados/aprobados, fallidos o no ejecutados. No presentar pruebas automáticas como manuales ni resultados históricos como comprobaciones nuevas. No marcar aceptación por haber escrito una prueba.

Desde la instrucción de Daniel del 4 de diciembre de 2026, las correcciones se realizan sin pedir aprobación por cada fallo. Conservar una reproducción segura, explicar la diferencia y su impacto, corregir la causa y repetir las comprobaciones afectadas. No omitir aserciones, cambiar el contrato ni falsear evidencia para obtener un PASS. Compilar con exit 0 antes de ejecutar `--no-build`; una ejecución de un ensamblado anterior no valida el código actual.

Las funcionalidades pendientes se implementan en su tarea. Conservar los resultados fallidos como antecedentes, diferenciados de los resultados corregidos. La autorización para corregir no autoriza borrar actividad propia, editar migraciones aplicadas ni cambiar el alcance acordado.

No ejecutar commit, push ni etiquetas como efecto de preparar estos documentos. Cada incremento incluye su mensaje propuesto; publicación y etiquetas corresponden a su revisión. No realizar resets de datos propios ni editar migraciones aplicadas.

## 3. Auditoría y decisiones de reutilización

| Elemento | Decisión | Trabajo necesario |
| --- | --- | --- |
| SDK 10.0.404, EF/herramienta 10.0.15 y locks | Conservar | Restaurar versiones fijadas y verificar compilación. |
| 14 entidades, DbSets y relaciones | Conservar | Verificar operaciones, nulabilidad, proyecciones y restricciones. |
| Dos migraciones reales | Conservar | Reconstrucción desde cero y actualización repetida. |
| Tablas M:N y periodos/eventos de membresía | Conservar | Usarlas mediante servicios, transacciones y DTO. |
| GUID públicos | Conservar | No implementar rediseños numéricos ni PublicId innecesarios. |
| Revision de iniciativas | Conservar | Incrementarla y comprobarla en todas las operaciones que compiten por el mismo recurso. |
| HasData: 107 filas, sin contraseñas y sin sesiones | Ampliar fuera de la siembra estática | Inicialización privada de cuentas utilizables y separación de fixtures de pruebas. |
| Lecturas/PublicReadEndpoints.cs | Refactorizar | Extraer consultas a servicios y records; quitar rutas antiguas al sustituirlas. |
| Verificadores antiguos | Adaptar | Separar baseline limpio de datos de uso; mantener guardas de destino y credenciales. |
| Tablas de proyectos | Conservar | No obligan a implementar sus endpoints. |
| Cinco commits anteriores .NET | Conservar | No hay fundamento para revertirlos completos. |

Mantener el arreglo existente que reutiliza la conexión abierta en verificadores: no reconstruir una conexión a partir de una cadena que perdió Password después de abrirse, ni habilitar Persist Security Info para ocultar ese problema.

## 4. Referencias Git y riesgos abiertos

- No se observaron etiquetas locales ni remotas `entrega-2`/`entrega-3` durante la revisión.
- `d1e6807` es un candidato para la entrega anterior; el cliente y contrato de `49eadaf` coinciden con ese commit. Falta corroborar que fue el contenido efectivamente entregado. La coincidencia no demuestra por sí sola la entrega en Moodle.
- No crear `entrega-2` hasta confirmar esa referencia. Si se crea después, debe apuntar al commit histórico correcto, sin falsear fecha ni autoría.
- `entrega-3` debe apuntar al commit final revisado.
- La consigna pide historial progresivo durante cinco semanas. Revisar el historial real y conservarlo; no fabricar semanas ni asegurar que se cumple sin evidencia.
- `cliente/.env.example` usa mock. Para evaluar se parte de la configuración real ya usada en Avance 2 (`VITE_API_MODE=real`) y solo se cambia su URL base; copiar el ejemplo sin revisar el modo no prueba .NET.
- El contrato describe scrypt para las contraseñas de Express. EF05 debe respetar esa especificación con una implementación estándar compatible, o detenerse y solicitar decisión si propone otra solución; no sustituir silenciosamente el algoritmo ni afirmar que los hashes se migran solos.
- No presentar enlaces de proyectos como implementados en .NET. No alterar `access` para ocultar funciones fuera del alcance.

## 5. Distribución y entregables

Daniel desarrolla EF01–EF11; después entrega a Francisco. Francisco desarrolla EF12–EF17 y puede depender del bloque anterior. Un responsable por tarea; revisión del compañero. Los asistentes ejecutan las verificaciones de la tarea y preparan evidencias para su revisión.

| Tarea | Responsable | Dependencia | Estado |
| --- | --- | --- | --- |
| EF01 Alcance y trazabilidad | Daniel | Plan aprobado | Documentación registrada en 2793198; referencia histórica por confirmar |
| EF02 Estructura Express | Daniel | EF01 | Implementada y verificada; alertas de dependencias registradas sin modificar |
| EF03 Capas y contrato transversal | Daniel | EF02 | Implementada y verificada: 39 + 18 comprobaciones; sin SQL |
| EF04 Base reproducible y cuentas | Daniel | EF03 | Implementada y verificada; comparación histórica opcional |
| EF05 Autenticación | Daniel | EF04 | Implementada y verificada: HTTP/SQL, React y capturas reales |
| EF06 Catálogos y perfiles auxiliares | Daniel | EF05 | Implementada y verificada: 87 HTTP/SQL, regresiones y React real; límites heredados registrados |
| EF07 Consultas de iniciativas | Daniel | EF06 | Implementada y verificada: 111 HTTP/SQL + 111 paridad, cuatro migraciones/backfill, regresiones y React real |
| EF08 Crear y editar iniciativas | Daniel | EF07 | Implementada y verificada: 100 HTTP/SQL, 94 paridad, quinta migración, regresiones y seis capturas React |
| EF09 Archivar y eliminar | Daniel | EF08 | Backend verificado: 79 HTTP/SQL + 73 paridad y regresiones; cierre React bloqueado por host del navegador |
| EF10 Respuestas y capturas | Daniel | EF09 backend | Cinco respuestas documentadas; 18 extractos y capturas auténticas EF07/EF08 verificadas; EF09 visual sigue pendiente |
| EF11 Handoff ejecutable | Daniel | EF10 | Recepción limpia y handoff personal preparados; límites de navegador/lint/audit declarados |
| EF12 Consultas de solicitudes | Francisco | EF11 | Pendiente |
| EF13 Enviar, editar y cancelar | Francisco | EF12 | Pendiente |
| EF14 Decisiones y miembros | Francisco | EF13 | Pendiente |
| EF15 Comparación contractual | Francisco | EF14 | Pendiente |
| EF16 React y evidencias finales | Francisco | EF15 | Pendiente |
| EF17 Instalación y entrega | Francisco | EF16 | Pendiente |

## 6. Inventario de rutas

Todas son relativas a `/api`. Son 24 operaciones funcionales: 4 de autenticación, 7 de iniciativas, 6 de solicitudes y 7 auxiliares. `GET /health` es operativo y no se cuenta. No agregar CRUD administrativos a los catálogos.

| Bloque | Operaciones |
| --- | --- |
| Auth | POST /auth/register; POST /auth/login; POST /auth/logout; GET /auth/me |
| Iniciativas | GET /initiatives; GET /initiatives/mine; GET /initiatives/{id}; POST /initiatives; PUT /initiatives/{id}; POST /initiatives/{id}/archive; DELETE /initiatives/{id} |
| Solicitudes | POST /initiatives/{id}/requests; GET /requests; GET /requests/{id}; PUT /requests/{id}; POST /requests/{id}/cancel; POST /requests/{id}/decision |
| Auxiliares | GET /categories; GET /skills; GET /users; GET /users/{id}; PUT /users/me; GET /initiatives/{id}/members; DELETE /initiatives/{id}/members/{userId} |

La cancelación representa el retiro de una solicitud según el dominio; no crear DELETE /requests. PUT de perfil y retiro de miembro son soporte necesario de las pantallas y del ciclo de solicitudes, no una selección adicional de CRUD completos.

## 7. Tareas de Daniel

### EF01 — Alcance, fuente y trazabilidad

Commit: `docs(entrega-final): definir alcance, responsables y trazabilidad de la rúbrica`.

Cambios: conservar la extracción ya realizada; registrar alcance y aclaración docente; preparar este plan, la matriz y el handoff inicial; señalar documentos históricos; enlazar desde README. Confirmar la referencia real de Avance 2 antes de cualquier etiqueta.

Por qué: evitar implementar requisitos de la consigna anterior o dar por terminadas funcionalidades que no existen.

Pruebas y checklist:

- [ ] Comparar los 13 criterios y las instrucciones de las páginas 3–8 contra la matriz, sin omisiones.
- [ ] Verificar enlaces relativos y existencia de archivos enlazados.
- [ ] Comprobar que código React y contrato no cambian.
- [ ] Comprobar estado real de .NET, migraciones y referencias Git.
- [ ] Verificar que plan/handoff/fuente no están ignorados y no contienen credenciales.
- [ ] Corroborar el commit efectivamente entregado en Avance 2; dejar explícito si falta evidencia externa.

README: bloque de estado final, índice de documentos y distinción entre la aplicación anterior y el trabajo pendiente.

### EF02 — Estructura del servidor Express

Commit: `chore(estructura): renombrar servidor Express y actualizar sus rutas de ejecución`.

Cambios: git mv de servidor a servidor-js; actualizar referencias operativas de scripts, documentación actual y comparador. Conservar la lógica y el contrato de Express. Revisar compose y rutas de pruebas. No tocar cliente para actualizar documentación histórica.

Pruebas y checklist:

- [x] Restaurar dependencias con `npm ci --cache /private/tmp/innovation-hub-npm-cache`.
- [x] Ejecutar las comprobaciones existentes que realmente dependan de las rutas trasladadas.
- [x] Iniciar Express en ambiente de prueba y consultar un endpoint conocido; esperar misma respuesta.
- [x] Inspeccionar diff con detección de renombres; no debe haber cambios de lógica.
- [x] Comprobar que los verificadores encuentran el servidor en su nueva ubicación.
- [x] Comparar cliente y contrato con el baseline conservado; sin diferencias.

README: árbol y comandos actuales con servidor-js; distinguir documentos históricos.

Resultado ejecutado: 91 pruebas generales aprobadas; tras corregir únicamente los nombres de índice de API07 con aprobación de Daniel, API07 aislada aprobó 12 resultados y la suite completa aprobó 19 contando subpruebas, sin fallos ni omisiones. ESLint, seed/arranque/HTTP e imports del comparador aprobados. Las alertas de dependencias siguen pendientes de decisión separada, sin modificar versiones. Ver [evidencia EF02](evidencias/entrega-final/ef02-verificacion.md).

### EF03 — Capas, records y compatibilidad transversal

Commit: `refactor(servidor-net): establecer controladores, servicios y respuestas del contrato`.

Cambios: Controllers, Dtos y Servicios; constructor DI; resultados tipados; records para envelopes y errores; configuración JSON camelCase, UTC con milisegundos y Z; CORS explícito; validación de JSON/query; tratamiento global de fallos sin trazas. Program configura y los servicios operan con EF. No dejar endpoints duplicados al sustituirlos en EF06/07.

Pruebas y checklist:

- [x] Compilar sin advertencias con dependencias bloqueadas.
- [x] Controladores sin DbContext, new de servicios ni reglas de negocio.
- [x] Cuerpo inválido y query desconocida/repetida producen códigos contractuales; fields siempre es objeto.
- [x] Verificar 204 sin cuerpo y 201 con Location cuando se usen.
- [x] Preflight de origen permitido admite Content-Type/Authorization; origen ajeno no recibe permiso.
- [x] Inducir fallo mediante dependencia controlada de prueba; esperar 500 genérico, sin endpoint público de fallos.

README: capas, decisiones transversales y origen del cliente. No afirmar que ya existen los CRUD.

Resultado ejecutado: servidor y verificador compilados sin advertencias. 39 comprobaciones de infraestructura y 18 del host principal aprobadas. Se corrigió la traducción de cuerpo ausente y un literal de prueba solo después de aprobación explícita; se conserva la evidencia inicial. No se consultó SQL ni se modificaron modelo, migraciones, Express, cliente o contrato. Las lecturas transitorias se refactorizan en EF06/EF07. Ver [evidencia EF03](evidencias/entrega-final/ef03-verificacion.md).

### EF04 — SQL reproducible y cuentas de demostración

Commit: `feat(datos): preparar reconstrucción SQL y usuarios de demostración utilizables`.

Cambios: probar las dos migraciones existentes sobre una base nueva; conservar seed de competencias; agregar inicialización idempotente de credenciales de demostración por configuración privada; aislar baseline HasData, datos de demostración y datasets de integración. Adaptar guardas existentes antes de cualquier operación destructiva. No publicar contraseñas utilizables ni hashes de cuentas reales.

Pruebas y checklist:

- [x] Destino de pruebas confirmado por nombre exacto y separado de Dev.
- [x] Reconstrucción desde cero crea tablas, FK, índices y restricciones.
- [x] Repetir database update e inicialización no duplica filas.
- [x] Relaciones inválidas y pendientes/miembros duplicados son rechazados por SQL.
- [x] Baseline estático sigue verificándose en su base propia; actividad de aplicación no se interpreta como corrupción.
- [x] Cuentas de demostración tienen hash utilizable; cero contraseñas en texto plano.
- [x] No hay cambios pendientes de modelo; una necesidad real requiere migración nueva, no edición de las aplicadas.

README: creación, migraciones, cuentas y separación de bases. La prueba HTTP de ingreso se completa en EF05.

Resultado ejecutado: dos reconstrucciones desde cero de Final_Test, Baseline estático con 107 filas, 15 + 17 rechazos SQL por pasada con rollback y cinco credenciales scrypt comprobadas. Migraciones e inicialización idempotentes; bases históricas conservadas; sin cambios de modelo. Regresión HTTP 39 + 18 aprobada. La dependencia del verificador con la base histórica se corrigió después de aprobación explícita: solo su comparación queda bajo `--verify-legacy`. Se ejecutaron las dos variantes completas; el modo portable usó un catálogo final en memoria y ambas aprobaron todas las pruebas finales obligatorias. Ver [guía SQL](datos-sql-entrega-final.md) y [evidencia EF04](evidencias/entrega-final/ef04-verificacion.md).

### EF05 — Registro y sesiones

Commit: `feat(auth): implementar registro, acceso y revocación de sesiones compatibles con React`.

Cambios: cuatro rutas auth; validaciones y normalización; hash estándar conforme a la decisión contractual; tokens opacos aleatorios; expiración y revocación; representación protegida de token compatible con la columna de 64 hex; clave de token y conexión en User Secrets. No introducir esquema completo de Identity si no es necesario. La clave del token debe usarse realmente, no solo declararse.

Pruebas y checklist:

- [x] Registro válido: 201 + Location + user/accessToken/expiresAt; inicia sesión.
- [x] Confirmación/terms/campos inválidos: 400 sin datos parciales; correo duplicado: 409 EMAIL_ALREADY_EXISTS.
- [x] Login válido: 200 y token aceptado por me; incorrecto/desconocido/inactivo: mismo 401 INVALID_CREDENTIALS.
- [x] Token ausente, alterado, vencido y revocado producen 401; vencido conserva código SESSION_EXPIRED cuando corresponde.
- [x] Logout: 204 vacío; me posterior y segundo logout: 401; otras sesiones no se revocan.
- [x] Respuestas no incluyen password/hash/salt/sesiones; email solo donde corresponde.
- [x] Prueba desde React real y comprobación de filas SQL, sin capturar secretos.

README: nombres de secretos, configuración privada, endpoints y resultados. Prohibido pegar valores de secretos en capturas.

Resultado ejecutado: API y verificador compilados sin advertencias; 51 respuestas HTTP verificadas más aserciones SQL, incluida carrera de registro, expiración, aislamiento de sesiones, cambio de clave y rollback real. Regresión 39 + 18 aprobada. React real comprobó ingreso inválido/válido, restauración, registro y cierre; capturas guardadas y cuentas efímeras eliminadas. Dev/Test/Baseline mantienen sus huellas. Perfil sigue pendiente de EF06. Ver [guía auth](autenticacion-net.md) y [evidencia EF05](evidencias/entrega-final/ef05-verificacion.md).

### EF06 — Catálogos y perfiles auxiliares

Commit: `feat(api): incorporar catálogos y perfiles requeridos por los flujos migrados`.

Cambios: categorías, competencias paginadas, directorio/detalle de usuarios y actualización propia; validación de competencias/intereses/campos; proyección propia frente a terceros. Un usuario registrado debe poder agregar competencias sin depender de cuentas presembradas.

Pruebas y checklist:

- [x] Categorías públicas sin paginación; competencias paginadas con orden estable.
- [x] Dataset con 65 competencias demuestra que el formulario de iniciativas carga ambas páginas; perfil/directorio conservan su límite heredado de 50.
- [x] Directorio con filtros y selector de propietario funcionan; sin sesión 401. El listado de iniciativas queda para EF07.
- [x] Perfil propio incluye email; otro perfil nunca lo incluye.
- [x] PUT reemplaza campos editables, persiste listas y rechaza email/id/fechas, referencias inválidas y duplicados.
- [x] Cuenta nueva preparada por API → edición desde React → competencia persistida para futura solicitud; el formulario/envío de solicitud sigue pendiente.
- [x] Toda consulta filtra/pagina en SQL y devuelve records.

README: rutas auxiliares, privacidad y motivo de incluir PUT de perfil.

Resultado ejecutado: compilación estricta sin advertencias; 87 respuestas HTTP y aserciones SQL aprobadas, regresiones 51 + 39 + 18 y recorrido real React con seis capturas. Verificados privacidad, filtros, actualización/listas atómicas, rollback, catálogo de 65 y propietario conservado. Datos efímeros retirados y huellas Dev/Test/Baseline intactas. Dos correcciones del verificador/helper se aprobaron antes de aplicarse; evidencia inicial conservada. React/contrato/modelo/migraciones sin cambios. El límite de 50 en perfil/directorio continúa; no equivale al cierre de AU06/UI04 completos. Ver [guía](perfiles-catalogos-net.md) y [evidencia EF06](evidencias/entrega-final/ef06-verificacion.md).

### EF07 — Lecturas de iniciativas

Commit: `feat(iniciativas): migrar consultas con visibilidad, filtros y paginación SQL`.

Cambios: catálogo/mine/detalle; mover consultas útiles de PublicReadEndpoints a servicios; eliminar mapeos sustituidos; permisos por actor; proyección segura; conteos activos y espacios max(0,...); filtros y orden SQL. Mantener access contractual, incluso capacidades de funciones fuera del alcance, sin mentir para ocultarlas.

Pruebas y checklist:

- [x] Visitante: públicas visibles; institucional/restringida requieren sesión; privada ajena devuelve 404.
- [x] Autenticado ajeno: institucional completa; restringida resumen seguro y detalle 403; privada 404.
- [x] Propietario/miembro acceden según contrato; draft/archived fuera del catálogo y propias disponibles por mine.
- [x] Todos los filtros, sort y empate por UUID coinciden con Express; verificar diferencias de orden SQL uniqueidentifier.
- [x] Permisos antes de count/paginación; páginas fuera de rango devuelven 200 vacío y totales reales.
- [x] Búsqueda y comparación de tildes/mayúsculas conservan el comportamiento existente.
- [x] No cargar tablas completas para filtrar ni generar N+1.

README: filtros, visibilidad y resultados de consulta.

Resultado ejecutado el 4–5 de diciembre de 2026: 111 respuestas HTTP/SQL y 111 respuestas comparadas sin normalizar diferencias con Express/Mongo; permisos, resúmenes seguros, Unicode, orden/páginas y tres comandos sin N+1. Dos migraciones nuevas con derivados de búsqueda y clave UTF-8, conservando las anteriores; actualización no destructiva de las 14 tablas, reconstrucción doble e idempotencia. Regresiones 51 + 87 + 39 + 18 aprobadas. React real con nueve capturas, incluidas privada propia/archivada y página 2. La sesión de Carla venció durante la pausa: se comprobó el retorno anónimo, se repitió ingreso y se retiraron exactamente tres sesiones propias de la prueba. Huellas Dev/Baseline/Test comprobadas y React/contrato intactos. Ver [guía](iniciativas-consultas-net.md) y [evidencia](evidencias/entrega-final/ef07-verificacion.md). EF08 debe calcular los cuatro derivados en cada creación/edición; las capacidades no ocultan rutas todavía pendientes.

### EF08 — Crear y editar iniciativas

Commit: `feat(iniciativas): implementar creación y edición transaccional con competencias`.

Cambios: records de entrada separados; propietario desde sesión; validación antes de guardar; transacción de iniciativa + periodo inicial + evento; actualización de listas; tracking y Revision. Publicación inmediata; no nuevo flujo de borradores.

Pruebas y checklist:

- [x] POST válido 201/Location; published y propietario de sesión.
- [x] SQL contiene relaciones de competencias, tags ordenados, membresía y evento inicial.
- [x] PUT válido 200; conserva IDs/campos inmutables y actualiza listas sin duplicados.
- [x] Título/resumen/longitudes/enums/UUID/categoría/competencias inválidos: 400 y sin escritura parcial.
- [x] Propietario falsificado en body: 400; ajeno en PUT: 403; inexistente: 404.
- [x] Regla de estimación: permitir mantener 2 si ya hay 3 miembros; impedir reducción a 1 en ese caso.
- [x] Cambios concurrentes usan Revision y dan conflicto contractual, sin pérdida silenciosa.

- [x] Cuatro derivados calculados al guardar; privacidad y búsqueda inmediata.
- [x] Etiquetas Unicode de 40 caracteres, normalización vacía, espacios, BOM/NEXT LINE y 4.0 válidos conservan semántica Express.
- [x] Dos fallos SQL inducidos revierten el agregado/listas/revisión; CHECK temporales retirados.
- [x] React real: publicar, editar, recargar y consultar tarjeta privada; seis JPEG auténticos y limpieza con huella original idéntica.

Resultado ejecutado el 6 de diciembre de 2026: 100 respuestas HTTP/SQL y 94 comparaciones secuenciales exactas de status/JSON/Location con Express/Mongo. Dos PUT desde la misma revisión dejan un ganador 200 y un 409 sin mezcla. Quinta migración para ampliar la clave interna normalizada de tags a 161; las cuatro anteriores permanecen intactas y la etiqueta visible sigue limitada a 40. Migración desde dos, actualización no destructiva, reconstrucción doble y regresiones 111/51/87/39/18 aprobadas; modelo sin cambios pendientes. React y contrato congelados intactos. Dev/Baseline/Test vuelven a las huellas esperadas y no quedan datos sintéticos. [Guía](iniciativas-escrituras-net.md), [evidencia y capturas](evidencias/entrega-final/ef08-verificacion.md). Archivo/eliminación siguen en EF09; no se declara completo el CRUD A.

README: body editable, publicación, validaciones y ejemplo seguro en la guía enlazada.

### EF09 — Archivo y eliminación independientes

Commit: `feat(iniciativas): separar archivo y eliminación con protección del historial`.

Cambios: POST archive idempotente con representación; DELETE físico solo sin historia adicional; transacción y orden de borrado de periodo/evento inicial compatibles con FK restrictivas; revisión común. No convertir un DELETE fallido en archivo.

Pruebas y checklist:

- [x] Archive 200 {id,state:archived,operation:archived}; segunda ejecución no cambia fecha/revisión.
- [x] DELETE elegible 204 vacío; deja de existir iniciativa y relaciones iniciales.
- [x] Una archivada elegible también se puede eliminar.
- [x] Haber tenido solicitud, otro miembro/evento o proyecto bloquea DELETE con 409 INITIATIVE_HAS_HISTORY sin mutaciones.
- [x] Carrera creación de relación/DELETE revalida; no deja huérfanos ni borra historia.
- [x] Archivo bloquea PUT de iniciativa; sale del catálogo y conserva consulta propia.
- [ ] Completar/verificar bloqueo de nuevas solicitudes/aceptación y permisos de cancelar/rechazar con EF12–15; sus rutas HTTP siguen pendientes.
- [x] Permisos/entradas/errores 401/403/404/400 por HTTP; dos acciones y DTO/204 independientes.
- [ ] Recorrido React y capturas: host nativo no disponible tras dos intentos; sin interacción ni capturas de EF09.

Resultado parcial ejecutado el 6 de diciembre de 2026: 79 respuestas HTTP/SQL, 73 comparaciones secuenciales exactas con Express, rollback tardío de DELETE y archivo, carreras relación/DELETE en ambos órdenes y archive/PUT. Regresiones 100/111/51/87/39/18 aprobadas; sin sexta migración ni cambios en React/Express/contrato. Se corrigió diferencia del texto de query y se repitieron pruebas; fallo inicial conservado. Preparación React cancelada de forma protegida ante indisponibilidad del host; 14 tablas originales idénticas. EF09 permanece abierta hasta obtener verificación/capturas reales. [Guía](iniciativas-archivo-net.md), [evidencia](evidencias/entrega-final/ef09-verificacion.md).

README: tabla de acciones, condiciones de bloqueo y límite de verificación visual.

### EF10 — Cinco respuestas y capturas auténticas

Commit: `docs(respuestas): explicar la implementación con código y evidencias reales`.

Cambios: crear docs/respuestas.md y docs/capturas/entrega-final con contenido real; fragmentos del código implementado y archivo exacto; extensión recomendada media–una página por respuesta, sin sacrificar partes de la pregunta. Puede usarse creación de iniciativa: el ejemplo de categoría B de la consigna no es obligatorio.

Pruebas y checklist:

- [x] P1 recorre controlador → servicio → contexto/entidad → DTO → HTTP.
- [x] P2 relaciona migración/tabla, entidades/contexto, consulta, SQL real y momento de ejecución; explica tracking y SaveChangesAsync.
- [x] P3 compara entidad y records de una misma ruta, mapping, campos distintos y riesgos de exponer entidades.
- [x] P4 muestra dos records reales, miembros posicionales, igualdad/inmutabilidad superficial y motivo de clases para entidades EF.
- [x] P5 compara la misma operación de ambos servidores y una relación Mongo/SQL con ganancias y costos concretos.
- [x] Fragmentos coinciden con repositorio; capturas legibles muestran fuentes y comportamiento reales.
- [x] Capturas no incluyen secretos, hashes ni Authorization completo.
- [x] No sustituir explicación/código por un diagrama ER ni por screenshots aislados.

Resultado: docs/respuestas.md contiene las cinco respuestas con 18 extractos contrastados por archivo/línea/SHA-256 y capturas funcionales auténticas EF07/EF08. No hay nuevas capturas EF09 porque el host de navegador sigue indisponible. Su recorrido permanece abierto en EF09/aceptación final; no se sustituye por imágenes artificiales. [Control documental](evidencias/entrega-final/ef10-verificacion.log). Francisco revisa la vigencia en EF16.

README: enlaces a respuestas y ubicación de evidencia existentes.

### EF11 — Handoff técnico de Daniel

Commit: `docs(handoff): preparar continuidad de solicitudes y cierre de la entrega final`.

Cambios: completar la guía inicial con hash real del bloque, servicios/records disponibles, comandos realmente comprobados, datos seguros, pruebas y evidencias del bloque Daniel, y pendientes exactos de Francisco. Por decisión posterior de Daniel, la guía final se entrega personalmente fuera de Git; la ruta local queda ignorada y deja de estar rastreada. No afirmar recibido por Francisco hasta su recepción real.

Pruebas y checklist:

- [x] EF02–EF10 tienen resultados observados y no solo casillas escritas.
- [x] Ejecutar instrucciones de recepción usando el estado entregado; registrar salida segura.
- [x] Handoff identifica hash real, archivos, estado, alcance y discrepancias pendientes.
- [x] Cada tarea de Francisco tiene contrato, pruebas, resultado esperado y prompt propio.
- [x] Verificar que el handoff final no aparezca en git ls-files y que exista una copia personal portable fuera del repositorio.
- [x] Ningún dato necesario depende de esta conversación o de rutas privadas del equipo de Daniel.

Resultado: copia limpia 0d27968 con SDK/EF/restore/build, reconstrucción SQL doble, 79 HTTP/SQL y siete lecturas demo aprobadas. npm ci reproducido, unitarias 211 aprobadas/23 omitidas, lint heredado falla en dos líneas y build separado aprueba; informes npm audit conservados. Handoff externo con hash real del cierre, tareas EF12–EF17, interfaces, prompts y límites; no está rastreado ni se atribuye recepción a Francisco. [Recepción y salidas](evidencias/entrega-final/ef11-recepcion.md). El bloque técnico/documental está preparado; el recorrido visual EF09 continúa pendiente.

README: índice vigente e indicación de entrega personal del handoff; sin enlace roto a un archivo excluido.

## 8. Tareas de Francisco

### EF12 — Listados y detalle de solicitudes

Commit: `feat(solicitudes): incorporar listados y detalle con permisos por participante`.

Cambios: GET requests scope mine/received y GET detalle; filtros contractuales, relaciones, records y proyección SQL. Recibir servicios de permisos del bloque Daniel.

Pruebas y checklist:

- [ ] Solicitante ve mine; propietario ve received de sus iniciativas; no filtrar por actor después de paginar.
- [ ] Detalle relacionado 200; ajeno autenticado 403; desconocido 404; sin sesión 401.
- [ ] Scope obligatorio, UUID/fechas/enums/query repetida o desconocida inválidos: 400.
- [ ] Filtros por iniciativa, estado, competencia, rol y fechas con from <= to; sort estable.
- [ ] Página vacía 200 con total real; sin filtraciones de correo ni campos internos.

README: scopes, filtros, visibilidad y respuestas. Entregable: consultas utilizables desde React.

### EF13 — Enviar, editar y cancelar solicitudes

Commit: `feat(solicitudes): implementar envío, edición y cancelación conservando el historial`.

Cambios: POST iniciativas/id/requests, PUT requests/id, POST cancel; validaciones en servicio; competencia activa perteneciente al perfil; impedir propietario, miembro activo y otra pendiente; conservar cada intento. Actualizar revisión común dentro de transacción para coordinar archivo/eliminación.

Pruebas y checklist:

- [ ] Envío válido 201/Location y estado pending; competencia ofrecida no necesita estar requerida por la iniciativa.
- [ ] Mensaje/rol/availability inválidos o competencia ajena: 400; inmutables rechazados.
- [ ] Dueño: 409 STATE_CONFLICT; pendiente duplicada: 409 PENDING_REQUEST_EXISTS; miembro activo: 409 ACTIVE_MEMBER_EXISTS.
- [ ] PUT solo solicitante pendiente; terminal 409, ajeno 403.
- [ ] Cancelar pendiente 200 cancelled con historia; repetir 409.
- [ ] Tras cancelar/rechazo/retiro, nuevo intento con nuevo ID sin sobrescribir el anterior.
- [ ] Draft/archived no admiten envío; cancelación de pendiente archivada sigue permitida.
- [ ] Dos envíos paralelos no crean dos pendientes.

README: cuerpos, lifecycle y conservación de historia. No inventar DELETE para este recurso.

### EF14 — Decisiones, membresías y concurrencia

Commit: `feat(solicitudes): resolver decisiones y mantener membresías de forma transaccional`.

Cambios: POST decision; miembros GET y DELETE de retiro; relación solicitud→periodo→evento; transición published a forming_team y conservación de converted; Revision y mapeo de conflictos. Equipo del proyecto deriva de su iniciativa: no copiarlo.

Pruebas y checklist:

- [ ] Aceptar 200 con request y membership; cuatro efectos consistentes: solicitud, periodo, evento y revisión/estado.
- [ ] Rechazar 200 con membership:null; no agrega miembros.
- [ ] Solo propietario decide; comentario y decision validados.
- [ ] Doble aceptación y carrera aceptar/cancelar: único ganador y 409 contractual para el otro.
- [ ] Archive contra aceptación: no aceptar después de archivo confirmado; sí permitir rechazo.
- [ ] Superar estimación es válido y espacios permanece 0; converted conserva estado y equipo vinculado crece.
- [ ] Listado solo activos con filtros/paginación SQL; reglas de visibilidad de iniciativa.
- [ ] Retiro ajeno 403, propietario como objetivo 409, no miembro 404; retiro válido 204 y evento conservado.
- [ ] Reincorporación crea nuevo periodo e historial, sin duplicar membresías activas.

README: decisiones, retiros, transacciones y resultados de carreras.

### EF15 — Paridad del contrato y regresiones cruzadas

Commit: `test(contrato): verificar autenticación y CRUD migrados contra Express y SQL Server`.

Cambios: ampliar scripts/verify-read-contract.mjs o crear su sucesor documentado; Express con Mongo de prueba y .NET con SQL real de prueba; comparar todos los grupos migrados y errores. Incorporar casos de auth, permisos, concurrencia y persistencia. No crear pruebas que solo repitan la implementación.

Pruebas y checklist:

- [ ] Las 24 operaciones tienen casos positivos y negativos pertinentes.
- [ ] Comparar status, Location, envelopes, tipos, null/omisión, fechas, paginación y error.fields.
- [ ] Probar JSON inválido, UUID/query/campos, 401/403/404/409 y 500 controlado.
- [ ] No igualar ingenuamente UUID/fechas/tokens aleatorios: usar mapeo semántico seguro o reloj/generador controlados solo en host de pruebas.
- [ ] No normalizar campos hasta ocultar incumplimientos del contrato.
- [ ] Persistencia y rollback se comprueban en SQL real; pruebas aisladas no tocan Dev.
- [ ] Si Express y contrato difieren, informar ambos resultados, corregir dentro del contrato aprobado y repetir la comparación sin ocultar diferencias.

README: comando real del comparador, requisitos, aislamiento y límites.

### EF16 — React original y evidencias finales

Commit: `test(integracion): verificar los flujos completos desde React sin modificar su código`.

Cambios: recorrer el cliente real mediante navegador; .NET en 5080 y SQL confirmados; capturar evidencias del producto y revisar respuestas contra código final. Scripts de navegador nuevos, si hacen falta, se ubican fuera de cliente. No agregar cambios a React para facilitar pruebas.

Pruebas y checklist:

- [ ] Sesión nueva: registro → me/perfil → competencia → solicitud; login/logout y persistencia.
- [ ] Iniciativa: crear → listar/detalle → editar → archivar; otra sin historia → eliminar; con historia → 409.
- [ ] Solicitud: enviar → consultar → editar → cancelar; otro intento → rechazar; otro → aceptar → equipo.
- [ ] Retiro → nueva solicitud; cantidad superior a estimación y estados/visibilidades visibles.
- [ ] Escenarios de permisos 401/403/404 y conflictos 409 con resultado visible adecuado.
- [ ] Network y filas SQL demuestran servidor .NET; sin mocks ni Express accidental.
- [ ] Comparación Git confirma código del cliente y contrato sin cambios.
- [ ] Capturas legibles, vinculadas a caso y resultado real; cinco respuestas sincronizadas.
- [ ] Proyectos/GitHub fuera del alcance migrado quedan aclarados, sin afirmar que fueron probados sobre .NET.

README: recorrido completo y resultados esperados; referencias a evidencias obtenidas.

### EF17 — Copia limpia y preparación de entrega

Commit: `chore(entrega): completar instalación reproducible y preparar la versión entrega-3`.

Cambios: instalación limpia, reconstrucción de base exclusiva, modelo final, índices de documentación y archivos de entrega; revisión de historial/secretos; preparar txt con URL real; etiqueta final en commit revisado cuando se autorice publicar. No subir a Moodle automáticamente.

Pruebas y checklist:

- [ ] Copia limpia: SDK/herramientas fijados, restore bloqueado, build y npm con caché corregida.
- [ ] Configuración privada → migraciones → inicialización → arranque → uso inmediato.
- [ ] Segunda actualización no duplica datos; ningún secreto o salida generada está versionado.
- [ ] Modelo/ER, entidades, configuraciones y migraciones concuerdan.
- [ ] Express conservado y arrancable; todos los documentos y capturas requeridos presentes.
- [ ] Revisar autoría y progresión real sin modificar historia; declarar cualquier limitación.
- [ ] Confirmar baseline antes de entrega-2; entrega-3 apunta al commit exacto entregado y existe en remoto tras publicación autorizada.
- [ ] TXT contiene el enlace correcto; respuestas reales completas y enlaces válidos.

README: guía definitiva para otra persona, CRUD seleccionados, autorización completa, User Secrets, creación, ejecución y pruebas.

## 9. Evidencia y aceptación

La matriz detallada está en [matriz-evaluacion-entrega-final.md](matriz-evaluacion-entrega-final.md). Durante implementación se registrarán caso, commit, fecha, ambiente, comando/acción, esperado, observado y evidencia. Las evidencias ejecutadas EF02–EF11, con sus limitaciones expresas, se enlazan en sus tareas; no equivalen a la aceptación completa de la entrega, todavía pendiente de los demás incrementos.

Directorio previsto: `docs/capturas/entrega-final/`. No crear imágenes falsas, capturas de placeholders ni archivos de respuestas que aparenten explicar código futuro. Las evidencias deben permitir identificar el flujo, archivo o consulta; ocultar secretos desde el encuadre, sin falsear el resultado.

Definición de terminado de cada tarea:

- [ ] Alcance implementado y revisado.
- [ ] Pruebas pertinentes ejecutadas por quien realiza el trabajo, con resultados reales.
- [ ] Evidencia necesaria recolectada y revisada.
- [ ] Discrepancias explicadas, corregidas y comprobadas sin omitir casos.
- [ ] Documentación refleja estado observado.
- [ ] Mensaje de commit describe el cambio concreto.

<!-- EF16-COMPLEMENTO:BEGIN -->
### Complemento de aceptación EF16

Ejecución 20261209200848-e2ea; complemento UTC 2026-12-09T20:36:23.386Z. 23/23 comprobaciones originales registradas en resultado.json, más 13 comprobaciones complementarias aprobadas. Se verificaron filas SQL reales, tráfico del navegador, visibilidades y comparación Git. Los 18 fragmentos de las cinco respuestas conservan su contenido SHA-256. Proyectos/GitHub quedan fuera del alcance migrado. Ver [informe EF16](evidencias/entrega-final/ef16-complemento.md).

- No hay huellas de las 14 tablas tomadas antes del recorrido original; no se afirma igualdad histórica. Sesiones de Ana/Luis/Carla no identificadas individualmente se preservaron.
- Evidencia de red obtenida por CDP y captura del catálogo; no es una captura de la interfaz DevTools.
- EF09: las operaciones principales de archivo/borrado están cubiertas en la ejecución EF16 original; no se ejecutó el helper histórico prepare/verify/cleanup ni su comprobación de huellas.
- No se reinició API/navegador para una prueba adicional completa UI04; no se ejecutó el flujo de proyectos/GitHub, fuera del alcance migrado.
- Los hashes verifican vigencia de los 18 extractos, no implican revisión semántica exhaustiva de las cinco respuestas.

EF17 requiere copia limpia, revisión de entrega y autorización de etiqueta/publicación.
<!-- EF16-COMPLEMENTO:END -->

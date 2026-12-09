# Matriz de evaluación y evidencias — entrega final

Estado: criterios y casos funcionales de la entrega .NET planificados. EF02 ya tiene [verificaciones estructurales y regresiones de Express ejecutadas](evidencias/entrega-final/ef02-verificacion.md), incluidos el hallazgo inicial de preparación API07, su corrección autorizada y revalidación sin fallos; no equivale a aprobar los flujos finales .NET. Fuente: [consigna ajustada](fuentes/consigna-entrega-final.md). Plan y responsables: [EF01–EF17](plan-entrega-final.md).

EF03 verifica la infraestructura con [39 + 18 comprobaciones sin SQL](evidencias/entrega-final/ef03-verificacion.md). Esto cubre la base de capas, DTO y errores; no marca completos los criterios de autenticación, CRUD, persistencia o respuestas escritas.

## 1. Rúbrica completa

Cada criterio vale hasta 4 puntos. Producto: criterios 1–8, máximo 32 puntos y 80 %. Documento: criterios 9–13, máximo 20 puntos y 20 %. No sumar los 52 puntos con un mismo peso.

| Criterio | Meta excelente y verificación | Tareas | Casos/evidencia prevista |
| --- | --- | --- | --- |
| 1 Contrato | React de Avance 2 funciona cambiando solo URL base; rutas/formatos/códigos iguales | EF01/03/07/15/16 | CT01–CT06; diff cliente/contrato; navegador .NET real |
| 2 Funcionalidad | Registro/login, A iniciativas y B solicitudes completos desde React | EF05–09/12–14/16 | AU01–AU06, IN01–IN08, SO01–SO09, UI01–UI04 |
| 3 Capas | Controllers/Modelos/Datos/Dtos/Servicios; constructor DI; controlador solo traduce resultados | EF03 y features | AR01–AR02; código real y recorrido P1 |
| 4 Modelo relacional | Reconstrucción, PK/FK/CHECK, M:N y datos inmediatamente utilizables | EF04/17 | DB01–DB05; reconstrucción real y diagrama/SQL |
| 5 EF | Entidades/DbSets/navegaciones; async; filtros SQL y Select; tracking correcto | EF06–09/12–15 | DB03/DB05, CT05; SQL generado y actualización P2 |
| 6 DTO/records | Entrada/actualización/salida records; cero entidades/hashes expuestos | EF03/05–09/12–14 | DT01–DT02; P3/P4 y JSON real |
| 7 Reglas/estados/autorización | Todas las reglas, códigos y errores; nivel completo | EF05/07–09/12–15 | CT02–CT06, IN01–IN08, SO01–SO09 |
| 8 Auth/secretos | Hash, token esperado, rutas protegidas, conexión y clave en User Secrets | EF04/05/15 | AU01–AU06; configuración sin valores; inspección SQL privada |
| 9 Documento arquitectura | Petición completa con controlador, servicio, contexto/entidad y DTO | EF10/16 | P1; código y petición real |
| 10 Documento EF | Relación y consulta; SQL/momento; tracking y SaveChangesAsync | EF10/16 | P2; migración, contexto, SQL y cambio persistido |
| 11 Documento DTO | Entidad/entrada/salida de misma ruta, campos, mapping y riesgo | EF10/16 | P3; fuentes y respuesta real |
| 12 Documento records | Dos records, elección, inmutabilidad, miembros generados y entidades clase | EF10/16 | P4; dos declaraciones reales |
| 13 Comparación | Misma operación, responsabilidades de frameworks y relación Mongo/SQL con costos/ganancias | EF02/10/16 | P5; código de ambos servidores y persistencia |

## 2. Instrucciones adicionales de la consigna

| Instrucción | Resolución | Tareas |
| --- | --- | --- |
| ASP.NET Core + EF + SQL Server | Reutilizar base .NET, completar capas y probar SQL real | EF03–EF17 |
| Un A y un B declarados | Iniciativas y solicitudes, autorización completa | EF01/17 |
| Cliente y contrato conservados | Sin cambios de código; configuración real y URL .NET | EF01/15/16 |
| Otros GET necesarios | Catálogos/perfiles y miembros; PUT perfil/retiro como soporte justificado | EF06/14 |
| Program configura conexión, servicios, CORS y token | Sin lógica de negocio ni SQL en controladores | EF03/05 |
| Patrón Add/Select/FindAsync/cambiar/SaveChangesAsync | Aplicarlo en servicios; Remove/archivo según dominio | EF05–09/12–14 |
| Filtrar/paginar en base | Autorización antes de total; Skip/Take antes de ToListAsync | EF06/07/12/14/15 |
| Catálogo competencias sembrado | Conservar seed; no CRUD administrativo | EF04/06 |
| Secretos de conexión y token | User Secrets, clave realmente utilizada | EF05/17 |
| Migrations o sql | Dos originales intactas, dos de derivados internos EF07 y una de claves de etiquetas EF08; cinco vigentes | EF04/17 |
| Datos de uso inmediato | Cuentas con hash y escenarios utilizables | EF04/05 |
| Ambas implementaciones | Preservar Express; renombrar servidor-js sin cambiar lógica | EF02 |
| GitHub permanece en cliente | Sin integración nueva en servidor | EF01/16 |
| Respuestas con extractos y archivo | docs/respuestas.md, cinco respuestas, código real | EF10/16 |
| Media–una página por respuesta | Recomendación de extensión, sin omitir preguntas | EF10 |
| Presentación | Aclaración de Daniel: sustituida por respuestas y screenshots | EF01/10/16 |
| README completo | Base, secretos, ejecución, selección, autorización y límites | Todos/EF17 |
| Estructura docs y servidores | Plan, modelo, respuestas y ambos servidores | EF02/10/17 |
| entrega-2 y entrega-3 | Confirmar baseline real; etiqueta final al commit entregado | EF01/17 |
| Historial cinco semanas | Revisar historia genuina; no simular fechas o autoría | EF01/17 |
| Moodle txt/URL | Preparar enlace real; no enviar automáticamente | EF17 |
| Responsabilidad del código | Explicaciones específicas y comprobaciones reales | EF10/16/17 |
| Exclusiones expresas | Sin OpenAPI/CI/validación declarativa/servicios externos obligatorios | EF01 |

## 3. Catálogo de casos

Estado EF04: DB01/DB03/DB04 y la idempotencia/verificación de hashes de DB02 se ejecutaron contra SQL real; ver [evidencia EF04](evidencias/entrega-final/ef04-verificacion.md). EF05 completó login de DB02 y AU01–AU06 con HTTP/SQL reales y recorrido React; ver [evidencia EF05](evidencias/entrega-final/ef05-verificacion.md). La corrección de portabilidad fue aprobada y verificada en ambos modos; solo la comparación histórica es opcional. Los demás casos permanecen pendientes de ejecución final. Ejecutar los pertinentes en su tarea; no repetir la suite completa sin cambio, fallo o riesgo que lo justifique.

| ID | Preparación/acción | Resultado esperado |
| --- | --- | --- |
| CT01 | Comparar cliente y contrato con baseline confirmado | Sin cambios de código/contrato; URL solo en ambiente local real |
| CT02 | JSON roto, UUID malformado, query desconocida/repetida, campos inmutables | 400 contractual; fields objeto, sin ProblemDetails ni HTML |
| CT03 | Sin token/inválido; ajeno conocido; privado oculto | 401/403/404 según actor/recurso, sin filtraciones |
| CT04 | POST/DELETE/logout y errores | 201 con Location; 204 sin cuerpo; 409 con código específico; 500 sin SQL/trazas |
| CT05 | Filtros combinados, tamaño 1/50, 0/51 inválidos, página posterior y empates | Filtros/orden/página SQL; totales autorizados; 200 vacío o 400 según caso |
| CT06 | Comparar mismo caso Express/Mongo y .NET/SQL | Mismos status/estructura/semántica; no ocultar diferencias con normalización |
| AR01 | Inspeccionar controladores y DI | Sin DbContext, reglas ni new de servicios; responsabilidades separadas |
| AR02 | Seguir POST real con fuentes | Orden controlador→servicio→EF→DTO→respuesta demostrado |
| DB01 | Base exclusiva vacía + migraciones | Tablas/relaciones/constraints y competencias creadas; sin EnsureCreated |
| DB02 | Repetir migraciones e inicialización | Sin duplicación; usuarios demo utilizables |
| DB03 | FK/duplicados/CHECK inválidos y rollback | SQL rechaza sin dejar contaminación; casos válidos conservados |
| DB04 | Guardas sobre destino distinto y sobre Test | Destino ajeno rechazado antes de borrar/escribir; Test confirmado |
| DB05 | Capturar SELECT paginado y UPDATE por tracking | SQL hace filtro/página; SaveChanges guarda cambios previstos |
| DT01 | Inspeccionar cuerpos y DTO | Records separados; sin entidades, hashes, sales, Revision o sesiones |
| DT02 | Perfil propio y tercero | Email propio donde corresponde; nunca email de tercero |
| AU01 | Registro válido y entradas inválidas | 201/Location/sesión; 400 de validación; 409 correo repetido |
| AU02 | Login correcto/incorrecto/desconocido/inactivo | 200/token utilizable o mismo 401 sin revelar existencia |
| AU03 | Me con token correcto, vencido, alterado y ausente | Propio 200; 401 con códigos contractuales en los demás |
| AU04 | Logout y reutilizar token; otra sesión | 204 vacío; token revocado rechazado; otra sesión sigue válida |
| AU05 | Revisar almacenamiento sin publicar valores | Contraseña protegida; token original no persistido; clave/conexión fuera Git |
| AU06 | Registro nuevo→perfil con skill→formulario solicitud | Sin depender de usuarios presembrados ni cambiar React |
| IN01 | Crear y editar iniciativa válida | 201/200; published; propietario sesión; listas/periodo/evento correctos |
| IN02 | Campos inválidos y ownerId falsificado | 400 y cero escrituras parciales |
| IN03 | Matriz de cuatro visibilidades y actores | Catálogo/detalle/mine respetan proyección y ocultamiento |
| IN04 | Draft/archived en catálogo y consulta propia | No catálogo; propietario sí accede por rutas autorizadas |
| IN05 | Archive dos veces y operar después | 200 idempotente; conservar historia; bloquear edición/envío/aceptación |
| IN06 | DELETE solo dueño inicial; archivada elegible | 204 y sin huérfanos; inexistente posterior 404 |
| IN07 | DELETE con cualquier historia adicional | 409 INITIATIVE_HAS_HISTORY; sin borrar, archivar ni cambiar fechas |
| IN08 | Estimación superada, reducción inválida y carreras | Espacios max0; mantener estimación permitido; reducción prohibida según contrato; conflicto seguro |
| SO01 | Listar mine/received y detalle por actores | Solo relacionados; 401/403/404 correctos y totales seguros |
| SO02 | Envío con competencia propia activa no requerida por iniciativa | 201 pending + Location |
| SO03 | Dueño, miembro activo, otra pendiente, competencia ajena | 409 específico o 400; sin duplicados |
| SO04 | Editar pendiente, terminal y ajena | 200 / 409 / 403 respectivamente |
| SO05 | Cancelar, repetir y volver a solicitar | 200 cancelled; repetición 409; nuevo ID/historia intacta |
| SO06 | Aceptar/rechazar y comentarios inválidos | 200; aceptación con membership; rechazo membership:null; validación 400 |
| SO07 | Doble aceptación; aceptar/cancelar; aceptar/archivar | Un ganador; 409/estado contractual; sin membresías/eventos parciales |
| SO08 | Listar activos y retirar participante/propietario/ausente | Listado correcto; 204 / 409 / 404; ajeno 403; nuevo periodo tras reincorporación |
| SO09 | Convertida y archivada con pendientes | Convertida sigue creciendo sin cambiar estado; archivada permite cancelar/rechazar, no aceptar |
| UI01 | Registro/login/logout usando navegador y Network | API .NET real, feedback correcto y sesión protegida |
| UI02 | Flujo completo A y rutas auxiliares | Crear/listar/detalle/editar/archivar/eliminar y bloqueo visibles |
| UI03 | Flujo completo B y equipo | Enviar/editar/cancelar/decidir/retirar visibles y persistidos |
| UI04 | Competencias >50 y propietario; reiniciar navegador/API | Rutas auxiliares completas y datos persistidos SQL |

Estado EF06: DB05 (SELECT SQL paginado y actualización/rollback) y DT02 (privacidad propia/tercero) verificados con [87 HTTP/SQL y React real](evidencias/entrega-final/ef06-verificacion.md). AU06 parcial hasta formulario/envío de solicitud; UI04 parcial hasta completar iniciativas/reinicio final. Catálogo de 65 comprobado en formulario de iniciativas y selector de propietario verificado por separado. Perfil/directorio conservan el límite heredado de 50; no se alteró React. Los demás criterios siguen su estado anterior.

Estado EF07: IN03/IN04 y CT02/03/05/06 pertinentes a lecturas ejecutados con 111 HTTP/SQL + 111 comparaciones Express/Mongo. DB05 amplía la evidencia de SELECT paginado/orden SQL sin N+1; DTO de iniciativas sin campos internos. Actualización/backfill preserva campos originales de las 14 tablas; reconstrucción final repetida e idempotente. UI02 parcial: catálogo, detalle, mine, filtros y páginas desde React, con nueve capturas. Crear/editar/archivar/eliminar y el flujo B siguen pendientes. [Evidencia EF07](evidencias/entrega-final/ef07-verificacion.md).

Estado EF08: IN01/IN02 ejecutados; IN08 verificado para estimación superada/reducción y dos PUT concurrentes (200/409), sin extender ese resultado a carreras de solicitudes todavía pendientes. DB05 demuestra tracking, UPDATE con Revision y rollback de listas; DT01 comprueba records separados y respuestas sin entidades/campos internos. CT02/03/04/06 pertinentes a POST/PUT: 100 HTTP/SQL y 94 comparaciones secuenciales exactas con Express/Mongo. Quinta migración, actualización no destructiva y reconstrucción doble aprobadas; regresiones 111/51/87/39/18. UI02 amplía el recorrido con creación/edición/recarga y tarjeta privada en seis capturas auténticas; archivo/eliminación siguen pendientes. No se declara completo el criterio 2 ni el CRUD A. [Evidencia EF08](evidencias/entrega-final/ef08-verificacion.md).

Estado EF09 parcial: IN05 para archivo idempotente/bloqueo de PUT/ocultamiento, IN06/IN07 y parte relacional de IN08 ejecutados con 79 HTTP/SQL. Dos fallos SQL prueban rollback completo; DB03/DB05 y DTO de archivo/204 verificados. CT06 amplía 73 comparaciones secuenciales exactas con Express; regresiones 100/111/51/87/39/18. UI02 de archivo/eliminación sigue pendiente: acceso nativo y host del navegador no disponibles, cero capturas. Bloqueos de solicitudes/aceptación y cancelación/rechazo se verificarán con EF12–15, no se dan por cumplidos. No declarar completo el criterio 2 ni el cierre de EF09. [Evidencia EF09](evidencias/entrega-final/ef09-verificacion.md).

Estado EF10: las cinco respuestas y los 18 extractos están en [respuestas.md](respuestas.md), con fuente/línea y metadatos SHA-256. Criterios 9–13 desarrollados sobre creación de iniciativas, relación M:N, consulta/UPDATE SQL real y comparación Express/.NET. Capturas auténticas EF07/EF08 incrustadas/enlazadas; control de correspondencia y enlaces aprobado. No se simula la captura pendiente de EF09 ni se declara completa la aceptación funcional. [Verificación](evidencias/entrega-final/ef10-verificacion.log).

Estado EF11: recepción en copia limpia con mismo código 0d27968 y configuración privada ya existente. .NET/SQL/HTTP, reconstrucción y build cliente comprobados. npm test no aprueba: 211 unitarias/23 omitidas y dos errores de lint heredados; informes de dependencias críticos preservados. Handoff externo preparado; recepción de Francisco aún no realizada. UI02 y aceptación integral siguen pendientes. [Resultados y límites](evidencias/entrega-final/ef11-recepcion.md).

## 4. Cinco respuestas y capturas

| Evidencia | Qué incluir | Validación |
| --- | --- | --- |
| P1 Arquitectura | POST iniciativa, controlador, servicio, contexto/entidad, DTO, HTTP | Fragmentos reales y recorrido completo |
| P2 EF | FK o M:N en migración/ER, entidades/contexto, LINQ, SQL y modificación | Momento de ejecución y tracking explicados; no solo diagrama |
| P3 DTO | Entidad + entrada + salida de misma ruta y mapping | Justificar campos y riesgos, contrastar JSON |
| P4 Records | Dos records posicionales reales | init/inmutabilidad superficial, miembros generados, igualdad y entidades clase |
| P5 Comparación | Misma creación de iniciativa en Express y .NET; relación Mongo/SQL | Ganancias/costos concretos; no afirmaciones universales de superioridad |

Capturas auténticas previstas en `docs/capturas/entrega-final/`; nombres descriptivos como `p1-arquitectura.png` y `ui-solicitud-aceptada.png`. No afirmar que existen antes de obtenerlas. Comprobar legibilidad y encuadre; no capturar secretos ni Authorization completo. Identificar código/consulta/API real. Actualizar extractos después de cambios de Francisco si corresponde.

## 5. Registro de ejecución y protocolo de fallos

Por cada caso ejecutado, registrar: ID, tarea/commit, fecha, versiones/ambiente, comando o acciones, esperado, observado, estado y ruta de evidencia. Para capturas incluir contexto y resultado; no añadir credenciales al registro.

Si algo no concuerda, informar el caso, requisito y archivo, reproducción, esperado/observado, alcance e hipótesis/propuesta. Por indicación de Daniel del 4 de diciembre de 2026, corregir sin pedir confirmación y repetir las comprobaciones afectadas. Un fallo no se convierte en PASS debilitando una aserción, ocultando diferencias o cambiando datos para evitar el caso. Compilar con exit 0 antes de ejecutar --no-build.

Comprobaciones documentales del incremento EF01 se reportan en la conversación; no implican haber ejecutado los casos funcionales de este catálogo.

<!-- EF16-COMPLEMENTO:BEGIN -->
### Estado observado EF16

Ejecución 20261209200848-e2ea; complemento UTC 2026-12-09T20:36:23.386Z. 23/23 comprobaciones originales registradas en resultado.json, más 13 comprobaciones complementarias aprobadas. Se verificaron filas SQL reales, tráfico del navegador, visibilidades y comparación Git. Los 18 fragmentos de las cinco respuestas conservan su contenido SHA-256. Proyectos/GitHub quedan fuera del alcance migrado. Ver [informe EF16](evidencias/entrega-final/ef16-complemento.md).

UI01: registro, login/logout y red CDP; UI02: CRUD A y bloqueo/archivo; UI03: ciclo B y equipo, con SQL; UI04: persistencia de perfil y evidencia SQL, **parcial** por reinicio/API y restantes condiciones. No se modifica retrospectivamente EF09.

- No hay huellas de las 14 tablas tomadas antes del recorrido original; no se afirma igualdad histórica. Sesiones de Ana/Luis/Carla no identificadas individualmente se preservaron.
- Evidencia de red obtenida por CDP y captura del catálogo; no es una captura de la interfaz DevTools.
- EF09: las operaciones principales de archivo/borrado están cubiertas en la ejecución EF16 original; no se ejecutó el helper histórico prepare/verify/cleanup ni su comprobación de huellas.
- No se reinició API/navegador para una prueba adicional completa UI04; no se ejecutó el flujo de proyectos/GitHub, fuera del alcance migrado.
- Los hashes verifican vigencia de los 18 extractos, no implican revisión semántica exhaustiva de las cinco respuestas.
<!-- EF16-COMPLEMENTO:END -->

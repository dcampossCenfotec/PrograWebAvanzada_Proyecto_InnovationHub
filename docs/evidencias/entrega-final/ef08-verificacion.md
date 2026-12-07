# EF08 — creación y edición verificadas

Fecha: 6 de diciembre de 2026, Costa Rica. Base EF07 publicada: c6b5129. Este registro corresponde al incremento EF08 y se conserva con su código en el mismo commit.

## Ambiente y alcance real

macOS, SDK .NET 10.0.404 / EF Core 10.0.15, SQL Server local en el contenedor sqlserver, Node 24.21.0. Comparador Express con mongo:8.0.34-noble en replica set temporal sin volúmenes. HTTP de prueba usa Final_Test; recorrido Chrome → React real localhost:5173 → .NET 127.0.0.1:5080 → Final_Dev. Conexión, contraseña demo y Token:Key permanecen en User Secrets; no se publican.

Se implementaron POST /api/initiatives y PUT /api/initiatives/{id}; no se modificaron React, Express de referencia ni docs/api-contract.md. Archivo/eliminación siguen en EF09 y solicitudes/equipo en EF12–14. No equivale a aceptación integral de la entrega.

## Verificaciones ejecutadas

Comandos y resultados esperados reproducibles en la [guía EF08](../../iniciativas-escrituras-net.md) y [guía SQL](../../datos-sql-entrega-final.md). Cada ejecución indicada terminó con exit 0 antes de continuar; no se omitieron aserciones para obtener PASS.

| Casos / comprobación | Esperado y observado | Evidencia |
| --- | --- | --- |
| IN01, AR02, DT01 | POST 201/Location y published; PUT 200; records separados, sesión como propietario; sin campos privados en data | [100 HTTP/SQL](ef08-http-sql.log) |
| IN01, DB05 | Competencias/tags ordenados; periodo/evento inicial coherentes; PUT conserva IDs, propietario, createdAt, estado, equipo/proyecto e historia | [HTTP/SQL](ef08-http-sql.log), [comandos SQL](ef08-escritura.sql) |
| IN02, CT02/03 | Tipos/longitudes/enums/UUID/referencias/duplicados/campos desconocidos e inmutables rechazados; 401/403/404/409 contractuales | [HTTP/SQL](ef08-http-sql.log) |
| IN08 parcial | Estimación superada se conserva; reducción inválida rechazada; dos PUT con misma revisión → un 200 y un 409 sin mezcla | [HTTP/SQL](ef08-http-sql.log) |
| DB03/DB05 | CHECK temporales fuerzan 500 genérico en evento de POST y tags de PUT; cero agregado/cambios parciales; CHECK retirados | [HTTP/SQL](ef08-http-sql.log) |
| CT06 de escrituras | 94 casos secuenciales con status, JSON y Location exactamente iguales a Express; reloj e IDs sintéticos deterministas | [Paridad](ef08-paridad.log) |
| Esquema y actualización | Cinco migraciones, backfill correcto y modelo sin cambios pendientes; campos originales preservados al actualizar sin reconstruir | [Desde dos](ef08-migracion-desde-dos.log), [Baseline](ef08-baseline-actualizacion.log), [Dev](ef08-demo-actualizacion.log), [modelo](ef08-modelo-pendiente.log) |
| DB01–DB04 regresión | Dos reconstrucciones, restricciones SQL, guardas, hashes/interoperabilidad e idempotencia; comparación histórica adicional conserva su base | [Reconstrucción final](ef08-datos-regresion.log) |
| Regresiones | Lecturas 111, auth 51, perfiles 87, infraestructura 39 y host 18 aprobados | [Lecturas](ef08-lecturas-regresion.log), [auth](ef08-auth-regresion.log), [perfiles](ef08-perfiles-regresion.log), [HTTP](ef08-http-regresion.log), [host](ef08-host-regresion.log) |
| Compilación | API y verificador compilados con --warnaserror, cero errores/advertencias | [API/escrituras](ef08-compilacion.log), [verificador visual](ef08-compilacion-ui.log) |
| UI02 parcial | Publicar, editar una vez, recargar detalle y ver tarjeta privada; SQL confirma Revision 1, dos competencias y tags ordenados | Capturas siguientes y [auditoría SQL](ef08-ui-sql.log) |
| Aislamiento final | Se retiran solo iniciativa, periodo, evento y sesión propios del recorrido; las 14 tablas originales coinciden | [Preparación](ef08-ui-preparacion.log), [limpieza](ef08-ui-limpieza.log), huellas siguientes |

La paridad de 94 casos es secuencial. No demuestra equivalencia general de concurrencia Mongo/SQL ni incluye los fallos SQL inducidos o dos referencias desactivadas temporalmente; esos casos sí se verifican con SQL en la suite de 100. EF15 sigue siendo necesario. La carrera de dos PUT no sustituye las futuras carreras de aceptación/cancelación/archivo.

## Discrepancia encontrada y corrección comprobada

El [fallo inicial Unicode](ef08-unicode-fallo-inicial.log) devolvía 500 para una etiqueta válida de cuarenta caracteres coreanos: la expansión NFD no cabía en nvarchar(40). La limpieza de ese intento pasó. La quinta migración ExpandInitiativeTagKey amplía únicamente la clave interna a 161, sin cambiar la etiqueta visible (máximo 40), filas existentes ni las cuatro migraciones aplicadas anteriores. El prefijo temporal de la migración es UTC.

InitiativeSearch.TagKey agrega U+0001 después de normalizar para distinguir claves afectadas por el relleno de espacios finales de SQL y permitir normalización vacía de un texto visible válido. Cada escritura reemplaza el conjunto completo; HasData antiguo conserva su representación. La suite final conserva y aprueba cuarenta coreanos, diacrítico aislado, claves con espacio final normalizado, BOM/NEXT LINE y número entero 4.0. No se cambió el contrato para acomodar SQL.

## Recorrido React y capturas originales

Se preparó el título sintético EF08 UI b1dce636df. Ana ingresó con la clave demo privada; no se guardó/actualizó la contraseña en Chrome. Se completaron textos válidos, Educación, Diseño y Sostenibilidad, estimación 4, Pública y tags pruebas/react.

Publicar mostró el aviso y regresó al catálogo (comportamiento existente de React); luego se abrió su detalle mediante la URL visible. Publicada/Pública, Ana, un miembro y tres espacios. La edición única agregó « actualizada», cambió estimación a 5 y visibilidad a Privada. Guardar mostró confirmación; tras recargar permanecieron el título, Publicada/Privada, un miembro, cuatro espacios, competencias/tags y fecha original de creación. Mis iniciativas mostró su tarjeta privada. Finalmente se cerró sesión con confirmación visible.

| Captura | Qué muestra |
| --- | --- |
| [Formulario](../../capturas/entrega-final/ef08-react-formulario.jpg) | Dos competencias y dos etiquetas antes de publicar |
| [Publicada](../../capturas/entrega-final/ef08-react-publicada.jpg) | Título inicial, Pública/Publicada y propietaria |
| [Relaciones iniciales](../../capturas/entrega-final/ef08-react-relaciones.jpg) | Estimación 4, un miembro, tres espacios y listas |
| [Editada y recargada](../../capturas/entrega-final/ef08-react-editada.jpg) | Título actualizado y Privada/Publicada persistidos |
| [Relaciones tras editar](../../capturas/entrega-final/ef08-react-edicion-relaciones.jpg) | Estimación 5, cuatro espacios, creación conservada y listas intactas |
| [Mis iniciativas](../../capturas/entrega-final/ef08-react-mis-iniciativas.jpg) | Tarjeta privada actualizada del propietario |

Seis JPEG genuinos de CUA, sin conversión, recorte, edición ni montaje. Bytes copiados intactos y [SHA-256](ef08-capturas.sha256). No muestran tokens ni contraseñas. Que aparezcan botones de archivo/eliminación no prueba que esas rutas .NET estén implementadas.

## Estado después de la limpieza

[Auditoría SQL](ef08-ui-sql.log): revisión uno, estado published, privada, dos competencias/tags, un periodo inicial y un evento joined, cuatro derivados y claves TagKey correctos; sin solicitudes/proyecto propios. [Limpieza](ef08-ui-limpieza.log): solo sesión Ana revocada y fixture propio retirados; las 14 tablas originales idénticas a antes del recorrido.

Huellas completas finales, después de todas las suites y del recorrido:

- [Final_Dev](ef08-huella-demo.log): 0514427CBED1E7EBF0A2C689A764A05A994EF184FE9017AC1B478957BD5D73DF.
- [Final_Baseline](ef08-huella-baseline.log): C76FD72AAB02331D70FE3E5109CFCBD133061A09D2A2EE172768BEDFB59B3627.
- [Final_Test](ef08-huella-test.log): C76FD72AAB02331D70FE3E5109CFCBD133061A09D2A2EE172768BEDFB59B3627.

Coinciden con el estado previsto tras la quinta migración/reconstrucción, antes del recorrido React. No quedan sesiones o filas sintéticas de EF08. API y Vite usados para las capturas fueron detenidos al terminar. Las cuatro migraciones aplicadas y sus designers se compararon por SHA-256 sin cambios. El diff de cliente y contrato sigue vacío. La [auditoría final](ef08-auditoria-final.log) aprobó enlaces, formato, integridad de capturas/migraciones, diff del cliente/contrato y ausencia de valores privados configurados en los archivos del incremento.

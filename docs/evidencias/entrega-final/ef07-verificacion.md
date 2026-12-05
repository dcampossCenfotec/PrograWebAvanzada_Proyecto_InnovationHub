# EF07 — consultas de iniciativas verificadas

Ejecución: 4–5 de diciembre de 2026, Costa Rica. Base publicada `4e5778f` (EF06); EF07 todavía sin commit. Alcance: catálogo, iniciativas propias y detalle, con SQL Server real y React conservado. [Guía reproducible](../../iniciativas-consultas-net.md).

Ambiente: SDK 10.0.404, EF Core 10.0.15, SQL Server del contenedor local sqlserver, Node 24.21.0, MongoDB 8.0.34 efímero y Chrome. Secretos privados; no se capturan valores de conexión, password demo, Token:Key ni bearer tokens.

## Resultados finales ejecutados

| Verificación | Esperado / observado | Evidencia |
| --- | --- | --- |
| Build estricto API + verificador | Exit 0, cero advertencias y errores | [Build final](ef07-compilacion-final.log) |
| Migración desde las dos originales | Cuatro completas; seed editado y fila no seed recalculados sin cambiar originales/fechas/Revision; repetición cero cambios | [Migración](ef07-migracion-final.log) |
| Actualización Baseline/Dev | Campos originales de las 14 tablas idénticos; derivados correctos y backfill repetido cero cambios | [Baseline](ef07-baseline-actualizacion.log), [Dev](ef07-demo-actualizacion.log) |
| HTTP/SQL | 111 respuestas aprobadas y aserciones SQL, limpieza de filas propias | [111 casos](ef07-http-sql.log) |
| Paridad con Express/Mongo | 111 respuestas con mismos status y JSON exacto; sin normalizar diferencias | [Comparación](ef07-paridad.log) |
| Normalización | 3983 cadenas iguales a la función real de Express; NFD, Latin/Greek, Final_Sigma, signos, emoji y Hangul | [Corpus](ef07-normalizacion-final.log) |
| Consulta paginada | Sesión + COUNT + SELECT = tres comandos; OFFSET/FETCH y proyección, sin N+1 | [SQL real](ef07-consultas.sql), [orden por clave UTF-8](ef07-orden-titulo.sql) |
| Reconstrucción SQL | Dos reconstrucciones de Final_Test, 15 + 17 rechazos SQL por pasada de restricciones, credenciales/migraciones idempotentes, interoperabilidad scrypt y aislamiento | [Regresión completa](ef07-reconstruccion-cuatro-migraciones.log) |
| Auth / perfiles / HTTP | 51 + 87 + 39 + 18 aprobadas después de integrar las cuatro migraciones | [Auth](ef07-auth-regresion.log), [perfiles](ef07-perfiles-regresion.log), [HTTP](ef07-http-regresion.log), [host](ef07-host-regresion.log) |
| Modelo | Sin cambios pendientes respecto de la cuarta migración | [EF](ef07-modelo-sin-pendientes.log) |
| React y contrato | Sin cambios frente a HEAD EF06 | [Auditoría](ef07-auditoria-final.log) |
| Datos tras UI | Exactamente tres sesiones de este recorrido retiradas; cero sesiones y los datos originales de las 14 tablas iguales | [Preparación](ef07-ui-preparacion.log), [limpieza](ef07-ui-limpieza.log), [huellas completas](ef07-auditoria-final.log) |

Las regresiones se ejecutaron solo después de un build con exit 0. Las comprobaciones SQL usan Test desechable; el comparador crea Mongo sin volúmenes y retira su contenedor. Los procesos .NET/Vite usados para el recorrido UI se detuvieron al terminar. No se eliminaron cuentas ni actividad ajenas.

## Cobertura concreta de las 111 respuestas

- Visitante, propietario, miembro activo, miembro retirado, tercero y solicitante pendiente. Institucional/restringida anónima 401; restringida ajena 403; privada ajena/draft/archived no autorizadas 404. Token presente inválido nunca se trata como visitante.
- Catálogo excluye draft/archived; mine solo propias e incluye esos estados. Resumen restringido con exactamente doce propiedades: sin owner/tags/fechas/textos extensos. ownerId no revela propietarios restringidos y la búsqueda pública no incluye sus tags.
- Conteos de periodos activos y espacios max0, sin cupo duro. Capacidades contractuales para pending/converted/archived y actores; no falsean disponibilidad de futuras rutas.
- Filtros type/category/skill/q/state/hasSpaces/ownerId, todas las opciones de sort/order de catálogo y mine, tamaño/página y entradas desconocidas/repetidas/inválidas. Página posterior vacía con total correcto, y overflow fuera del rango seguro 400.
- Tildes y minúsculas; distinción Æ/AE, ø/o, ß/ss; Unicode compuesto/descompuesto, caracteres de expresión regular tratados como texto, títulos BMP y emoji. Veinticinco títulos empatados prueban UUID textual y páginas 10/10/5/0, sin ordenar páginas en memoria.
- Sesión ausente, vacía, alterada, inactiva, vencida y revocada; envelopes/códigos/campos sin fugas. SELECT final de detalle vuelve a exigir acceso completo.

## Recorrido genuino de React

API local .NET en 5080, React real en localhost:5173 y SQL Final_Dev. Inicio sin sesiones. Se usaron exclusivamente cuentas demo existentes; no se publicaron, editaron, archivaron ni borraron iniciativas, ni se cambió perfil.

| Caso y acción | Resultado observado | Captura |
| --- | --- | --- |
| Visitante abre /iniciativas | Tres públicas; Orientación laboral tiene tres miembros, estimación dos y cero espacios | [Catálogo](../../capturas/entrega-final/ef07-catalogo-publico.jpg) |
| Buscar HUERTOS con el formulario; MENTORIAS anónimo por URL | Una coincidencia pública y cero institucionales, respectivamente | Observado en navegador; sin captura seleccionada |
| Visitante abre detalle institucional | Inicia sesión para continuar; no muestra el contenido | [Sin sesión](../../capturas/entrega-final/ef07-institucional-sin-sesion.jpg) |
| Carla ingresa y consulta catálogo | Cinco resultados; restringida sin propietario ni enlace al detalle y con aviso de acceso | [Resumen seguro](../../capturas/entrega-final/ef07-resumen-restringido.jpg) |
| Carla abre URL de restringida | Acceso no permitido, sin contenido privado | [Denegación](../../capturas/entrega-final/ef07-detalle-denegado.jpg) |
| Carla abre privada ajena y luego institucional | Privada: Iniciativa no disponible. Institucional: Mentorías tecnológicas completa | [Institucional](../../capturas/entrega-final/ef07-detalle-institucional.jpg) |
| Carla pulsa propietario Ana | Cuatro resultados legibles; excluye el resumen restringido; selección Ana conservada | Observado en navegador; sin captura seleccionada |
| Carla cierra; Ana ingresa y abre mine | Total ocho, primera página seis, con privada/borrador/archivada | [Propias](../../capturas/entrega-final/ef07-mis-iniciativas.jpg) |
| Ana abre privada propia y borrador propio | Detalles completos; conserva indicadores | [Privada](../../capturas/entrega-final/ef07-detalle-privado.jpg); borrador observado sin captura adicional |
| Ana abre archivada propia | Banco de alimentos conservada, con estado Archivada y sin editar/archivar | [Archivada](../../capturas/entrega-final/ef07-detalle-archivado.jpg) |
| Ana pulsa Siguiente en mine | URL page=2, dos tarjetas restantes, Página 2 de 2 y Siguiente deshabilitado | [Paginación](../../capturas/entrega-final/ef07-paginacion.jpg) |

La pausa entre el 4 y el 5 venció la primera sesión de Carla. Al retomar y navegar, React mostró «Tu sesión terminó» y regresó al catálogo público; no se contaron esos resultados como catálogo autenticado. Se repitió el ingreso. Por eso la limpieza exige dos sesiones revocadas (Carla/Ana) y una tercera de Carla vencida sin revocar mediante opción explícita; todas creadas después del inicio de la auditoría. No se amplió a una limpieza general de sesiones.

Nueve capturas originales JPEG, inspeccionadas y copiadas sin conversión, recorte ni edición. [SHA-256 de sus bytes](ef07-capturas-sha256.json). La comprobación visual muestra el producto; las respuestas HTTP y huellas SQL respaldan el servidor/persistencia. No se presentan pruebas automáticas como manuales ni se afirma haber comprobado los flujos pendientes.

## Diferencias encontradas y correcciones

1. **Collation:** CI_AI iguala Æ/AE, ø/o y ß/ss; Express las distingue. [Diagnóstico](ef07-collation-diagnostico.log). Se añadió tercera migración con tres columnas normalizadas/binarias y backfill explícito. Las dos originales quedaron intactas.
2. **Compilación del verificador:** faltaba el import de infraestructura. [Fallo](ef07-http-compilacion-inicial.log) y [build corregido](ef07-http-compilacion-import-corregido.log). Se había lanzado incorrectamente --no-build tras el fallo y ejecutado el stub anterior sin SQL: [salida no válida](ef07-ejecucion-inicial-no-valida.log), excluida de resultados aprobados.
3. **Preparación de sesión vencida:** CreatedAt igual a ExpiresAt violaba CK_Sessions_Dates. [Fallo](ef07-preparacion-fecha-inicial.log). Se corrigió la fecha de la fixture, conservando restricción y caso. Ese intento no ejecutó rutas HTTP; su limpieza sí pasó.
4. **Token de comparación:** el script guardaba SHA en hexadecimal, pero Express busca base64url. [Fallo de fixture](ef07-paridad-fallo-fixture.log). Se reutilizó hashToken real de Express, sin cambiar aserciones ni API.
5. **Orden y dos mensajes de query:** la primera comparación completa diagnosticó 106 coincidencias y cinco diferencias: tres de orden por título y dos textos de error. [Diferencias](ef07-paridad-diferencias-iniciales.log). Se conservaron los textos exactos de Express para overflow/extra. La conversión SQL UTF-8 de la columna produjo sustituciones por `?` aun cuando las constantes parecían funcionar: [diagnóstico de columna](ef07-orden-diagnostico-columna.log). Se descartó esa conversión y añadió la cuarta migración con bytes UTF-8 persistidos. No se cambió ninguna migración ya aplicada ni se ordenó en memoria. El comparador original terminó 111/111.
6. **Host sin SQL de infraestructura:** se configuró una clave de token efímera para Testing y se usó un bearer sintácticamente inválido en su caso 401, evitando consultar una conexión ficticia. Los tokens bien formados pero rechazados siguen cubiertos por los casos reales HTTP/SQL. Se conservaron las 18 aserciones del host y todas aprobaron.
7. **Portabilidad/pausa de UI:** estado privado en directorio temporal del sistema y opción estricta para una única sesión Carla vencida adicional. Build estricto y auditoría de limpieza aprobados. La instrucción vigente de Daniel permite corregir sin preguntar por cada corrección; los primeros ajustes se autorizaron cuando todavía regía el protocolo anterior.

Los logs intermedios de tercera migración y las cuatro lecturas anónimas iniciales se conservan como antecedentes, no como estado final de las bases ni sustituto de las 111 respuestas finales.

## Preservación y límites

Originales de las 14 tablas, excluyendo solo los cuatro derivados nuevos: Baseline mantuvo `E33D3D0B641C90D6D974B1C1E4FE72D3E6187FABBB3F0C7A66D953C158A97EE7` y Dev `345137C279FE43B8334E1DFA1F93D2EA387060B637774BE9CAE60984DBD2C60F`. Los hashes completos de esquema/datos cambian al añadir migraciones/columnas; se compararon nuevamente después de la cuarta y tras UI. Test/Baseline coinciden y Dev conserva su huella. Bases históricas sin cambios; las primeras tres migraciones aplicadas conservan sus bytes.

EF07 cubre IN03/IN04 y los casos contractuales de lecturas, DB05 de SELECT y DTO seguros; UI02 sigue parcial. No cubre creación/edición/archivo/borrado ni solicitudes/equipo/proyectos. La comparación no demuestra equivalencia de todo Unicode ni comportamiento bajo todas las carreras posibles; count y página son consultas separadas. Las búsquedas Contains y conteos correlacionados no son un benchmark de escalabilidad ni implican un índice de texto físico.

EF08 debe calcular los cuatro derivados mediante InitiativeSearch.Apply dentro de la escritura transaccional. No ejecutar HTTP sobre datos recién actualizados sin el backfill protegido. Las cinco respuestas escritas siguen en EF10 y la aceptación integral en EF15–17.

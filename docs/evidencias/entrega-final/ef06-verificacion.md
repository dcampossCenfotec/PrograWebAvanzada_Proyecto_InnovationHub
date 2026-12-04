# EF06 — catálogos y perfiles verificados

Fecha: 4 de diciembre de 2026. Base EF05 aecb999; incremento EF06 todavía sin commit. .NET SDK 10.0.404, EF/SQL Server reales; React existente con Vite en modo real. [Guía y comandos reproducibles](../../perfiles-catalogos-net.md).

## Resultados técnicos

| Caso y esperado | Observado | Evidencia |
| --- | --- | --- |
| Compilación API: cero advertencias/errores | PASS | [API](ef06-api-compilacion.log) |
| Compilación estricta final de verificador/helper | PASS, cero advertencias/errores | [verificador](ef06-verificador-compilacion.log), [helper final](ef06-ui-compilacion.log) |
| Catálogos: ocho categorías activas, 65 competencias activas paginadas 50+15, inactiva oculta | PASS; sin duplicados; búsquedas normalizadas/literales; página extrema vacía | [87 respuestas HTTP y aserciones SQL](ef06-http-sql.log) |
| Directorio: sesión, filtros combinados, orden y UUID textual, privacidad propia/terceros | PASS; 401/400/404 contractuales y email de tercero ausente, no null | [HTTP/SQL](ef06-http-sql.log) |
| PUT completo: campos, referencias, listas, límites e inmutables | PASS; 22 variantes inválidas sin cambios parciales; reordenar/vaciar y límites válidos persistidos | [HTTP/SQL](ef06-http-sql.log) |
| Fallo SQL deliberado en segunda fase: rollback total | PASS; campos/fecha/listas originales intactos; CHECK temporal retirado | [HTTP/SQL](ef06-http-sql.log) |
| DB05: filtros/orden/página/proyección ejecutados en SQL, sin N+1 | PASS; sesión + count + consulta, máximo tres comandos | [SQL sin valores de parámetros](ef06-sql-consulta.log) |
| Regresión auth e infraestructura/host | PASS 51 + 39 + 18; builds exitosos antes de ejecutar | [auth](ef06-auth-regresion.log), [HTTP](ef06-http-regresion.log), [host](ef06-host-regresion.log) |

El verificador final se ejecutó después de compilar correctamente y nuevamente con el helper visual incluido. No se considera el resultado inicial sustituto de ese orden de verificación.

## React real y capturas

Se preparó por API una cuenta sintética ef06.ui.8c3b26bf7ee4@example.test y 55 competencias temporales, con la API demo real en 5080 y React en localhost:5173. No se usaron mocks ni se publicaron iniciativas. El registro visual ya se verificó en EF05; aquí la cuenta se preparó por API y el ingreso/edición/recorrido se hicieron desde Chrome.

| Acciones y esperado | Observado | Captura real |
| --- | --- | --- |
| Ingresar, editar, guardar y recargar /perfil | PASS: perfil propio cargado, carrera y correo propio visibles tras recarga | [perfil recargado](../../capturas/entrega-final/ef06-perfil-recargado.jpg) |
| Agregar Desarrollo web/Intermedio, biografía e intereses; recargar | PASS: biografía, intereses y competencia persisten | [listas persistidas](../../capturas/entrega-final/ef06-perfil-listas.jpg) |
| Directorio q=Perfil + carrera exacta QA web avanzada | PASS: una tarjeta, carrera/competencia, sin correo | [filtros](../../capturas/entrega-final/ef06-directorio-filtrado.jpg) |
| Abrir perfil de Ana desde otra cuenta | PASS: solo datos públicos, sin correo/edición | [perfil tercero](../../capturas/entrega-final/ef06-perfil-publico.jpg) |
| /iniciativas/nueva: agregar competencia número 65 | PASS: «ZZ EF06 8c3b26bf7ee4 055» visible en competencias agregadas | [segunda página](../../capturas/entrega-final/ef06-competencia-pagina2.jpg) |
| Selector: buscar Ana, seleccionarla, después buscar Perfil | PASS del selector: conserva «Propietario seleccionado»; listado pendiente de EF07 muestra error real | [selector y límite](../../capturas/entrega-final/ef06-selector-propietario.jpg) |
| Cerrar sesión y abrir /perfil | PASS: redirige a /ingresar; ambas sesiones temporales revocadas en SQL | [verificación SQL posterior](ef06-ui-sql.log) |

Capturas obtenidas mediante CUA/Chrome, JPEG originales sin editar/convertir. [SHA-256](ef06-capturas-sha256.log). La primera escritura de biografía por accesibilidad no enfocó el textarea; se enfocó su área visible, se escribió y se volvió a guardar antes de recargar/verificar SQL. No se atribuyó ese intento fallido al servidor.

## Limpieza, aislamiento y límites

[Preparación](ef06-ui-preparacion.log), [comprobación SQL después de React](ef06-ui-sql.log), [limpieza](ef06-ui-limpieza.log). La prueba Test retira sus usuarios/sesiones/56 competencias y deja el seed; la visual retira su cuenta/sesiones/55 competencias exactas. [Huellas](ef06-huellas.log): Dev conserva 2107B975AE311D306DB8546371DFA0762A87FB807ADC2E4BF2F09DDD0BEB2315; Baseline/Test conservan 18CB07D7FE3C95C0363F7C946E0EE51D9065282CDF64804B1410A5E7D87C7E41.

Código de cliente, contrato, entidades, seed y dos migraciones no se modificaron. DB05/DT02 cuentan con evidencia de este incremento. AU06 queda parcial: perfil con competencia aprobado, formulario/envío de solicitud se comprueba al completar sus rutas. UI04 queda parcial: catálogo >50 en formulario y selector aprobados; persistencia de iniciativas y reinicio completo pertenecen a tareas siguientes.

Límite heredado: perfil/directorio cargan solo page=1,size=50; el formulario de iniciativas sí recorre todas las páginas. Se conserva el límite sin presentar la prueba del formulario como una prueba de todas las pantallas. No se cambia React ni la API para esconderlo. El listado/detalle autorizado de iniciativas sigue pendiente de EF07; no dar por aprobada la pantalla completa.

## Discrepancias y correcciones aprobadas

1. [Build inicial CS8602](ef06-verificador-compilacion-inicial.log): concatenación de páginas con Body nullable. Se ejecutó el ensamblado emitido aun con build fallido; fue un orden incorrecto. Se conserva el [resultado inicial de 87 respuestas](ef06-http-sql-inicial.log), sin usarlo como cierre. Daniel aprobó comprobaciones explícitas para ambos JSON, sin cambiar aserciones o API. El build estricto y la suite final pasaron después.
2. [Build inicial del helper CA1416](ef06-ui-compilacion-inicial.log): File.SetUnixFileMode sin guarda de plataforma. Se detuvo la ejecución del helper; Daniel autorizó únicamente comprobar !OperatingSystem.IsWindows(). [Build final](ef06-ui-compilacion.log) aprobado antes de preparar datos.

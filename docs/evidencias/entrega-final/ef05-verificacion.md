# Evidencia EF05 — registro y sesiones

Fecha: 4 de diciembre de 2026. Base: EF04 `e38c70f` más cambios EF05 sin commit. Verificaciones ejecutadas por el asistente; no atribuidas a pruebas manuales del usuario.

## Ejecución técnica

Servidor y verificador compilados sin errores/advertencias, con SDK/EF fijados. Restauración --locked-mode aprobada. Se verificaron **51 respuestas HTTP más aserciones SQL** con Kestrel/controladores/servicios reales y SQL Server en InnovationHub_Final_Test:

- Registro 201, Location, DTO mínimo, nombres recortados y valores iniciales; sesión iniciada y hash scrypt persistido.
- Campos inválidos, confirmación/términos, tipos de miembro, campos desconocidos, JSON roto, array y cuerpo ausente; 400 sin datos parciales.
- Correo normalizado duplicado: 409. Dos registros concurrentes dejan un único usuario y una sesión.
- Login válido crea un token diferente. Clave incorrecta, correo desconocido y usuario inactivo producen el mismo 401 INVALID_CREDENTIALS. Cuenta seed sin hash también rechazada.
- Me completo: email propio, null/listas, UUID y fechas UTC que coinciden con SQL. Sin hashes/salt/sesiones en las respuestas.
- Token ausente, alterado, malformado, revocado o de usuario inactivo: 401; vencido no revocado: SESSION_EXPIRED aunque la fila aún exista.
- SQL guarda HMAC-SHA-256 de 64 hex y ocho horas de duración. Se comprobó que no equivale a SHA-256 sin clave. Otro host con clave aleatoria distinta rechaza un token que el host original sigue aceptando.
- Logout con datos: 400, sesión conservada. Logout válido: 204 vacío; me y segundo logout: 401. La segunda sesión del mismo usuario sigue funcionando y la revocación queda en SQL.
- CHECK temporal sobre Sessions provoca un fallo SQL esperado: 500 INTERNAL_ERROR sin detalles; no queda usuario parcial. Constraint y datos efímeros retirados al terminar.
- El verificador terminó con seed original: cinco usuarios, cero sesiones y ningún hash demo en Test. No modificó Dev, Baseline ni bases históricas.

Comando ejecutado desde servidor-net:

```sh
dotnet run --project ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --no-build -- --confirm=InnovationHub_Final_Test
```

Logs: [compilación API](ef05-api-compilacion.log), [compilación verificador](ef05-auth-compilacion.log), [HTTP y SQL](ef05-auth-sql.log), [restauración bloqueada](ef05-restauracion.log) y [modelo sin cambios pendientes](ef05-modelo.log).

## React real y capturas

Se inició el React existente en modo real, base http://127.0.0.1:5080/api, y la API de producción con perfil demo. Navegación mediante Chrome y CUA, sin editar el cliente, interceptar respuestas ni mostrar tokens. Evidencia visual genuina:

| Captura | Acción y resultado observado |
| --- | --- |
| [Ingreso incorrecto](../../capturas/entrega-final/ef05-ingreso-invalido.jpg) | Mensaje de credenciales inválidas; permanece anónimo |
| [Sesión restaurada](../../capturas/entrega-final/ef05-sesion-restaurada.jpg) | Login válido, navegación a Inicio y recarga; conserva «Sesión de Verificación EF05» |
| [Cierre](../../capturas/entrega-final/ef05-cierre-sesion.jpg) | Cerrar sesión muestra confirmación y enlaces anónimos |
| [Registro real](../../capturas/entrega-final/ef05-registro-sesion.jpg) | Registro desde formulario React y recarga muestran «Sesión de Registro EF05» |

El envío del registro fue detenido inicialmente por la revisión automática al requerir aceptación de términos. Daniel autorizó explícitamente enviar esa cuenta sintética local y se completó después de esa autorización; no se eludió el bloqueo. No se guardaron credenciales en Chrome. Tras el último cierre, abrir /perfil sin sesión redirigió a /ingresar.

Límite previsto observado: la redirección posterior a registro/login abre /perfil y muestra el error de carga porque GET /users/{id} y GET /skills pertenecen a EF06. La autenticación está activa y se restaura correctamente; esto no demuestra que el perfil esté terminado. Las lecturas transitorias de iniciativas con Authorization se sustituyen en EF07. No se implementaron rutas fuera de EF05 para ocultar esos pendientes.

La comprobación [UI→SQL](ef05-ui-sql.log) confirmó dos cuentas sintéticas con hashes y **tres sesiones revocadas** (preparación, ingreso y registro), y las eliminó en una transacción restringida a esos IDs/correos. No se conservaron cuentas o credenciales de prueba utilizables.

## Regresión, aislamiento y rúbrica

Regresión sin SQL: [39 casos HTTP](ef05-http-regresion.log) y [18 de host principal/paridad](ef05-host-regresion.log), todos aprobados. No se repitieron después de cambios exclusivamente al verificador/documentación.

Huellas posteriores, verificadas tras las limpiezas:

| Base | SHA-256 de esquema/filas/historial |
| --- | --- |
| Final_Dev | 2107B975AE311D306DB8546371DFA0762A87FB807ADC2E4BF2F09DDD0BEB2315 |
| Final_Test | 18CB07D7FE3C95C0363F7C946E0EE51D9065282CDF64804B1410A5E7D87C7E41 |
| Final_Baseline | 18CB07D7FE3C95C0363F7C946E0EE51D9065282CDF64804B1410A5E7D87C7E41 |

Coinciden con los estados previos conservados por EF04; Test/Baseline siguen idénticos. Ver logs [Dev](ef05-huella-demo.log), [Test](ef05-huella-test.log), [Baseline](ef05-huella-baseline.log).

Cobertura AU01–AU06 y credenciales/login de DB02; contribuye a criterios 3, 6, 7 y 8 (capas, records, validación y auth/secretos). No marca completos los criterios generales de CRUD/perfiles ni las respuestas escritas/capturas finales de EF10/16. La comparación completa con Express se realiza en EF15.

La revisión de archivos detectó que las capturas JPEG tenían extensión .png. Daniel autorizó renombrarlas a .jpg y actualizar enlaces; se conservaron los bytes originales sin conversión ni edición.

ConnectionStrings, Demo:Password y Token:Key están fuera de Git. El protector usa realmente la clave y sus valores no se imprimen. Entidades, migraciones, HasData, cliente y contrato se conservaron sin cambios. No hubo discrepancias funcionales que requirieran corregir código durante esta ejecución; el registro UI requirió confirmación explícita y la corrección de extensiones se autorizó por separado.

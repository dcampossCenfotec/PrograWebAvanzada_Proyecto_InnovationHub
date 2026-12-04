# Autenticación .NET — EF05

## Estado y rutas

Se implementaron registro, ingreso, consulta propia y revocación. React y `docs/api-contract.md` conservan su código/contenido. No se incorporó Identity, JWT, cookies ni Swagger.

| Operación | Resultado esperado |
| --- | --- |
| POST /api/auth/register | 201, Location /api/users/{id}, data con user/accessToken/expiresAt; inicia sesión |
| POST /api/auth/login | 200, la misma forma de sesión; cada acceso emite un token nuevo |
| GET /api/auth/me | 200, perfil propio completo con email, listas ordenadas y null contractuales |
| POST /api/auth/logout | 204 vacío; revoca únicamente la sesión actual |

Register acepta firstName 2–60, lastName 2–80, memberType, email válido de hasta 254, password 10–128 con letra y número, confirmación igual y termsAccepted=true. Recorta nombres/correo y normaliza correo para buscar/evitar duplicados. La contraseña conserva espacios. Login requiere correo válido y contraseña no vacía. Campos desconocidos/inmutables o tipos erróneos producen 400. Los cinco memberType contractuales están admitidos.

Login incorrecto/desconocido/inactivo responde el mismo 401 INVALID_CREDENTIALS. Se realiza una comparación scrypt incluso para correo desconocido o cuenta sin hash. Registro duplicado normalizado produce 409 EMAIL_ALREADY_EXISTS respaldado por el índice único SQL, también en concurrencia. Usuario y sesión se insertan en la misma unidad de trabajo EF; un fallo SQL al crear la sesión revierte ambos INSERT.

Las rutas protegidas usan `Authorization: Bearer <token>`, con la sintaxis estricta de Express. Token ausente, alterado, malformado, revocado o usuario inactivo: 401 AUTHENTICATION_REQUIRED. Una sesión vencida no revocada: 401 SESSION_EXPIRED aunque su fila siga en SQL. Logout con campos en el cuerpo: 400; cuerpo omitido, objeto o array vacío conservan la compatibilidad existente. Repetir logout con el token revocado: 401. Las consultas extra de auth se mantienen ignoradas como en Express; no son filtros de un listado.

## Configuración privada

Preparar SQL y cuentas siguiendo [datos SQL finales](datos-sql-entrega-final.md). EF04 ya dejó los hashes utilizables de Ana, Luis, Carla, Elena y Diego; este último permanece inactivo.

Claves requeridas, solo en User Secrets:

| Clave | Uso |
| --- | --- |
| ConnectionStrings:InnovationHub | Conexión SQL privada; el perfil final selecciona el catálogo en memoria |
| Demo:Password | Inicialización/verificación de hashes demo; no restablece claves existentes |
| Token:Key | Base64 de 32–128 bytes secretos, utilizada en HMAC-SHA-256 para resolver tokens |

Si falta Token:Key, dentro de servidor-net:

```sh
python3 scripts/configure-token-key.py
```

Pide escribir CONFIGURAR, genera 48 bytes aleatorios y guarda la clave por stdin sin mostrarla. **Ejecutarlo nuevamente rota la clave e invalida el uso de las sesiones anteriores**; no hacerlo en cada arranque. Reiniciar la API tras un cambio. La ausencia/formato inválido se rechaza al resolver el servicio de tokens; health por sí solo no valida secretos ni conexión SQL. Nunca recolectar `user-secrets list` como evidencia.

Arranque desde servidor-net:

```sh
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet run --no-build --launch-profile http -- --final-database=demo
```

Esperado: build sin advertencias y API en http://127.0.0.1:5080. Los endpoints no migran ni inicializan bases automáticamente. No levantar Express en ese puerto para estas pruebas.

Desde cliente, sin editar código ni .env:

```sh
npm ci --cache /private/tmp/innovation-hub-npm-cache
VITE_API_MODE=real VITE_API_BASE_URL=http://127.0.0.1:5080/api npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

Abrir **http://localhost:5173** para coincidir con Client:Origin actual. Si se abre mediante 127.0.0.1, configurar privadamente ese origen exacto en la API. Reiniciar Vite al cambiar variables. Las variables del comando prevalecen sobre el ambiente local; no confundir mock con el servidor real.

## Recorrido real y resultado esperado en este incremento

1. Abrir /ingresar y enviar correo válido con clave incorrecta: permanece anónimo y muestra «El correo o la contraseña no son válidos.».
2. Ingresar con cuenta activa/clave local: aparece «Sesión de …» y Cerrar sesión. El token queda en sessionStorage mediante el cliente existente; no capturarlo.
3. Navegar a Inicio y recargar la misma pestaña: AuthProvider consulta /auth/me y conserva la identidad.
4. Cerrar sesión: aparece «Cerraste sesión correctamente.» y vuelven los enlaces Ingresar/Registrarse. Abrir /perfil sin sesión redirige a /ingresar.
5. Registrar una cuenta sintética válida desde /registro: aparece su identidad, se crea usuario con scrypt y una sesión SQL; al recargar mantiene la sesión y al cerrar la revoca.

**Límite previsto:** Login/registro redirigen a /perfil, cuya carga adicional necesita GET /users/{id} y GET /skills. Esas rutas se implementan en EF06. En EF05 el encabezado ya muestra la sesión válida, pero la pantalla de perfil muestra «No fue posible cargar el perfil / No se encontró el recurso solicitado». Esto no se presenta como perfil aprobado ni se oculta mediante mock; navegar a Inicio permite comprobar la sesión hasta completar EF06. Las lecturas transitorias de iniciativas todavía rechazan Authorization y se sustituyen en EF07.

Actualización EF06: el límite de carga anterior se resolvió añadiendo GET /users/{id}, GET /skills y PUT /users/me. El perfil ya fue editado, guardado y recargado desde React contra SQL real; ver [guía EF06](perfiles-catalogos-net.md) y [evidencia](evidencias/entrega-final/ef06-verificacion.md). Se conserva el párrafo anterior como resultado de EF05.

## Capas e interfaces para las siguientes tareas

| Archivo/interfaz | Responsabilidad |
| --- | --- |
| Controllers/AuthController.cs | Cuatro acciones, constructor DI, estado/Location; sin DbContext |
| Servicios/IAuthService (AuthService.cs) | Validación, registro/login, perfil propio y regla de cuerpo de logout |
| Servicios/ISessionService (SessionService.cs) | Resolver token/sesión/usuario activo y revocar con UPDATE condicional |
| Infraestructura/RequireSessionAttribute.cs | Filtro de autorización reutilizable; traduce resultado y carga actor |
| Servicios/CurrentActor, SessionActor | Actor scoped con UserId/SessionId; no entidad ni estado global |
| Servicios/SessionTokenProtector.cs | Token aleatorio de 32 bytes y HMAC de 64 hex con Token:Key |
| Servicios/PasswordComparison.cs | Hash dummy compartido para comparar accesos desconocidos |
| Servicios/UserProjection.cs | Proyección SQL de OwnUserDto con listas ordenadas y fechas |
| Dtos/AuthDtos.cs | Records separados para entradas, sesión, usuario propio y competencias |

EF06 reutiliza CurrentActor/RequireSession y las proyecciones. Las rutas con sesión opcional de EF07 pueden usar ISessionService.AuthenticateAsync solo si Authorization está presente; un encabezado inválido se rechaza, no se trata como visitante. No acceder a entidades desde el controlador ni crear otro formato de errores.

## Verificación reproducible

El verificador requiere una base **Final_Test limpia con las dos migraciones**, cinco usuarios seed sin hashes y cero sesiones. Rechaza actividad ajena antes de escribir; no borra Dev ni reconstruye bases automáticamente. Si necesitas preparar Test desde cero, usar las operaciones guardadas reset-test/migrate de la guía SQL con su confirmación exacta, nunca borrar Dev.

Dentro de servidor-net:

```sh
dotnet restore ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --locked-mode
dotnet build ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --no-build -- --confirm=InnovationHub_Final_Test
```

Esperado: 51 respuestas HTTP verificadas y aserciones SQL adicionales, cero fallos. Usa Kestrel/controladores/servicios reales, SQL real y la clave privada; no mocks de persistencia. Incluye dos registros concurrentes y un CHECK temporal que causa un fallo SQL esperado para probar rollback. El CHECK y las filas nuevas se limpian en finally. Si falla, detenerse, conservar evidencia y explicar esperado/observado antes de corregir.

Las pruebas de infraestructura siguen disponibles con sus comandos EF03; no ejecutarlas de nuevo sin un cambio/fallo que lo justifique. La [evidencia EF05](evidencias/entrega-final/ef05-verificacion.md) enlaza logs, capturas reales y huellas SQL posteriores.

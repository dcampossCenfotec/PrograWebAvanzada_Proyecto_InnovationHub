# Catálogos y perfiles .NET — EF06

Estado: implementación y comprobaciones HTTP/SQL/React completadas el 4 de diciembre de 2026. [Evidencia y capturas](evidencias/entrega-final/ef06-verificacion.md). React, contrato HTTP, modelo y migraciones conservados.

## Rutas y resultados esperados

| Ruta | Acceso y resultado |
| --- | --- |
| GET /api/categories | Pública; 200 data con categorías activas, sin pagination |
| GET /api/skills | Pública; 200 data + pagination; q/page/size; size máximo 50 |
| GET /api/users | Sesión; directorio activo, sin propiedad email; filtros q/skill/career/availability, page/size/sort/order |
| GET /api/users/{id} | Sesión; propio incluye email, tercero omite completamente esa propiedad; activo inexistente/inactivo 404 |
| PUT /api/users/me | Sesión; 200 con perfil propio actualizado; reemplaza las nueve propiedades editables y ambas listas |

Sin sesión, las rutas de usuarios responden 401 AUTHENTICATION_REQUIRED. Query desconocida, repetida o inválida: 400 INVALID_QUERY. Campos desconocidos/inmutables, tipo incorrecto o validación de perfil: 400 VALIDATION_ERROR. No se cambia email, id, fechas, contraseña ni avatar desde PUT. Cada respuesta usa records; ninguna entidad o hash se serializa.

PUT exige firstName, lastName, memberType, career, bio, interests, availability, portfolioUrl y skills. Los opcionales de texto pueden enviarse como null; listas vacías borran sus relaciones. Se recortan textos; se conserva el orden de intereses y competencias. Admite hasta 15 intereses únicos de 1–40 caracteres y 20 competencias únicas, activas/existentes con nivel basic/intermediate/advanced. Nombres 2–60/2–80, carrera null o 2–120, biografía null o 1–600, portafolio null o URL HTTP(S) hasta 2048. Tipos y disponibilidades son los enums del contrato.

La búsqueda de competencias normaliza tildes/mayúsculas. La búsqueda de usuarios ignora mayúsculas y conserva tildes; q busca en cada campo individual (nombre, apellido, carrera, biografía o interés), no concatena nombre y apellido. Career es coincidencia exacta sin distinguir mayúsculas. Los filtros se combinan con AND.

## Capas y persistencia

CatalogsController/UsersController reciben ICatalogService/IUsersService por constructor y traducen resultados. RequireSession carga CurrentActor para las rutas privadas. ProfileValidation y ContractQuery conservan validaciones/envelopes compartidos. UserProjection separa salida pública y propia; solo el email null de UserProfileDto se omite, sin alterar otros null contractuales.

Las lecturas usan AsNoTracking, Where/OrderBy/Skip/Take/Select antes de ToListAsync. Count y consulta se ejecutan secuencialmente sobre el contexto scoped; las listas relacionadas se proyectan en una consulta, sin N+1. El desempate usa UUID textual para evitar el orden distinto de uniqueidentifier. Páginas posteriores al total devuelven vacío sin convertir un offset extremo a int.

La actualización carga la entidad con tracking y listas, modifica campos y llama SaveChangesAsync. Primero retira posiciones previas y luego inserta listas nuevas; ambas fases están dentro de una transacción. Un CHECK SQL temporal en la prueba demuestra que un fallo de la segunda fase revierte campos, fecha y relaciones. No hay migraciones nuevas.

## Arranque y verificación

Usar la configuración privada y arranque de la [guía auth](autenticacion-net.md) y las bases de la [guía SQL](datos-sql-entrega-final.md). API http://127.0.0.1:5080, React http://localhost:5173. No modificar .env ni usar mock como evidencia de .NET.

Desde servidor-net, con Final_Test limpia (cinco migraciones vigentes tras EF08, cinco usuarios sin hashes y cero sesiones):

```sh
dotnet restore ../pruebas/servidor-net-perfiles/InnovationHub.VerificacionPerfiles.csproj --locked-mode
dotnet build ../pruebas/servidor-net-perfiles/InnovationHub.VerificacionPerfiles.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-perfiles/InnovationHub.VerificacionPerfiles.csproj --no-build -- --confirm=InnovationHub_Final_Test
```

Ejecutar run únicamente si build terminó con código 0. Esperado: 87 respuestas HTTP comprobadas y aserciones SQL, catálogo activo de 65 competencias durante la prueba, limpieza del seed original al finalizar. El verificador levanta Kestrel con controladores/servicios/SQL reales; no necesita el host demo ni simula persistencia. Introduce y retira un CHECK exclusivamente en Final_Test. Rechaza actividad ajena antes de escribir.

## Recorrido visual reproducible (macOS, base demo limpia)

El helper visual prepara datos efímeros y verifica su persistencia; las interacciones se realizan en el navegador real. API demo y Vite deben estar levantados. Desde servidor-net:

```sh
mkdir -p /private/tmp/innovation-hub-ef06
dotnet run --project ../pruebas/servidor-net-perfiles/InnovationHub.VerificacionPerfiles.csproj --no-build -- --ui-fixture=prepare --confirm=InnovationHub_Final_Dev
```

Esperado: imprime correo sintético y nombre de la última competencia; crea 55 competencias activas y una cuenta de prueba, y revoca la sesión de preparación. No imprime token ni secretos privados. El estado temporal queda fuera de Git en /private/tmp/innovation-hub-ef06/ui-state.json. La clave local desechable de esa cuenta está en UiProfileFixture.cs; no es la contraseña demo ni una credencial personal.

1. Ingresar con esa cuenta; esperado /perfil cargado y correo propio de solo lectura.
2. Establecer carrera «QA web avanzada», biografía «Perfil verificado desde React con SQL real.», intereses «pruebas, web» y Desarrollo web/Intermedio. Guardar: esperado «Perfil guardado correctamente». Recargar: todos los cambios permanecen.
3. Abrir /usuarios, buscar q=Perfil y carrera exacta QA web avanzada. Esperado una tarjeta con carrera, disponibilidad y competencia; sin correo. q=Perfil EF06 no coincide porque la búsqueda no concatena nombre y apellido.
4. Abrir el perfil de Ana desde el directorio. Esperado datos públicos, intereses y competencias; sin correo ni controles de edición.
5. Abrir /iniciativas/nueva, agregar «ZZ EF06 <nonce> 055», la competencia número 65. Esperado aparece en Competencias agregadas: el formulario recorrió la segunda página. **No publicar**; creación corresponde a EF08. Descartar al salir.
6. En /iniciativas buscar propietario Ana, seleccionarla, buscar Perfil. Esperado mantiene «Propietario seleccionado». Durante EF06 el listado todavía mostraba recurso no encontrado y solo se verificó el selector. EF07 ya implementa el catálogo: ver su [guía](iniciativas-consultas-net.md).
7. Cerrar sesión y abrir /perfil. Esperado redirección a /ingresar. Ejecutar verify, después cleanup:

```sh
dotnet run --project ../pruebas/servidor-net-perfiles/InnovationHub.VerificacionPerfiles.csproj --no-build -- --ui-fixture=verify --confirm=InnovationHub_Final_Dev
dotnet run --project ../pruebas/servidor-net-perfiles/InnovationHub.VerificacionPerfiles.csproj --no-build -- --ui-fixture=cleanup --confirm=InnovationHub_Final_Dev
```

Esperado verify confirma campos/listas en SQL y dos sesiones revocadas; cleanup elimina exclusivamente datos del estado temporal y devuelve cinco usuarios, diez competencias, cero sesiones. Guardar evidencia antes de limpiar. No borrar una demo con actividad propia ni usar reset-test sobre Dev. Comparar la huella demo antes/después con la operación fingerprint de la guía SQL.

## Límites que continúan

ProfilePages y UserDirectoryPage cargan solo las primeras 50 competencias del cliente heredado. El formulario de iniciativas sí recorre totalPages y fue verificado con 65. No se presenta la prueba del formulario como carga completa del perfil/directorio. Resolver este límite exige una decisión sobre la restricción de conservar React; no se cambió el cliente ni se excedió size=50 en la API.

Archivo/eliminación de iniciativas (EF09), solicitudes/equipo (EF12–14), formulario de solicitud con la competencia recién guardada y paridad exhaustiva (EF15) siguen pendientes. Guardar una competencia en el perfil deja sus datos listos, pero no demuestra todavía el flujo completo de solicitud AU06.

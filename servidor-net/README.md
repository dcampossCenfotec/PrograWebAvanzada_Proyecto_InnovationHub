# Innovation Hub — Servidor ASP.NET Core

## 1. Descripción

Implementación de la API REST de Innovation Hub mediante ASP.NET Core, Entity Framework Core y SQL Server.

El servidor corresponde a la entrega final del curso SOFT-12 — Programación Web Avanzada de la Universidad CENFOTEC.

Integrantes:

- Daniel Campos Sánchez.
- Francisco José Torres Sandoval.

La implementación conserva el contrato HTTP definido durante el Avance 2 y permite utilizar el cliente React existente mediante la configuración de su URL base.

## 2. Alcance funcional

La migración contempla 24 operaciones funcionales y un health check.

| Módulo | Operaciones |
| --- | ---: |
| Autenticación | 4 |
| Usuarios y catálogos | 5 |
| Iniciativas | 7 |
| Solicitudes | 6 |
| Membresías | 2 |
| Total | 24 |

Los CRUD seleccionados son iniciativas y solicitudes de participación.

Se utiliza autorización completa.

La conversión de iniciativas en proyectos, el listado y el detalle de proyectos permanecen fuera del alcance migrado.

## 3. Tecnologías

- C#.
- .NET SDK 10.0.404.
- ASP.NET Core Web API.
- Entity Framework Core 10.0.15.
- SQL Server.
- LINQ.
- Inyección de dependencias.
- User Secrets.
- Python 3 para asistentes de configuración.

Las versiones se encuentran fijadas en global.json, los manifiestos de herramientas y los archivos de bloqueo correspondientes.

## 4. Estructura

```text
servidor-net/
├── Controllers/
├── Datos/
│   └── Configuraciones/
├── Dtos/
├── Infraestructura/
├── Migrations/
├── Modelos/
├── Servicios/
├── scripts/
├── Properties/
├── Program.cs
├── appsettings.json
└── global.json
```

### Responsabilidades

| Componente | Responsabilidad |
| --- | --- |
| Program.cs | Inicialización y configuración del host |
| Controllers | Recepción HTTP y traducción de resultados |
| Datos | DbContext y configuración relacional |
| Modelos | Entidades persistentes |
| Dtos | Records de entrada y salida |
| Servicios | Validaciones y lógica de negocio |
| Infraestructura | Middleware, autenticación, CORS y errores |
| Migrations | Evolución del esquema SQL |
| scripts | Configuración y verificaciones automatizadas |

Los controladores no utilizan directamente DbContext.

## 5. Infraestructura HTTP

El servidor reutiliza los componentes transversales implementados durante EF03.

- ContractApi.
- ContractControllerBase.
- ContractErrorMiddleware.
- JsonBodyMiddleware.
- OriginGuardMiddleware.
- ServiceResult.
- ServiceError.
- CurrentActor.
- RequireSessionAttribute.
- OptionalSessionAttribute.

Las respuestas respetan el formato definido en el contrato.

### Respuesta satisfactoria

```json
{
  "data": {}
}
```

### Respuesta de error

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Revisa los campos indicados.",
    "fields": {}
  }
}
```

Se conserva la serialización camelCase, UUID públicos y fechas UTC con precisión de milisegundos.

Los errores internos no deben revelar trazas de pila, credenciales ni detalles de SQL Server.

## 6. Servicios principales

### Servicios desarrollados en EF01–EF11

| Servicio | Responsabilidad |
| --- | --- |
| HealthService | Disponibilidad HTTP |
| AuthService | Registro e inicio de sesión |
| SessionService | Autenticación y revocación |
| CatalogService | Categorías y competencias |
| UsersService | Directorio y perfiles |
| InitiativeQueriesService | Consultas de iniciativas |
| InitiativeWritesService | Creación y modificación |
| InitiativeRemovalService | Archivado y eliminación |

### Servicios incorporados en EF12–EF14

El servicio RequestsService concentra las operaciones relacionadas con solicitudes y membresías.

La organización mediante clases parciales separa las consultas, escrituras, decisiones y operaciones de membresía.

| Componente | Responsabilidad |
| --- | --- |
| RequestsService | Listados y detalle |
| RequestsService.Writes | Envío, edición y cancelación |
| RequestsService.Transactions | Transacciones y coordinación concurrente |
| RequestsService.Decisions | Aceptación y rechazo |
| RequestsService.Members | Listado y retiro de integrantes |
| ParticipationValidation | Validaciones de consulta |
| RequestWriteValidation | Validaciones de creación y actualización |
| RequestDecisionValidation | Validaciones de decisión |

Los servicios son registrados mediante inyección de dependencias.

Las operaciones utilizan Entity Framework Core y consultas asincrónicas.

## 7. Instalación

Desde servidor-net:

```bash
dotnet --version
dotnet tool restore
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet ef --version
```

La compilación debe finalizar correctamente.

No ejecutar una versión anterior del ensamblado después de una compilación fallida.

## 8. SQL Server

Se requiere una instancia accesible de SQL Server.

El proyecto permite utilizar una instancia local o un contenedor Docker.

Configuración habitual:

| Parámetro | Valor |
| --- | --- |
| Host | localhost |
| Puerto | 1433 |
| Base demo | InnovationHub_Final_Dev |
| Base de referencia | InnovationHub_Final_Baseline |
| Base de pruebas | InnovationHub_Final_Test |

La cadena de conexión se administra privadamente.

### Configuración mediante User Secrets

```bash
python scripts/configure-local-connection.py
python scripts/configure-final-demo.py
```

Si todavía no existe Token:Key:

```bash
python scripts/configure-token-key.py
```

Secretos utilizados:

- ConnectionStrings:InnovationHub.
- Demo:Password.
- Token:Key.

No almacenar sus valores en appsettings.json, archivos versionados, logs ni capturas.

Regenerar la clave del token invalida las sesiones anteriores.

## 9. Migraciones

Se conservan cinco migraciones de Entity Framework Core.

| Migración | Finalidad |
| --- | --- |
| 20261113021734_InicialUsuariosIniciativas | Núcleo de usuarios e iniciativas |
| 20261113035919_AgregarSolicitudesEquiposProyectos | Solicitudes, equipos y proyectos |
| 20261204233733_InitiativeSearchIndex | Datos derivados de búsqueda |
| 20261205000907_InitiativeTitleSortKey | Ordenamiento compatible |
| 20261207034529_ExpandInitiativeTagKey | Ampliación de claves de etiquetas |

Las migraciones anteriores no se modifican después de haberse aplicado.

Las operaciones del CRUD de solicitudes reutilizan las tablas y restricciones existentes.

### Inicialización de la base demo

```bash
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=check

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=migrate

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=demo

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=verify-demo
```

La inicialización utiliza datos de prueba y contraseñas configuradas mediante secretos.

La operación migrate ejecuta también el procedimiento de actualización de datos derivados.

El arranque normal no ejecuta automáticamente migraciones ni inicialización.

## 10. Ejecución del servidor

```bash
dotnet run --no-build --launch-profile http -- --final-database=demo
```

Dirección:

http://127.0.0.1:5080

Health check:

```bash
curl http://127.0.0.1:5080/api/health
```

El health check no constituye por sí solo una comprobación de conectividad SQL.

## 11. CORS

El origen predeterminado del cliente es:

http://localhost:5173

Si se requiere otro origen, configurar Client:Origin de forma explícita.

No utilizar políticas permisivas de origen como sustituto de la configuración correcta.

## 12. Autenticación y autorización

Se utilizan tokens opacos Bearer, compatibles con el cliente del Avance 2.

Las contraseñas se protegen mediante scrypt.

La protección de tokens almacenados utiliza HMAC-SHA-256.

Cada sesión dispone de:

- Identificador.
- Usuario relacionado.
- Hash del token.
- Fecha de creación.
- Fecha de expiración.
- Fecha de revocación cuando corresponda.

El token original no se almacena como texto recuperable en SQL.

Las rutas protegidas utilizan RequireSession.

Las rutas que admiten visitantes utilizan OptionalSession conforme al contrato.

CurrentActor representa el actor de la petición y tiene alcance scoped.

La autorización comprueba identidad, propiedad, visibilidad y reglas de transición.

## 13. Endpoints de autenticación

| Método | Ruta |
| --- | --- |
| POST | /api/auth/register |
| POST | /api/auth/login |
| GET | /api/auth/me |
| POST | /api/auth/logout |

## 14. Endpoints de usuarios y catálogos

| Método | Ruta |
| --- | --- |
| GET | /api/categories |
| GET | /api/skills |
| GET | /api/users |
| GET | /api/users/{id} |
| PUT | /api/users/me |

Los DTOs de perfiles protegen la información privada y evitan exponer hashes o datos internos.

## 15. Endpoints de iniciativas

| Método | Ruta |
| --- | --- |
| GET | /api/initiatives |
| GET | /api/initiatives/mine |
| GET | /api/initiatives/{id} |
| POST | /api/initiatives |
| PUT | /api/initiatives/{id} |
| POST | /api/initiatives/{id}/archive |
| DELETE | /api/initiatives/{id} |

Las consultas aplican visibilidad, filtros, ordenamiento y paginación antes de materializar resultados.

La creación y actualización administran las relaciones mediante transacciones.

El archivado conserva el historial.

La eliminación se restringe cuando existe historial protegido.

## 16. Endpoints de solicitudes — EF12 y EF13

### Listar solicitudes

```http
GET /api/requests?scope=mine
```

```http
GET /api/requests?scope=received
```

Scope es obligatorio.

- mine: solicitudes enviadas por el usuario.
- received: solicitudes dirigidas a iniciativas propias.

Parámetros admitidos:

| Parámetro | Finalidad |
| --- | --- |
| scope | Alcance |
| initiativeId | Iniciativa |
| state | Estado |
| skill | Competencia ofrecida |
| role | Rol |
| from | Fecha inicial |
| to | Fecha final |
| page | Página |
| size | Tamaño |
| sort | Ordenamiento |
| order | Dirección |

La autorización se aplica antes del conteo y la paginación.

### Consultar detalle

```http
GET /api/requests/{id}
```

El acceso está limitado al solicitante y al propietario de la iniciativa.

### Crear solicitud

```http
POST /api/initiatives/{id}/requests
```

Ejemplo de estructura:

```json
{
  "message": "Puedo colaborar con las actividades del equipo.",
  "offeredSkillId": "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa3",
  "role": "Desarrollo",
  "availability": "medium"
}
```

El identificador de competencia debe corresponder a una competencia válida y activa del perfil del actor.

El servidor determina el identificador de la solicitud, el solicitante, las fechas y el estado inicial.

Resultado esperado: HTTP 201 con Location.

### Editar solicitud

```http
PUT /api/requests/{id}
```

Utiliza los cuatro campos editables del contrato.

Solo el solicitante puede modificar una solicitud pendiente.

### Cancelar solicitud

```http
POST /api/requests/{id}/cancel
```

No recibe cuerpo.

La cancelación conserva la solicitud y cambia su estado a cancelled.

Un nuevo intento crea otro registro.

## 17. Decisiones y membresías — EF14

### Aceptar solicitud

```http
POST /api/requests/{id}/decision
```

```json
{
  "decision": "accepted",
  "comment": "Bienvenido al equipo."
}
```

### Rechazar solicitud

```json
{
  "decision": "rejected",
  "comment": "La colaboración no se ajusta a las necesidades actuales."
}
```

Solo el propietario de la iniciativa puede tomar una decisión.

La aceptación genera una membresía activa y un evento joined.

El rechazo devuelve membership con valor null.

### Listar miembros

```http
GET /api/initiatives/{id}/members
```

Admite filtros por competencia, rol, ordenamiento y paginación según el contrato.

Devuelve únicamente membresías activas.

La visibilidad depende de las reglas de acceso a la iniciativa.

### Retirar miembro

```http
DELETE /api/initiatives/{id}/members/{userId}
```

La operación está reservada al propietario.

El retiro cambia el periodo a retired, registra RetiredAt y genera el evento correspondiente.

No elimina el periodo ni el historial.

Resultado esperado: HTTP 204.

## 18. Reglas de concurrencia

Las operaciones de escritura sobre solicitudes y membresías reutilizan la revisión de la iniciativa.

El servicio incrementa y guarda Revision antes de modificar relaciones dependientes.

La revisión original actúa como token de concurrencia.

La transacción agrupa los cambios asociados con:

- Solicitud.
- Iniciativa.
- Membresía.
- Evento de membresía.

Si una operación incompatible modifica primero el recurso, la segunda debe obtener un conflicto contractual sin dejar cambios parciales.

### Restricciones SQL

| Restricción | Propósito |
| --- | --- |
| UX_Requests_Pending | Evitar solicitudes pendientes duplicadas |
| UX_Memberships_Active | Evitar membresías activas duplicadas |
| FK compuesta de origen | Garantizar correspondencia entre solicitud, iniciativa y solicitante |
| Índice de evento por tipo | Evitar eventos de ingreso o retiro duplicados para el mismo periodo |

Las comprobaciones del servicio complementan las restricciones de la base.

## 19. Entity Framework y DTOs

Las entidades se representan mediante clases.

Los DTOs se representan mediante records.

Se utilizan:

- AsNoTracking para consultas de lectura.
- Where para filtros SQL.
- Select para proyección.
- LongCountAsync para totales.
- Skip y Take para paginación.
- ToListAsync para materialización.
- FindAsync para recuperación de entidades.
- SaveChangesAsync para persistencia.
- BeginTransactionAsync para operaciones atómicas.

Las entidades no se devuelven directamente al cliente.

No se exponen PasswordHash, TokenHash, Revision ni campos derivados internos.

## 20. Pruebas históricas

| Incremento | Resultado registrado |
| --- | --- |
| EF03 | 39 HTTP/configuración y 18 de host |
| EF04 | Reconstrucción, restricciones e idempotencia SQL |
| EF05 | 51 HTTP/SQL |
| EF06 | 87 HTTP/SQL |
| EF07 | 111 HTTP/SQL y 111 comparaciones |
| EF08 | 100 HTTP/SQL y 94 comparaciones |
| EF09 | 79 HTTP/SQL y 73 comparaciones |

Las evidencias originales permanecen en docs/evidencias/entrega-final.

## 21. Verificación contractual EF15

Desde servidor-js:

```bash
npm ci
```

Desde servidor-net:

```bash
dotnet build --no-restore --warnaserror

node --check scripts/verify-participation-contract.mjs

node scripts/verify-participation-contract.mjs --confirm=InnovationHub_Final_Test
```

Resultado reportado durante EF15:

```text
OK EF15: 102 comprobaciones ejecutadas
```

La suite ejecuta escenarios funcionales contra Express/MongoDB y ASP.NET Core/SQL Server.

Incluye validaciones de autenticación, solicitudes, estados, permisos, membresías y operaciones concurrentes contempladas en el script.

La suite no constituye una demostración matemática de ausencia de condiciones de carrera.

La base Test es desechable. No utilizarla si contiene información que deba conservarse.

Auditoría complementaria:

[ef15-auditoria-solicitudes.sql](../pruebas/ef15-auditoria-solicitudes.sql)

## 22. Integración EF16

Se ejecutaron verificaciones sobre React en modo real.

Resultados reportados:

- 23 de 23 comprobaciones principales.
- 13 de 13 comprobaciones complementarias.
- 18 de 18 fragmentos de código contrastados.
- Persistencia SQL.
- Verificación del tráfico HTTP.
- Visibilidad y autorización.
- Comparación Git.
- Limpieza de fixtures.

Evidencias:

- [Guía EF16](../docs/ef16-integracion.md)
- [Capturas](../docs/capturas/entrega-final/ef16/20261209200848-e2ea/)
- [Evidencias finales](../docs/evidencias/entrega-final/)

## 23. Solución de problemas

| Problema | Acción |
| --- | --- |
| SDK incompatible | Instalar la versión fijada en global.json |
| Error de conexión SQL | Verificar contenedor, puerto, credenciales y User Secrets |
| Login incorrecto | Comprobar inicialización y contraseña demo |
| HTTP 401 | Revisar vigencia y validez de la sesión |
| HTTP 403 | Revisar propiedad, identidad y visibilidad |
| HTTP 409 | Revisar estado, duplicados o concurrencia |
| Error CORS | Utilizar el origen exacto configurado |
| React no utiliza .NET | Verificar VITE_API_MODE y VITE_API_BASE_URL |
| No existen tablas | Aplicar las migraciones mediante el perfil correspondiente |

## 24. Limitaciones y antecedentes

Se conservan los hallazgos históricos de lint y dependencias de EF11.

No se consideran resueltos sin una comprobación posterior.

El catálogo de competencias conserva las limitaciones de carga de algunas pantallas heredadas.

Las operaciones de proyectos no están incluidas en el alcance migrado.

Las pruebas de una copia limpia posterior a los últimos cambios y la publicación de la etiqueta entrega-3 deben registrarse como parte de EF17.

## 25. Documentación

- [README principal](../README.md)
- [Contrato HTTP](../docs/api-contract.md)
- [Modelo relacional](../docs/modelo-datos.md)
- [Datos SQL](../docs/datos-sql-entrega-final.md)
- [Autenticación](../docs/autenticacion-net.md)
- [Perfiles y catálogos](../docs/perfiles-catalogos-net.md)
- [Consultas de iniciativas](../docs/iniciativas-consultas-net.md)
- [Escrituras de iniciativas](../docs/iniciativas-escrituras-net.md)
- [Archivado y eliminación](../docs/iniciativas-archivo-net.md)
- [Respuestas académicas](../docs/respuestas.md)
- [Instalación final](../docs/instalacion-entrega-final.md)

La versión histórica de este README permanece disponible en:

[Servidor .NET recibido de Daniel — EF11](https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub/blob/90a98950ec7b3f5002aea1f6b753aef1171ba1a3/servidor-net/README.md)

---

Daniel Campos Sánchez — EF01 a EF11.

Francisco José Torres Sandoval — EF12 a EF17.

Universidad CENFOTEC — 2026.

# Respuestas — Entrega final Innovation Hub

**Universidad CENFOTEC**  
**Curso:** SOFT-12 — Programación Web Avanzada  
**Profesor:** Álvaro Cordero Peña  
**Integrantes:** Daniel Campos Sánchez y Francisco José Torres Sandoval.

## Alcance

La migración comprende autenticación, iniciativas, solicitudes de participación y las operaciones auxiliares necesarias para utilizar ambos CRUD desde el cliente React del Avance 2.

Se conserva el servidor Express y el contrato HTTP original. El nuevo servidor utiliza ASP.NET Core, Entity Framework Core y SQL Server, con autorización por identidad, propiedad y visibilidad.

Las evidencias históricas de EF05–EF10 corresponden al bloque implementado por Daniel. Las verificaciones y capturas nuevas del CRUD de solicitudes deben quedar registradas separadamente en EF15 y EF16.

---

## Pregunta 1. Arquitectura del servidor .NET

### Recorrido de una solicitud de participación

Una petición POST /api/initiatives/{id}/requests comienza en el cliente React, que envía los datos en JSON y el token Bearer de la sesión.

El filtro RequireSession valida el token y proporciona la identidad del usuario autenticado mediante CurrentActor. Si la sesión no es válida, la operación termina con HTTP 401.

### Controlador

Archivo: [RequestsController.Writes.cs](../servidor-net/Controllers/RequestsController.Writes.cs).

```csharp
var result = await requests.CreateAsync(
    id,
    actor.Require().UserId,
    input,
    ContractQuery.Read(Request),
    ct
);
```

El controlador recibe el identificador de la iniciativa, el DTO de creación y los parámetros de consulta.

Su responsabilidad consiste en traducir la petición HTTP a una llamada del servicio. El controlador no consulta SQL Server ni determina por sí mismo las reglas del dominio.

Cuando el servicio confirma la creación, FromResult construye la respuesta HTTP 201 con el encabezado Location correspondiente.

### Servicio

Archivo: [RequestsService.Writes.cs](../servidor-net/Servicios/RequestsService.Writes.cs).

```csharp
context.ParticipationRequests.Add(request);

await context.SaveChangesAsync(ct);

var dto = await ProjectRequestAsync(request.Id, ct);

return ServiceResult<
    ParticipationRequestDto>.Success(dto);
```

Antes de ejecutar este fragmento, el servicio valida los campos, comprueba la existencia de la iniciativa, la competencia ofrecida, la identidad del solicitante, el estado y las reglas de participación.

El servicio evita que una persona solicite participar en su propia iniciativa, que existan solicitudes pendientes duplicadas o que un miembro activo vuelva a solicitar participación.

La revisión de la iniciativa se actualiza dentro de la transacción para coordinar las escrituras concurrentes.

### DbContext

Archivo: [InnovationHubContext.cs](../servidor-net/Datos/InnovationHubContext.cs).

```csharp
public DbSet<ParticipationRequest> ParticipationRequests => Set<ParticipationRequest>();
public DbSet<Membership> Memberships => Set<Membership>();
public DbSet<MembershipEvent> MembershipEvents => Set<MembershipEvent>();
```

El DbContext representa la unidad de trabajo de Entity Framework. Mantiene el seguimiento de las entidades y proporciona acceso a las tablas mediante DbSet.

### Transacción

Archivo: [RequestsService.Transactions.cs](../servidor-net/Servicios/RequestsService.Transactions.cs).

```csharp
await using var transaction =
    await context.Database.BeginTransactionAsync(ct);

var result = await operation();

if (!result.IsSuccess)
    return result;

await transaction.CommitAsync(ct);
```

El servicio confirma la transacción únicamente cuando obtiene un resultado satisfactorio. Si ocurre un error antes de confirmar, la disposición de la transacción revierte los cambios pendientes.

### Respuesta

El DTO de salida contiene la representación pública de la solicitud, no la entidad persistida.

El recorrido completo es:

React → filtro de sesión → controlador → servicio → DbContext → SQL Server → DTO → respuesta HTTP → React.

Esta separación permite modificar la tecnología de persistencia sin trasladar sus detalles al cliente.

La creación de iniciativas utiliza el mismo patrón arquitectónico. Como evidencia histórica, EF08 documenta la publicación realizada desde React:

![Publicación de iniciativa, evidencia EF08](capturas/entrega-final/ef08-react-publicada.jpg)

---

## Pregunta 2. Entity Framework Core

### Relaciones entre tablas

Una solicitud pertenece a una iniciativa, identifica al usuario solicitante y referencia la competencia ofrecida.

La relación entre Initiative y ParticipationRequest es uno a muchos: una iniciativa puede recibir múltiples solicitudes, pero cada solicitud pertenece a una sola iniciativa.

Archivo: [20261113035919_AgregarSolicitudesEquiposProyectos.cs](../servidor-net/Migrations/20261113035919_AgregarSolicitudesEquiposProyectos.cs).

```csharp
table.ForeignKey(
    name: "FK_ParticipationRequests_Initiatives_InitiativeId",
    column: x => x.InitiativeId,
    principalTable: "Initiatives",
    principalColumn: "Id",
    onDelete: ReferentialAction.Restrict);
```

La clave foránea impide almacenar solicitudes que referencien una iniciativa inexistente. El comportamiento Restrict protege la información relacionada frente a eliminaciones incompatibles.

Archivo: [ParticipationRequest.cs](../servidor-net/Modelos/ParticipationRequest.cs).

```csharp
public Guid InitiativeId { get; set; }
public Guid ApplicantId { get; set; }
public Guid OfferedSkillId { get; set; }
```

Las claves representan relaciones con otras tablas. Las propiedades de navegación Initiative, Applicant y OfferedSkill permiten expresar estas relaciones en consultas LINQ.

El DbContext registra las entidades mediante DbSet y aplica las configuraciones del modelo durante OnModelCreating.

### Consulta de solicitudes

Archivo: [RequestsService.cs](../servidor-net/Servicios/RequestsService.cs).

```csharp
var source = context.ParticipationRequests.AsNoTracking();

source = input.Scope == "mine"
    ? source.Where(r => r.ApplicantId == actorId)
    : source.Where(r => r.Initiative.OwnerId == actorId);
```

El filtro mine selecciona solicitudes del usuario autenticado. El filtro received selecciona solicitudes de iniciativas cuyo propietario es ese usuario.

Entity Framework traduce el acceso a Initiative.OwnerId a una consulta relacional sobre las tablas correspondientes.

El código utiliza IQueryable, por lo que Where construye la consulta sin materializar inmediatamente todas las filas.

Posteriormente, LongCountAsync obtiene el total autorizado. Skip, Take y Select definen la página y su representación antes de ejecutar ToListAsync.

El SQL esperado incluye SELECT, JOIN cuando se requieren datos relacionados, WHERE con parámetros y ORDER BY con OFFSET/FETCH para paginación.

Esta descripción corresponde a la traducción esperada. El SQL exacto de solicitudes debe comprobarse durante las pruebas reales, sin presentar una consulta estimada como una captura del motor.

### Actualización y seguimiento de cambios

Archivo: [RequestsService.Transactions.cs](../servidor-net/Servicios/RequestsService.Transactions.cs).

```csharp
initiative.Revision = checked(initiative.Revision + 1);
initiative.UpdatedAt = now;

await context.SaveChangesAsync(ct);
```

Al recuperar una entidad con FindAsync, Entity Framework mantiene su identidad y valores originales en el ChangeTracker.

Cuando se modifican sus propiedades, EF identifica las diferencias al ejecutar SaveChangesAsync y genera el UPDATE correspondiente.

La propiedad Revision se configura como token de concurrencia. EF incorpora su valor original a la condición WHERE para detectar si otro proceso modificó previamente la iniciativa.

Si la fila no puede actualizarse por un conflicto de concurrencia, se produce DbUpdateConcurrencyException.

La implementación reutiliza el mecanismo que ya existía para editar iniciativas. El SQL histórico capturado en EF08 demuestra la condición de concurrencia:

```sql
WHERE [Id] = @p8 AND [Revision] = @p9;
```

Fuente: [SQL capturado durante EF08](evidencias/entrega-final/ef08-escritura.sql).

La transacción permite que la modificación de la iniciativa, solicitud, membresía y evento se confirme como una unidad lógica.

Si falla uno de los efectos, no deben persistir resultados parciales.

![Persistencia de relaciones después de editar una iniciativa](capturas/entrega-final/ef08-react-edicion-relaciones.jpg)

---

## Pregunta 3. DTO

### Entidad, entrada y salida

La entidad ParticipationRequest representa los datos persistidos por Entity Framework.

Archivo: [ParticipationRequest.cs](../servidor-net/Modelos/ParticipationRequest.cs).

```csharp
public Guid Id { get; set; }
public Guid InitiativeId { get; set; }
public Guid ApplicantId { get; set; }
public Guid OfferedSkillId { get; set; }
public required string Message { get; set; }
public required string Role { get; set; }
public required string Availability { get; set; }
public required string State { get; set; }
```

La entidad contiene también fechas, comentario de decisión y propiedades de navegación.

Sin embargo, crear una solicitud no requiere que el cliente controle todos esos campos.

### DTO de entrada

Archivo: [RequestWriteDtos.cs](../servidor-net/Dtos/RequestWriteDtos.cs).

```csharp
public sealed record CreateRequestDto(
    JsonElement Message,
    JsonElement OfferedSkillId,
    JsonElement Role,
    JsonElement Availability
) : RequestWriteDto(
    Message,
    OfferedSkillId,
    Role,
    Availability
);
```

La entrada acepta únicamente los cuatro campos editables del contrato.

JsonElement permite preservar el tipo JSON original y distinguir un campo inválido de un texto válido. El conversor identifica las propiedades desconocidas y el servicio genera los errores de validación correspondientes.

UpdateRequestDto mantiene una representación independiente para la actualización.

### DTO de salida

Archivo: [ParticipationRequestDtos.cs](../servidor-net/Dtos/ParticipationRequestDtos.cs).

```csharp
public sealed record ParticipationRequestDto(
    Guid Id,
    RequestInitiativeDto Initiative,
    RequestPersonDto Applicant,
    string Message,
    SkillDto OfferedSkill,
    string Role,
    string Availability,
    string State,
    string? DecisionComment,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? DecidedAt
);
```

### Diferencias

| Campo | Motivo |
| --- | --- |
| Id | Lo genera el servidor. |
| InitiativeId | Se obtiene de la ruta y se representa mediante ID y título en la salida. |
| ApplicantId | Se obtiene de la sesión, no del cuerpo enviado por el cliente. |
| OfferedSkillId | Se valida como referencia y se devuelve con el nombre de la competencia. |
| State | Lo determina el servidor mediante las reglas de transición. |
| DecisionComment | Solo cambia durante una decisión autorizada. |
| Fechas | Las administra el servidor. |
| Navegaciones | Permanecen como detalles internos de persistencia. |

La conversión ocurre mediante Projection dentro de RequestsService. La expresión Select obtiene las propiedades necesarias y construye el DTO.

Devolver directamente las entidades podría exponer identificadores internos, relaciones, información personal y campos que no forman parte del contrato.

También podría provocar ciclos de serialización entre entidades relacionadas.

La separación entre entrada, entidad y salida evita que el cliente pueda imponer estados o identificadores que corresponden al servidor.

Como evidencia de la aplicación previa de esta separación, el siguiente resumen de iniciativa restringida omite información no autorizada:

![Proyección restringida de iniciativa, EF07](capturas/entrega-final/ef07-resumen-restringido.jpg)

---

## Pregunta 4. Records

### Records utilizados

Archivo: [ParticipationRequestDtos.cs](../servidor-net/Dtos/ParticipationRequestDtos.cs).

```csharp
public sealed record RequestInitiativeDto(
    Guid Id,
    string Title
);

public sealed record RequestPersonDto(
    Guid Id,
    string FirstName,
    string LastName
);
```

Se utilizan records porque estos objetos representan datos transportados entre capas y no entidades que deban modificarse constantemente.

En una declaración posicional de record class, el compilador genera un constructor, propiedades con acceso init, mecanismos de igualdad por valor, Deconstruct y una representación ToString, entre otras operaciones.

A diferencia de una clase convencional que no redefine su igualdad, dos instancias de un mismo record pueden compararse por los valores de sus componentes.

Las propiedades posicionales con init se establecen durante la construcción o inicialización y no se modifican posteriormente mediante una asignación convencional.

La expresión with permite crear otra representación basada en una existente.

Esta inmutabilidad no es necesariamente profunda: si un record contiene una referencia a una colección mutable, el contenido de esa colección todavía puede cambiar.

En nuestro caso, RequestInitiativeDto y RequestPersonDto contienen valores simples y cadenas, lo que facilita tratar sus datos como representaciones estables.

### Por qué las entidades son clases

Archivo: [ParticipationRequest.cs](../servidor-net/Modelos/ParticipationRequest.cs).

ParticipationRequest es una clase con identidad persistente, propiedades mutables y relaciones de navegación.

Entity Framework necesita realizar seguimiento de esa entidad a través de su clave primaria y detectar cambios en propiedades como State, Role, UpdatedAt y DecisionComment.

Los DTO no deben sustituir las entidades rastreadas. Crear nuevas instancias de una entidad con la misma clave podría interferir con el mecanismo de identidad del DbContext.

Por este motivo, separamos las clases que representan persistencia de los records que representan mensajes de entrada y salida.

---

## Pregunta 5. Comparación de servidores y bases de datos

### Operación comparada: crear una iniciativa

Esta operación ya existía en Express durante el Avance 2 y fue migrada a ASP.NET Core en el bloque de Daniel.

### Express y MongoDB

Archivo: [initiatives.controller.js](../servidor-js/src/controllers/initiatives.controller.js).

```javascript
async createInitiative(request, response, next) {
  try {
    const result = await service.createInitiative(request.auth.user, request.body)
    const dto = toInitiativeDto(result)
    response.location(`/api/initiatives/${dto.id}`).status(201).json({ data: dto })
  } catch (error) { next(error) }
},
```

Express utiliza middleware, controladores, servicios y repositorios configurados explícitamente.

El controlador obtiene el usuario autenticado desde request.auth, llama al servicio, transforma los datos y construye la respuesta HTTP.

### ASP.NET Core y SQL Server

Archivo: [InitiativesController.cs](../servidor-net/Controllers/InitiativesController.cs).

```csharp
[RequireSession,HttpPost]
public async Task<ActionResult<DataResponse<InitiativeDto>>> Create(CreateInitiativeDto input,CancellationToken cancellationToken)
{
    var result=await writes.CreateAsync(actor.Require().UserId,input,cancellationToken);
    return FromResult(result,StatusCodes.Status201Created,result.Value is {} value?$"/api/initiatives/{value.Id}":null);
}
```

ASP.NET Core proporciona inyección de dependencias, descubrimiento de controladores, model binding y filtros.

Estas características reducen parte de la configuración manual que implementamos mediante módulos y factories en Express.

Sin embargo, todavía debemos construir las reglas de negocio y adaptar las respuestas al contrato existente. El framework no determina automáticamente los permisos ni los estados válidos de nuestro dominio.

### Relación entre iniciativas y competencias

Archivo: [initiative.models.js](../servidor-js/src/models/initiative.models.js).

```javascript
skillIds: {
  type: [{ type: String, match: uuidPattern }],
  required: true,
  validate: (values) => values.length >= 1 && values.length <= 10 && new Set(values).size === values.length,
},
```

MongoDB almacena las referencias de competencias en un array dentro del documento de la iniciativa.

La colección skills conserva los nombres de las competencias. El servicio verifica las referencias y el DTO construye la representación solicitada.

En SQL Server utilizamos la tabla intermedia InitiativeSkills.

Archivo: [InitiativeSkill.cs](../servidor-net/Modelos/InitiativeSkill.cs).

```csharp
public sealed class InitiativeSkill
{
    public Guid InitiativeId { get; set; }
    public Guid SkillId { get; set; }
    public int Position { get; set; }
    public Initiative Initiative { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
```

La tabla intermedia establece la relación muchos a muchos mediante claves foráneas y una clave primaria compuesta. Position permite conservar el orden.

### Ventajas y costos

| MongoDB | SQL Server |
| --- | --- |
| Representación flexible de documentos. | Esquema explícito mediante tablas. |
| Arrays integrados en el documento. | Relaciones normalizadas. |
| Referencias controladas por la aplicación. | Integridad referencial mediante claves foráneas. |
| Cambios de estructura flexibles. | Evolución del esquema mediante migraciones. |
| Transacciones mediante sesiones MongoDB. | Transacciones y seguimiento mediante EF Core. |

En MongoDB, las relaciones entre colecciones requieren comprobaciones explícitas en la aplicación.

En SQL Server, las claves y restricciones proporcionan garantías adicionales de integridad. Entity Framework permite expresar consultas relacionales con LINQ y realizar actualizaciones a partir del seguimiento de entidades.

El costo de la migración consiste en modelar las relaciones, mantener las migraciones y resolver diferencias de tipos, búsquedas y ordenamientos entre motores.

No consideramos que un motor sea universalmente superior al otro: cada uno presenta ventajas dependiendo del dominio y los patrones de acceso.

La conservación del contrato permite utilizar React independientemente de cuál servidor atienda las rutas migradas.

Las comparaciones históricas de iniciativas están documentadas en:

- [EF08: paridad de creación y edición](evidencias/entrega-final/ef08-paridad.log).
- [EF09: paridad de archivo y eliminación](evidencias/entrega-final/ef09-paridad.log).

![Formulario React conservado durante la migración](capturas/entrega-final/ef08-react-formulario.jpg)

---

## Evidencias y verificación final

Las imágenes incluidas corresponden a las capturas auténticas previamente obtenidas por Daniel.

La cobertura adicional de solicitudes, decisiones y membresías debe demostrarse mediante la ejecución real de EF15, la auditoría SQL y el recorrido React documentado en EF16.

No se presentan capturas simuladas ni resultados de pruebas que todavía no se hayan ejecutado.

<!-- EF16-COMPLEMENTO:BEGIN -->
## Evidencias complementarias EF16 — ejecución final

Ejecución 20261209200848-e2ea; complemento UTC 2026-12-09T20:36:23.386Z. 23/23 comprobaciones originales registradas en resultado.json, más 13 comprobaciones complementarias aprobadas. Se verificaron filas SQL reales, tráfico del navegador, visibilidades y comparación Git. Los 18 fragmentos de las cinco respuestas conservan su contenido SHA-256. Proyectos/GitHub quedan fuera del alcance migrado. Ver [informe EF16](evidencias/entrega-final/ef16-complemento.md).

- [Catálogo](capturas/entrega-final/ef16/20261209200848-e2ea/01-api-real.png)
- [Registro](capturas/entrega-final/ef16/20261209200848-e2ea/02-registro.png)
- [Perfil](capturas/entrega-final/ef16/20261209200848-e2ea/03-perfil.png)
- [Creación](capturas/entrega-final/ef16/20261209200848-e2ea/05-iniciativa-creada.png)
- [Edición](capturas/entrega-final/ef16/20261209200848-e2ea/07-iniciativa-editada.png)
- [Eliminación](capturas/entrega-final/ef16/20261209200848-e2ea/08-iniciativa-eliminada.png)
- [Aceptación](capturas/entrega-final/ef16/20261209200848-e2ea/13-solicitud-aceptada.png)
- [Equipo](capturas/entrega-final/ef16/20261209200848-e2ea/15-equipo-estimacion-superada.png)
- [Archivo](capturas/entrega-final/ef16/20261209200848-e2ea/19-iniciativa-archivada.png)
- [Persistencia SQL (informe de salida real)](capturas/entrega-final/ef16/20261209200848-e2ea/24-persistencia-sql.png)
- [Tráfico HTTP real (informe CDP)](capturas/entrega-final/ef16/20261209200848-e2ea/25-network-cdp.png)
- [Visibilidad restringida](capturas/entrega-final/ef16/20261209200848-e2ea/30-restringida-ajena-403.png)
- [Visibilidad privada](capturas/entrega-final/ef16/20261209200848-e2ea/32-privada-propietaria-200.png)

- No hay huellas de las 14 tablas tomadas antes del recorrido original; no se afirma igualdad histórica. Sesiones de Ana/Luis/Carla no identificadas individualmente se preservaron.
- Evidencia de red obtenida por CDP y captura del catálogo; no es una captura de la interfaz DevTools.
- EF09: las operaciones principales de archivo/borrado están cubiertas en la ejecución EF16 original; no se ejecutó el helper histórico prepare/verify/cleanup ni su comprobación de huellas.
- No se reinició API/navegador para una prueba adicional completa UI04; no se ejecutó el flujo de proyectos/GitHub, fuera del alcance migrado.
- Los hashes verifican vigencia de los 18 extractos, no implican revisión semántica exhaustiva de las cinco respuestas.
<!-- EF16-COMPLEMENTO:END -->

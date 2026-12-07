# Respuestas — entrega final Innovation Hub

Implementación documentada: ASP.NET Core/EF Core/SQL Server del bloque de Daniel hasta EF09; referencia publicada 7d846d6. CRUD elegidos: iniciativas (A) y solicitudes de participación (B). El bloque de solicitudes lo continúa Francisco; estas respuestas usan la creación de iniciativa, que ya funciona, en lugar de describir código futuro.

La aclaración comunicada por Daniel sustituye la defensa por estas respuestas con capturas. Los fragmentos siguientes pertenecen al repositorio y están identificados por archivo. Las capturas enlazadas son auténticas de EF07/EF08, con su procedencia indicada; no se afirma que se hayan obtenido capturas EF09. El acceso al navegador está temporalmente bloqueado, como registra la [evidencia EF09](evidencias/entrega-final/ef09-verificacion.md). El texto y los fragmentos deberán contrastarse nuevamente con el código final en EF16.

## 1. Arquitectura: crear una iniciativa

Seguimos POST /api/initiatives, una operación real del CRUD A. React envía JSON y Bearer al host configurado en su ambiente. Program registra el DbContext, servicios y controladores mediante AddContractApi/MapControllers; configura CORS y la política JSON/errores. RequireSession valida la sesión y deja el actor scoped; una petición sin token recibe 401 antes del servicio de dominio. El controlador recibe sus servicios por constructor y no consulta SQL:

**F01. [servidor-net/Controllers/InitiativesController.cs](../servidor-net/Controllers/InitiativesController.cs#L20)** (extracto).

```csharp
[RequireSession,HttpPost]
public async Task<ActionResult<DataResponse<InitiativeDto>>> Create(CreateInitiativeDto input,CancellationToken cancellationToken)
{
    var result=await writes.CreateAsync(actor.Require().UserId,input,cancellationToken);
    return FromResult(result,StatusCodes.Status201Created,result.Value is {} value?$"/api/initiatives/{value.Id}":null);
}
```

CreateInitiativeDto representa la entrada. InitiativeWritesService valida tipos/límites/campos y después las referencias activas a categoría/competencias. Obtiene el propietario del actor autenticado, no del body; genera UUID/fechas, estado published y los derivados internos. Crea la entidad Initiative, las relaciones ordenadas y el periodo/evento inicial del propietario dentro de una transacción:

**F02. [servidor-net/Servicios/InitiativeWritesService.cs](../servidor-net/Servicios/InitiativeWritesService.cs#L30)** (extracto).

```csharp
    context.Initiatives.Add(initiative);context.Memberships.Add(membership);
    context.MembershipEvents.Add(new MembershipEvent {Id=Guid.NewGuid(),MembershipId=membership.Id,ActorId=actorId,Type="joined",OccurredAt=now});
    await context.SaveChangesAsync(cancellationToken);
    var response=await queries.GetAsync(initiative.Id.ToString(),new Dictionary<string,string[]>(),actorId,cancellationToken);
    if(!response.IsSuccess)return response; // Dispose revierte; no confirmar sin representación del agregado.
    await transaction.CommitAsync(cancellationToken);return response;
}
```

Add registra las entidades como Added; SaveChangesAsync ejecuta INSERT y restricciones SQL. InnovationHubContext es la unidad de trabajo y contiene los DbSet; Modelos representa las tablas. El servicio consulta el agregado recién guardado mediante IInitiativeQueriesService, lo proyecta a InitiativeDto y solo entonces confirma la transacción. Un fallo revierte también sus relaciones. De vuelta, el controlador traduce ServiceResult a 201, Location y {data:...}; validación y errores usan el formato contractual. Finalmente React muestra la publicación. Así quedan separadas traducción HTTP, reglas, persistencia y representación.

**F03. [servidor-net/Datos/InnovationHubContext.cs](../servidor-net/Datos/InnovationHubContext.cs#L15)** (extracto).

```csharp
public DbSet<Initiative> Initiatives => Set<Initiative>();
public DbSet<InitiativeSkill> InitiativeSkills => Set<InitiativeSkill>();
```

La representación de salida se muestra completa en la respuesta 3. Resultado real: [publicación desde React](capturas/entrega-final/ef08-react-publicada.jpg), [relaciones guardadas](capturas/entrega-final/ef08-react-relaciones.jpg) y [100 comprobaciones HTTP/SQL](evidencias/entrega-final/ef08-http-sql.log). Son capturas de EF08, reutilizadas para explicar esta misma operación, no capturas nuevas de EF09.

![Publicación real de la iniciativa desde React sobre .NET/SQL, captura EF08](capturas/entrega-final/ef08-react-publicada.jpg)

## 2. Entity Framework: relación, consulta y actualización

Una iniciativa requiere varias competencias y una competencia puede aparecer en muchas iniciativas. En SQL se resuelve mediante InitiativeSkills(InitiativeId, SkillId, Position), sin copiar el nombre de la competencia. La migración crea una PK compuesta, dos FK y un CHECK de posición:

**F05. [servidor-net/Migrations/20261113021734_InicialUsuariosIniciativas.cs](../servidor-net/Migrations/20261113021734_InicialUsuariosIniciativas.cs#L216)** (extracto).

```csharp
    table.PrimaryKey("PK_InitiativeSkills", x => new { x.InitiativeId, x.SkillId });
    table.CheckConstraint("CK_InitiativeSkills_Position", "[Position] BETWEEN 0 AND 9");
    table.ForeignKey(
        name: "FK_InitiativeSkills_Initiatives_InitiativeId",
        column: x => x.InitiativeId,
        principalTable: "Initiatives",
        principalColumn: "Id",
        onDelete: ReferentialAction.Cascade);
    table.ForeignKey(
        name: "FK_InitiativeSkills_Skills_SkillId",
        column: x => x.SkillId,
        principalTable: "Skills",
        principalColumn: "Id",
        onDelete: ReferentialAction.Restrict);
});
```

La FK a Initiative tiene cascade para sus filas intermedias; la FK a Skill es restrictiva para no borrar un catálogo referenciado. La configuración agrega posición única por iniciativa. Las entidades conservan propiedades de navegación, y el DbContext registra InitiativeSkills, Initiatives y Skills; OnModelCreating aplica sus configuraciones y seed. La clase intermedia es:

**F06. [servidor-net/Modelos/InitiativeSkill.cs](../servidor-net/Modelos/InitiativeSkill.cs#L3)** (extracto).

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

El listado compone filtros/autorización sobre IQueryable. Su proyección usa la relación y produce SkillDto con ID/nombre, conservando Position:

**F08. [servidor-net/Servicios/InitiativeQueriesService.cs](../servidor-net/Servicios/InitiativeQueriesService.cs#L95)** (extracto).

```csharp
private static IQueryable<ReadRow> Project(IQueryable<ReadScope> rows,bool detail)=>rows.Select(r=>new ReadRow(
    r.Entry.Id,r.Entry.Title,r.Entry.Type,r.Entry.Summary,new CategoryDto(r.Entry.Category.Id,r.Entry.Category.Name),
    r.Entry.InitiativeSkills.OrderBy(s=>s.Position).Select(s=>new SkillDto(s.SkillId,s.Skill.Name)).ToArray(),
```

Where, OrderBy, Select, Skip y Take construyen la expresión; no cargan por sí solos todas las filas. LongCountAsync ejecuta una consulta de total autorizado. ToListAsync ejecuta la página; EF traduce filtros, orden, OFFSET/FETCH y relaciones a SQL. AsSingleQuery materializa las colecciones proyectadas en una consulta de datos, sin una consulta por iniciativa. ToDto completa capacidades y espacios después de materializar, sin otro acceso a la base:

**F07. [servidor-net/Servicios/InitiativeQueriesService.cs](../servidor-net/Servicios/InitiativeQueriesService.cs#L59)** (extracto).

```csharp
    var data=input.Page.Offset>=total?[]:await Project(ordered.Skip(checked((int)input.Page.Offset)).Take(input.Page.Size),false)
        .AsSingleQuery().ToListAsync(cancellationToken);
    return ServiceResult<PagedResponse<InitiativeDto>>.Success(new(data.Select(ToDto).ToArray(),CatalogService.Pagination(input.Page,total)));
}
```

El [SQL realmente capturado](evidencias/entrega-final/ef07-consultas.sql) incluye COUNT_BIG, subconsultas EXISTS/COUNT, JOIN a categorías/competencias y página ordenada; sus parámetros no son concatenación de entrada. Las [111 comprobaciones](evidencias/entrega-final/ef07-http-sql.log) verifican filtros/páginas y ausencia de N+1.

En UpdateAsync se carga una Initiative con tracking y listas. EF conserva valores originales, detecta cambios respecto de ellos y marca las propiedades modificadas. El código cambia campos, fecha y revisión antes de guardar:

**F09. [servidor-net/Servicios/InitiativeWritesService.cs](../servidor-net/Servicios/InitiativeWritesService.cs#L59)** (extracto).

```csharp
initiative.UpdatedAt=SessionService.UtcNow(clock);initiative.Revision=checked(initiative.Revision+1);
InitiativeSearch.Apply(initiative,value.Tags);
// Escribir la revisión común antes de tocar relaciones: las otras transiciones
// deben competir por la misma fila. EF incluye Revision original en WHERE.
await context.SaveChangesAsync(cancellationToken);
```

El [UPDATE capturado](evidencias/entrega-final/ef08-escritura.sql) incluye la revisión original en WHERE:

**F10. [docs/evidencias/entrega-final/ef08-escritura.sql](../docs/evidencias/entrega-final/ef08-escritura.sql#L18)** (extracto).

```sql
UPDATE [Initiatives] SET [PublicSearchText] = @p0, [Revision] = @p1, [SearchText] = @p2, [Title] = @p3, [TitleNormalized] = @p4, [TitleSortKey] = @p5, [UpdatedAt] = @p6, [Visibility] = @p7
OUTPUT 1
WHERE [Id] = @p8 AND [Revision] = @p9;
```

Si no afecta la fila esperada, EF produce un conflicto de concurrencia; no sobrescribe la revisión ganadora. Los siguientes SaveChangesAsync reemplazan listas dentro de la misma transacción, y CommitAsync confirma el conjunto. AsNoTracking en consultas de lectura evita mantener ese seguimiento cuando no se pretende editar. Evidencia visual de persistencia: [edición recargada](capturas/entrega-final/ef08-react-editada.jpg) y [listas/fechas conservadas](capturas/entrega-final/ef08-react-edicion-relaciones.jpg).

![Relaciones y fecha conservadas tras editar y recargar, captura EF08](capturas/entrega-final/ef08-react-edicion-relaciones.jpg)

## 3. DTO: entidad, entrada y salida de la misma ruta

En POST /api/initiatives la entidad persistida es Initiative. Este extracto muestra identidad, propietario y campos del dominio; el archivo también tiene estado, fechas, Revision, cuatro derivados internos y navegaciones:

**F11. [servidor-net/Modelos/Initiative.cs](../servidor-net/Modelos/Initiative.cs#L5)** (extracto).

```csharp
public Guid Id { get; set; }
public Guid OwnerId { get; set; }
public required string Title { get; set; }
public required string Type { get; set; }
public required string Summary { get; set; }
public required string Description { get; set; }
public required string Problem { get; set; }
public required string Beneficiaries { get; set; }
public required string CategoryId { get; set; }
```

La entrada es el siguiente record, que comparte sus once campos con InitiativeWriteDto y tiene un conversor JSON local:

**F12. [servidor-net/Dtos/InitiativeWriteDtos.cs](../servidor-net/Dtos/InitiativeWriteDtos.cs#L15)** (extracto; solo se distribuyen sus argumentos en líneas).

```csharp
public sealed record CreateInitiativeDto(JsonElement Title,
    JsonElement Type,
    JsonElement Summary,
    JsonElement Description,
    JsonElement Problem,
    JsonElement Beneficiaries,
    JsonElement CategoryId,
    JsonElement SkillIds,
    JsonElement EstimatedMembers,
    JsonElement Visibility,
    JsonElement Tags):InitiativeWriteDto(Title,
    Type,
    Summary,
    Description,
    Problem,
    Beneficiaries,
    CategoryId,
    SkillIds,
    EstimatedMembers,
    Visibility,
    Tags);
```

JsonElement conserva ausencia/null/tipo original para acumular los mismos errores de Express; no convierte números a texto silenciosamente. InitiativeWriteValidation obtiene después un record interno con string/Guid[]/int ya validados. IsObject/UnknownFields son metadatos del conversor, no campos que el cliente pueda imponer. PUT usa UpdateInitiativeDto separado y exige el mismo conjunto editable completo.

La salida es otro record, no la entidad:

**F13. [servidor-net/Dtos/InitiativeDtos.cs](../servidor-net/Dtos/InitiativeDtos.cs#L10)** (extracto).

```csharp
public sealed record InitiativeDto(Guid Id,string Title,string Type,string Summary,CategoryDto Category,
    SkillDto[] Skills,int EstimatedMembers,int MemberCount,int AvailableSpaces,string Visibility,string State,
    InitiativeAccessDto Access,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] InitiativeOwnerDto? Owner,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string[]? Tags,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? CreatedAt,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] DateTimeOffset? UpdatedAt,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Description,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Problem,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? Beneficiaries);
```

Las diferencias tienen un propósito concreto:

| Campos | Entrada, persistencia y salida |
| --- | --- |
| Título/tipo/resumen/descripción/problema/beneficiarios/estimación/visibilidad | Editables validados; descripción/problema/beneficiarios solo en detalle autorizado |
| categoryId/skillIds | Entrada por referencias; entidad/tabla intermedia guardan claves; salida category/skills con ID y nombre |
| tags | Array editable ordenado; filas InitiativeTags y salida autorizada |
| id/owner/state/createdAt/updatedAt | Los fija/conserva el servidor; el body no los acepta. Owner expone solo ID/nombres, no correo |
| memberCount/availableSpaces/access | Calculados según relaciones y actor; no se guardan como autoridad enviada por cliente |
| Revision/derivados/navegaciones EF | Solo internos; nunca en data ni editables por body |

La conversión ocurre en Project y ToDto del servicio de consultas. Primero Project selecciona columnas/relaciones autorizadas; ToDto arma el record final:

**F14. [servidor-net/Servicios/InitiativeQueriesService.cs](../servidor-net/Servicios/InitiativeQueriesService.cs#L104)** (extracto).

```csharp
private static InitiativeDto ToDto(ReadRow r)=>new(r.Id,r.Title,r.Type,r.Summary,r.Category,r.Skills,r.EstimatedMembers,
    r.MemberCount,Math.Max(0,r.EstimatedMembers-r.MemberCount),r.Visibility,r.State,
    new(r.Readable,r.IsOwner&&r.State!="archived",r.IsOwner,r.IsOwner&&r.State!="archived",
        r.Authenticated&&r.Readable&&r.State is ("published" or "forming_team" or "converted")&&!r.IsOwner&&!r.IsMember&&!r.HasPending,
        r.IsOwner,r.Readable,r.IsOwner&&r.State is ("published" or "forming_team")&&r.MemberCount>1),
    r.OwnerId is {} owner?new(owner,r.OwnerFirstName!,r.OwnerLastName!):null,r.Readable?r.Tags:null,
    r.CreatedAt,r.UpdatedAt,r.Description,r.Problem,r.Beneficiaries);
```

La creación reutiliza esa proyección antes de confirmar su transacción. Los atributos JsonIgnore omiten ciertos campos cuando la política exige un resumen restringido; no confunden un dato autorizado vacío con uno que debe ocultarse.

Devolver Initiative directamente expondría Revision/índices y el grafo de navegaciones, podría introducir ciclos de serialización y acoplaría el contrato al esquema. También eludiría el control de campos por actor. Los DTO hacen explícita esa frontera; no sustituyen la autorización del servicio. Evidencia: [resumen restringido](capturas/entrega-final/ef07-resumen-restringido.jpg), [detalle privado propio](capturas/entrega-final/ef07-detalle-privado.jpg) y verificaciones de ausencia de campos internos en [EF08](evidencias/entrega-final/ef08-http-sql.log).

![Resumen restringido que omite los detalles no autorizados, captura EF07](capturas/entrega-final/ef07-resumen-restringido.jpg)

## 4. Records: representación e inmutabilidad

Dos records posicionales reales son:

**F15. [servidor-net/Dtos/InitiativeDtos.cs](../servidor-net/Dtos/InitiativeDtos.cs#L5)** (extracto).

```csharp
public sealed record InitiativeOwnerDto(Guid Id,string FirstName,string LastName);
```

**F04. [servidor-net/Dtos/InitiativeDtos.cs](../servidor-net/Dtos/InitiativeDtos.cs#L21)** (extracto).

```csharp
public sealed record InitiativeArchiveDto(Guid Id,string State,string Operation);
```

InitiativeOwnerDto contiene la representación segura de un propietario; InitiativeArchiveDto expresa el resultado contractual exacto de archivar, con id, state y operation. Son valores que pasan entre servicio, controlador y serializador. Usar record evita escribir manualmente constructor, propiedades y lógica de igualdad para cada representación. El DTO de archivo no implica que una entidad SQL sea también un valor.

En estos record class, el compilador genera el constructor posicional y propiedades públicas con get/init, Deconstruct, igualdad por valor y GetHashCode compatibles, operadores ==/!= y ToString/PrintMembers. También habilita with mediante la infraestructura de copia del record; con ella se obtiene otra instancia con cambios. sealed impide derivarlos. Un class podría implementar lo mismo, pero aquí requeriría más código repetitivo.

«Inmutable» significa que las propiedades init no se reasignan normalmente después de construir/inicializar la instancia. No significa que todo grafo referenciado sea inmutable. Estos dos records contienen Guid/string y son sencillos; otros DTO tienen arrays, y un consumidor podría modificar sus elementos. with hace copia superficial y la igualdad de un array no se vuelve comparación profunda de sus elementos. Por eso no usamos la igualdad del DTO como prueba de integridad del agregado ni como mecanismo de concurrencia.

Las entidades EF son clases con identidad de base de datos y propiedades/navegaciones mutables. Initiative cambia título/Revision/fechas sobre la misma instancia seguida por el DbContext. EF identifica cada entidad por su clave, conserva originales y detecta los cambios; su identidad no debe confundirse con igualdad de todos sus valores. Usar records/with para ese agregado podría crear dos instancias de la misma clave y causar problemas de seguimiento. La separación permite editar una entidad y producir un DTO nuevo sin exponer la entidad rastreada.

El resultado de archivo se verificó como un objeto de exactamente tres campos en [EF09 HTTP/SQL](evidencias/entrega-final/ef09-http-sql.log); su [paridad con Express](evidencias/entrega-final/ef09-paridad.log) pasó. La captura [publicación de EF08](capturas/entrega-final/ef08-react-publicada.jpg) ilustra el consumo de DTO desde React; todavía no hay captura auténtica del archivo EF09 por bloqueo del navegador.

## 5. Comparación: misma creación y relación en MongoDB/SQL

La operación comparada es POST /api/initiatives. Express recibe el actor/body, llama al servicio y transforma su agregado con toInitiativeDto:

**F16. [servidor-js/src/controllers/initiatives.controller.js](../servidor-js/src/controllers/initiatives.controller.js#L57)** (extracto).

```javascript
async createInitiative(request, response, next) {
  try {
    const result = await service.createInitiative(request.auth.user, request.body)
    const dto = toInitiativeDto(result)
    response.location(`/api/initiatives/${dto.id}`).status(201).json({ data: dto })
  } catch (error) { next(error) }
},
```

En .NET el fragmento F01 cumple el mismo papel mediante binding al record, RequireSession/CurrentActor e IInitiativeWritesService; FromResult traduce el resultado a 201/Location. En Express construimos explícitamente factories de módulos/controladores/repositorios, captura de errores con next, validadores y funciones DTO. ASP.NET aporta contenedor DI, binding, filtros, serialización y descubrimiento de controladores. Aun así, tuvimos que adaptar sus errores al contrato: ni ProblemDetails ni un JWT predeterminado eran reemplazos válidos del formato/token existente.

Express usa validateInitiativeInput, resolveCatalogs y runInTransaction; su repositorio crea documentos en tres colecciones con la misma sesión:

**F17. [servidor-js/src/repositories/initiatives.repository.js](../servidor-js/src/repositories/initiatives.repository.js#L11)** (extracto).

```javascript
async createAggregate({ initiative, membership, event }, session) {
  const [created] = await Initiative.create([initiative], { session })
  await Membership.create([membership], { session })
  await MembershipEvent.create([event], { session })
  return created
},
```

EF usa las entidades Added, SaveChangesAsync y la transacción de la respuesta 1; determina INSERT/FK y dependencias a partir del modelo. Para editar, su tracking genera UPDATE de propiedades modificadas y comparación de Revision. Mongoose usa actualizaciones explícitas con $set/$inc y filtros de revisión. Ambos servidores siguen necesitando reglas, permisos, una revisión común y transacciones; ningún framework deduce por sí solo qué historial permite borrar.

La relación iniciativa–competencias era un array de referencias UUID dentro del documento Initiative:

**F18. [servidor-js/src/models/initiative.models.js](../servidor-js/src/models/initiative.models.js#L16)** (extracto).

```javascript
skillIds: {
  type: [{ type: String, match: uuidPattern }],
  required: true,
  validate: (values) => values.length >= 1 && values.length <= 10 && new Set(values).size === values.length,
},
```

Los nombres permanecían en el catálogo skills. No había una FK de base entre ese array y la colección; el servicio resolvía competencias activas y el DTO unía IDs con nombres. Ahora InitiativeSkills almacena una fila por referencia/posición y SQL aplica PK compuesta, FK y restricciones de la respuesta 2. Las etiquetas se guardaban como array incrustado; ahora son filas ordenadas InitiativeTags. Los periodos/eventos ya eran documentos separados con referencias y pasaron a tablas relacionadas.

Mongo facilita recuperar/modificar arrays de un agregado en su documento y evolucionar su forma, pero las referencias entre colecciones requirieron coherencia explícita e índices. SQL aporta integridad referencial y consultas/joins sobre un modelo normalizado; paginar/proyectar relaciones evita cargar todo en memoria. El costo fue definir tablas/migraciones, materializar varias relaciones y resolver diferencias de Unicode/orden y límites de columnas. La quinta migración de tags fue un costo real, no una mejora automática de EF. No concluimos que una base siempre sea más rápida o mejor: depende del acceso y consistencia requeridos.

La equivalencia observable se comprobó con [94 respuestas de creación/edición](evidencias/entrega-final/ef08-paridad.log), más [73 de archivo/eliminación](evidencias/entrega-final/ef09-paridad.log), sin normalizar JSON/status/Location. Son casos secuenciales; no prueban todas las carreras de ambos motores. Las capturas [formulario](capturas/entrega-final/ef08-react-formulario.jpg) y [persistencia tras editar](capturas/entrega-final/ef08-react-edicion-relaciones.jpg) pertenecen al React conservado sobre .NET/SQL. EF15/16 completarán la aceptación cuando Francisco implemente el CRUD B.

![Formulario React conservado con competencias y etiquetas, captura EF08](capturas/entrega-final/ef08-react-formulario.jpg)

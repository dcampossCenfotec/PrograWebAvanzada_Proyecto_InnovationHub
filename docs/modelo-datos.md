# Modelo de datos — Innovation Hub

## 1. Información general

Universidad CENFOTEC.

Curso: SOFT-12 — Programación Web Avanzada.

Proyecto: Innovation Hub.

Integrantes:

- Daniel Campos Sánchez.
- Francisco José Torres Sandoval.

La aplicación dispone de dos implementaciones de persistencia:

- MongoDB, utilizada por Express durante el Avance 2.
- SQL Server, utilizada por ASP.NET Core y Entity Framework Core durante la entrega final.

Ambas implementaciones representan el mismo dominio y conservan el contrato HTTP original.

## 2. Principios de diseño

- Identificadores públicos UUID.
- Integridad de las relaciones.
- Separación de entidades y DTOs.
- Protección de contraseñas y sesiones.
- Conservación del historial.
- Validaciones en el servidor.
- Transacciones para operaciones relacionadas.
- Control de concurrencia.
- Consultas y paginación en la base de datos.
- Reproducción del esquema mediante migraciones.

## 3. Persistencia documental — Avance 2

MongoDB organiza la información en colecciones.

| Colección | Responsabilidad |
| --- | --- |
| users | Usuarios, perfiles y competencias |
| sessions | Sesiones |
| categories | Categorías |
| skills | Competencias |
| initiatives | Iniciativas y referencias |
| requests | Solicitudes de participación |
| memberships | Periodos de membresía |
| membershipEvents | Eventos históricos |
| projects | Proyectos |

Las iniciativas contienen arrays de referencias a competencias y etiquetas.

Los usuarios contienen información de perfil, intereses y referencias a competencias.

Las solicitudes relacionan usuarios con iniciativas mediante identificadores.

Las membresías y sus eventos conservan información histórica de participación.

Las operaciones que afectan múltiples documentos utilizan transacciones de MongoDB cuando corresponde.

## 4. Persistencia relacional — Entrega final

El modelo SQL Server utiliza 14 tablas de dominio.

Entity Framework Core administra adicionalmente la tabla __EFMigrationsHistory.

La implementación utiliza:

- Una entidad por tabla.
- DbSet por tabla.
- Configuraciones de relaciones.
- Claves primarias.
- Claves foráneas.
- Restricciones CHECK.
- Índices únicos.
- Tablas intermedias.
- Propiedades de navegación.

## 5. Diagrama entidad-relación

```mermaid
erDiagram
    Users ||--o{ Sessions : autentica
    Users ||--o{ UserSkills : posee
    Skills ||--o{ UserSkills : referencia
    Users ||--o{ UserInterests : declara

    Users ||--o{ Initiatives : publica
    Categories ||--o{ Initiatives : clasifica

    Initiatives ||--o{ InitiativeSkills : requiere
    Skills ||--o{ InitiativeSkills : referencia
    Initiatives ||--o{ InitiativeTags : contiene

    Initiatives ||--o{ ParticipationRequests : recibe
    Users ||--o{ ParticipationRequests : envia
    Skills ||--o{ ParticipationRequests : ofrece

    Initiatives ||--o{ Memberships : integra
    Users ||--o{ Memberships : participa
    ParticipationRequests |o--o| Memberships : origina

    Memberships ||--o{ MembershipEvents : registra
    Users ||--o{ MembershipEvents : ejecuta
    ParticipationRequests |o--o{ MembershipEvents : referencia

    Initiatives ||--o| Projects : origina
    Projects ||--o{ ProjectTechnologies : utiliza

    Users {
        uniqueidentifier Id PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar MemberType
        nvarchar Email
        nvarchar EmailNormalized UK
        nvarchar PasswordHash
        nvarchar Career
        nvarchar Bio
        nvarchar PortfolioUrl
        nvarchar Availability
        bit Active
        datetimeoffset CreatedAt
        datetimeoffset UpdatedAt
    }

    Sessions {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        varchar TokenHash UK
        datetimeoffset CreatedAt
        datetimeoffset ExpiresAt
        datetimeoffset RevokedAt
    }

    Categories {
        varchar Id PK
        nvarchar Name
        nvarchar NameNormalized UK
        bit Active
    }

    Skills {
        uniqueidentifier Id PK
        nvarchar Name
        nvarchar NameNormalized UK
        bit Active
    }

    UserSkills {
        uniqueidentifier UserId PK, FK
        uniqueidentifier SkillId PK, FK
        nvarchar Level
        int Position
    }

    UserInterests {
        uniqueidentifier UserId PK, FK
        int Position PK
        nvarchar Value
        nvarchar NormalizedValue
    }

    Initiatives {
        uniqueidentifier Id PK
        uniqueidentifier OwnerId FK
        varchar CategoryId FK
        nvarchar Title
        nvarchar Type
        nvarchar Summary
        nvarchar Description
        nvarchar Problem
        nvarchar Beneficiaries
        int EstimatedMembers
        nvarchar Visibility
        nvarchar State
        int Revision
        nvarchar TitleNormalized
        varbinary TitleSortKey
        nvarchar PublicSearchText
        nvarchar SearchText
        datetimeoffset CreatedAt
        datetimeoffset UpdatedAt
    }

    InitiativeSkills {
        uniqueidentifier InitiativeId PK, FK
        uniqueidentifier SkillId PK, FK
        int Position
    }

    InitiativeTags {
        uniqueidentifier InitiativeId PK, FK
        int Position PK
        nvarchar Value
        nvarchar NormalizedValue
    }

    ParticipationRequests {
        uniqueidentifier Id PK
        uniqueidentifier InitiativeId FK
        uniqueidentifier ApplicantId FK
        uniqueidentifier OfferedSkillId FK
        nvarchar Message
        nvarchar Role
        nvarchar Availability
        nvarchar State
        nvarchar DecisionComment
        datetimeoffset CreatedAt
        datetimeoffset UpdatedAt
        datetimeoffset DecidedAt
    }

    Memberships {
        uniqueidentifier Id PK
        uniqueidentifier InitiativeId FK
        uniqueidentifier UserId FK
        uniqueidentifier SourceRequestId FK
        nvarchar Role
        nvarchar State
        datetimeoffset JoinedAt
        datetimeoffset RetiredAt
    }

    MembershipEvents {
        uniqueidentifier Id PK
        uniqueidentifier MembershipId FK
        uniqueidentifier ActorId FK
        uniqueidentifier RequestId FK
        nvarchar Type
        datetimeoffset OccurredAt
    }

    Projects {
        uniqueidentifier Id PK
        uniqueidentifier SourceInitiativeId FK, UK
        nvarchar Name
        nvarchar Description
        nvarchar Objective
        nvarchar State
        date StartDate
        date EstimatedEndDate
        nvarchar RepositoryUrl
        datetimeoffset CreatedAt
        datetimeoffset UpdatedAt
    }

    ProjectTechnologies {
        uniqueidentifier ProjectId PK, FK
        int Position PK
        nvarchar Value
        nvarchar NormalizedValue
    }
```

Las cardinalidades representan las relaciones estructurales garantizadas por las claves foráneas.

Los mínimos de participación y otras reglas entre múltiples filas se verifican adicionalmente mediante los servicios y las transacciones del dominio.

## 6. Diccionario de datos

### 6.1 Users

Representa a los integrantes de la comunidad universitaria.

| Campo | Descripción |
| --- | --- |
| Id | Identificador primario |
| FirstName | Nombre |
| LastName | Apellido |
| MemberType | Tipo de integrante |
| Email | Correo |
| EmailNormalized | Correo normalizado y único |
| PasswordHash | Contraseña protegida |
| Career | Carrera |
| Bio | Biografía |
| PortfolioUrl | Portafolio |
| Availability | Disponibilidad |
| Active | Estado de cuenta |
| CreatedAt | Fecha de creación |
| UpdatedAt | Última actualización |

El correo normalizado posee una restricción de unicidad.

PasswordHash puede ser inicialmente null en datos estáticos; las cuentas utilizables se inicializan privadamente.

### 6.2 Sessions

Representa sesiones independientes.

| Campo | Descripción |
| --- | --- |
| Id | Identificador de sesión |
| UserId | Usuario relacionado |
| TokenHash | Token protegido |
| CreatedAt | Creación |
| ExpiresAt | Expiración |
| RevokedAt | Revocación opcional |

El token original no se persiste directamente.

### 6.3 Categories

Catálogo de clasificación.

| Campo | Descripción |
| --- | --- |
| Id | Identificador de categoría |
| Name | Nombre |
| NameNormalized | Nombre normalizado |
| Active | Disponibilidad |

### 6.4 Skills

Catálogo de competencias.

| Campo | Descripción |
| --- | --- |
| Id | Identificador |
| Name | Competencia |
| NameNormalized | Nombre normalizado |
| Active | Estado |

No se requiere un CRUD administrativo para competencias.

### 6.5 UserSkills

Resuelve la relación muchos a muchos entre usuarios y competencias.

| Campo | Descripción |
| --- | --- |
| UserId | Usuario |
| SkillId | Competencia |
| Level | Nivel de competencia |
| Position | Orden |

Clave primaria compuesta: UserId y SkillId.

### 6.6 UserInterests

Almacena los intereses de cada usuario.

| Campo | Descripción |
| --- | --- |
| UserId | Usuario |
| Position | Posición |
| Value | Texto original |
| NormalizedValue | Texto normalizado |

Clave primaria compuesta: UserId y Position.

### 6.7 Initiatives

Representa propuestas de colaboración.

| Campo | Descripción |
| --- | --- |
| Id | Identificador |
| OwnerId | Propietario |
| CategoryId | Categoría |
| Title | Título |
| Type | Tipo |
| Summary | Resumen |
| Description | Descripción |
| Problem | Problema abordado |
| Beneficiaries | Beneficiarios |
| EstimatedMembers | Estimación de integrantes |
| Visibility | Visibilidad |
| State | Estado |
| Revision | Token de concurrencia |
| TitleNormalized | Título normalizado |
| TitleSortKey | Clave interna de ordenamiento |
| PublicSearchText | Texto derivado de búsqueda pública |
| SearchText | Texto derivado de búsqueda |
| CreatedAt | Creación |
| UpdatedAt | Actualización |

Revision permite detectar modificaciones concurrentes.

Los cuatro campos derivados de búsqueda y ordenamiento son internos y no se exponen mediante DTOs.

### 6.8 InitiativeSkills

Relaciona iniciativas con competencias requeridas.

| Campo | Descripción |
| --- | --- |
| InitiativeId | Iniciativa |
| SkillId | Competencia |
| Position | Orden |

Clave primaria compuesta: InitiativeId y SkillId.

### 6.9 InitiativeTags

Almacena las etiquetas de una iniciativa.

| Campo | Descripción |
| --- | --- |
| InitiativeId | Iniciativa |
| Position | Posición |
| Value | Etiqueta visible |
| NormalizedValue | Clave interna normalizada |

Clave primaria compuesta: InitiativeId y Position.

Value conserva un máximo de 40 unidades UTF-16.

La quinta migración amplía la clave interna NormalizedValue para admitir expansiones de normalización.

### 6.10 ParticipationRequests

Representa los intentos de participación.

| Campo | Tipo SQL | Nulabilidad | Descripción |
| --- | --- | --- | --- |
| Id | uniqueidentifier | No | Identificador del intento |
| InitiativeId | uniqueidentifier | No | Iniciativa relacionada |
| ApplicantId | uniqueidentifier | No | Solicitante |
| OfferedSkillId | uniqueidentifier | No | Competencia ofrecida |
| Message | nvarchar(500) | No | Mensaje |
| Role | nvarchar(100) | No | Rol |
| Availability | nvarchar(6) | No | Disponibilidad |
| State | nvarchar(9) | No | Estado |
| DecisionComment | nvarchar(500) | Sí | Comentario |
| CreatedAt | datetimeoffset(3) | No | Creación |
| UpdatedAt | datetimeoffset(3) | No | Actualización |
| DecidedAt | datetimeoffset(3) | Sí | Decisión |

Estados:

- pending.
- accepted.
- rejected.
- cancelled.

Restricciones:

- Message: 15 a 500 caracteres según el contrato.
- Role: 3 a 100.
- Availability: low, medium o high.
- DecisionComment: null o 1 a 500.
- DecidedAt obligatorio para accepted y rejected.
- DecidedAt permanece null para pending y cancelled.

Índice único filtrado:

UX_Requests_Pending.

Evita más de una solicitud pending para la misma combinación de InitiativeId y ApplicantId.

La clave alternativa compuesta por Id, InitiativeId y ApplicantId permite validar la relación de origen de una membresía.

### 6.11 Memberships

Representa periodos de participación.

| Campo | Tipo SQL | Nulabilidad | Descripción |
| --- | --- | --- | --- |
| Id | uniqueidentifier | No | Identificador del periodo |
| InitiativeId | uniqueidentifier | No | Iniciativa |
| UserId | uniqueidentifier | No | Integrante |
| SourceRequestId | uniqueidentifier | Sí | Solicitud de origen |
| Role | nvarchar(150) | No | Rol |
| State | nvarchar(7) | No | Estado |
| JoinedAt | datetimeoffset(3) | No | Incorporación |
| RetiredAt | datetimeoffset(3) | Sí | Retiro |

Estados:

- active.
- retired.

Índice único filtrado:

UX_Memberships_Active.

Garantiza que una persona no tenga múltiples periodos activos para una misma iniciativa.

La relación compuesta con ParticipationRequests garantiza que el origen corresponda a la misma iniciativa y persona.

SourceRequestId puede ser null para el propietario y otras incorporaciones históricas admitidas por el modelo.

Una solicitud puede originar como máximo un periodo.

Un usuario retirado puede incorporarse nuevamente mediante otro periodo.

### 6.12 MembershipEvents

Representa los eventos históricos de los periodos de membresía.

| Campo | Tipo SQL | Nulabilidad | Descripción |
| --- | --- | --- | --- |
| Id | uniqueidentifier | No | Identificador |
| MembershipId | uniqueidentifier | No | Periodo |
| ActorId | uniqueidentifier | No | Actor |
| RequestId | uniqueidentifier | Sí | Solicitud relacionada |
| Type | nvarchar(7) | No | Tipo de evento |
| OccurredAt | datetimeoffset(3) | No | Fecha del evento |

Tipos:

- joined.
- retired.

Cada periodo admite un evento de ingreso y como máximo un evento de retiro.

La relación con Membership permite obtener el usuario y la iniciativa sin duplicar estos campos.

El servicio garantiza la conservación del historial durante los flujos migrados.

No se afirma que exista un mecanismo de almacenamiento físicamente inmutable independiente de la aplicación.

### 6.13 Projects

Representa los proyectos derivados de iniciativas.

| Campo | Descripción |
| --- | --- |
| Id | Identificador |
| SourceInitiativeId | Iniciativa de origen |
| Name | Nombre |
| Description | Descripción |
| Objective | Objetivo |
| State | Estado |
| StartDate | Inicio |
| EstimatedEndDate | Finalización estimada |
| RepositoryUrl | Repositorio |
| CreatedAt | Creación |
| UpdatedAt | Actualización |

SourceInitiativeId es único.

Esta tabla se conserva aunque las rutas de proyectos no formen parte de la migración seleccionada.

### 6.14 ProjectTechnologies

Representa las tecnologías asociadas con un proyecto.

| Campo | Descripción |
| --- | --- |
| ProjectId | Proyecto |
| Position | Posición |
| Value | Tecnología |
| NormalizedValue | Valor normalizado |

Clave primaria compuesta: ProjectId y Position.

## 7. Relaciones muchos a muchos

### Usuarios y competencias

```mermaid
erDiagram
    Users ||--o{ UserSkills : posee
    Skills ||--o{ UserSkills : referencia
```

UserSkills permite almacenar datos adicionales de la relación, como el nivel y el orden.

### Iniciativas y competencias

```mermaid
erDiagram
    Initiatives ||--o{ InitiativeSkills : requiere
    Skills ||--o{ InitiativeSkills : referencia
```

InitiativeSkills conserva el orden de las competencias requeridas.

### Usuarios e iniciativas

```mermaid
erDiagram
    Users ||--o{ Memberships : participa
    Initiatives ||--o{ Memberships : integra
```

Memberships no es únicamente una tabla intermedia.

Representa periodos de participación con estado, fechas, rol y solicitud de origen.

## 8. Estados de solicitudes

```mermaid
stateDiagram-v2
    [*] --> pending
    pending --> accepted : propietario acepta
    pending --> rejected : propietario rechaza
    pending --> cancelled : solicitante cancela
    accepted --> [*]
    rejected --> [*]
    cancelled --> [*]
```

Las solicitudes terminales no se reabren.

Los nuevos intentos conservan la historia mediante identificadores independientes.

## 9. Estados de membresía

```mermaid
stateDiagram-v2
    [*] --> active : incorporación
    active --> retired : retiro
    retired --> [*]
```

La reincorporación no modifica un periodo retirado.

Crea un nuevo registro activo y un nuevo evento de ingreso.

## 10. Operaciones incorporadas durante EF12

Las consultas utilizan ParticipationRequests y sus relaciones con Users, Initiatives y Skills.

### Alcance mine

Filtra por ApplicantId del usuario autenticado.

### Alcance received

Filtra por propietario de la iniciativa relacionada.

Los filtros de autorización se aplican antes del total y la paginación.

Las consultas utilizan proyecciones DTO para evitar devolver entidades completas.

## 11. Operaciones incorporadas durante EF13

### Creación

1. Verificar identidad del solicitante.
2. Verificar existencia y acceso a la iniciativa.
3. Comprobar estado de la iniciativa.
4. Verificar competencia propia y activa.
5. Rechazar solicitudes pendientes duplicadas.
6. Rechazar nuevas solicitudes de miembros activos.
7. Coordinar la revisión de la iniciativa.
8. Persistir un nuevo intento.

### Modificación

Solo el solicitante puede modificar los campos editables de una solicitud pendiente.

Los identificadores, el estado y las relaciones de origen permanecen controlados por el servidor.

### Cancelación

Cambia el estado a cancelled.

Conserva el registro histórico.

## 12. Operaciones incorporadas durante EF14

### Aceptación

La aceptación coordina las siguientes tablas:

- Initiatives.
- ParticipationRequests.
- Memberships.
- MembershipEvents.

```mermaid
flowchart TD
    A[Solicitud pendiente]
    B[Validar propietario]
    C[Actualizar Revision]
    D[Marcar accepted]
    E[Crear periodo active]
    F[Registrar evento joined]
    G[Actualizar estado de iniciativa cuando corresponda]
    H[Confirmar transacción]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> G
    G --> H
```

### Rechazo

Cambia el estado a rejected sin crear una membresía.

### Retiro

Cambia el periodo de membresía a retired.

Establece RetiredAt.

Registra un evento retired.

Conserva la solicitud original y el historial.

## 13. Transacciones y concurrencia

Las operaciones sobre solicitudes, decisiones y periodos utilizan transacciones SQL.

La revisión común de Initiative permite detectar conflictos entre operaciones que afectan el mismo recurso.

Los servicios coordinan la escritura de Revision antes de modificar las relaciones dependientes.

Si una operación falla, la transacción no debe dejar escrituras parciales confirmadas.

Las restricciones de unicidad constituyen una protección adicional frente a escrituras concurrentes.

Los conflictos se traducen a errores HTTP contractuales.

## 14. Reglas adicionales

- El propietario forma parte del equipo inicial.
- El propietario no puede solicitar participación en su propia iniciativa.
- El propietario no puede retirarse mediante la operación de retiro de miembros.
- No se permiten solicitudes pendientes duplicadas.
- No se permiten periodos activos duplicados.
- Las competencias ofrecidas deben existir y pertenecer al perfil al solicitar.
- Las competencias ofrecidas no necesitan coincidir con todas las requeridas.
- Una iniciativa archivada no admite nuevas solicitudes ni aceptación.
- Cancelar o rechazar una solicitud pendiente archivada permanece permitido según el actor.
- Una iniciativa converted conserva su estado al incorporar miembros.
- La estimación de integrantes no constituye un cupo obligatorio.
- Los espacios disponibles se calculan sin valores negativos.
- La eliminación no debe destruir historial protegido.

## 15. Comparación MongoDB y SQL Server

| Elemento | MongoDB | SQL Server |
| --- | --- | --- |
| Usuarios | Documento | Tabla Users |
| Competencias de usuario | Array | UserSkills |
| Intereses | Array | UserInterests |
| Iniciativas | Documento | Initiatives |
| Competencias requeridas | Array de referencias | InitiativeSkills |
| Etiquetas | Array | InitiativeTags |
| Solicitudes | Colección requests | ParticipationRequests |
| Membresías | Colección memberships | Memberships |
| Eventos | Colección membershipEvents | MembershipEvents |
| Proyectos | Colección projects | Projects |
| Tecnologías | Array | ProjectTechnologies |

En MongoDB, las asociaciones entre colecciones requieren comprobaciones explícitas de la aplicación.

SQL Server añade integridad referencial mediante claves foráneas y restricciones.

Entity Framework Core permite manipular estas relaciones mediante entidades y consultas LINQ.

## 16. Migraciones

| Migración | Responsabilidad |
| --- | --- |
| 20261113021734_InicialUsuariosIniciativas | Núcleo relacional |
| 20261113035919_AgregarSolicitudesEquiposProyectos | Relaciones de participación y proyectos |
| 20261204233733_InitiativeSearchIndex | Campos derivados |
| 20261205000907_InitiativeTitleSortKey | Ordenamiento |
| 20261207034529_ExpandInitiativeTagKey | Claves internas de etiquetas |

Las cinco migraciones se conservan.

EF12–EF14 reutilizan el esquema relacional preparado anteriormente.

Las modificaciones de comportamiento no requieren alterar migraciones ya aplicadas cuando no existen cambios estructurales.

### Búsqueda y ordenamiento

Los campos derivados se completan mediante el procedimiento de backfill.

La normalización y el ordenamiento se realizan de forma compatible con el contrato.

La denominación SearchIndex de la migración no implica que exista un índice físico sobre todas las columnas derivadas.

Las consultas deben verificarse mediante SQL generado y no mediante supuestos de rendimiento.

### Etiquetas

La clave interna normalizada utiliza la convención InitiativeSearch.TagKey.

El terminador U+0001 permite conservar las comparaciones esperadas frente al tratamiento SQL de espacios finales.

## 17. Convenciones relacionales

- UUID en uniqueidentifier.
- Identificador de categoría como slug.
- Fechas en datetimeoffset(3) con UTC.
- Texto Unicode en nvarchar.
- Identidades compuestas para tablas intermedias.
- Posición para conservar orden de arrays.
- Restricciones de estado y nulabilidad.
- Collation explícita donde corresponde.
- No duplicar información derivable mediante relaciones.

Las entidades C# son clases mutables para permitir el seguimiento de cambios.

Los mensajes de entrada y salida se representan mediante records independientes.

## 18. Reconstrucción de la base

Desde servidor-net:

```bash
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=migrate

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=demo

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=verify-demo
```

La configuración de credenciales se administra mediante User Secrets.

Las cuentas demo se inicializan sin publicar contraseñas.

Los datos iniciales permiten trabajar con iniciativas, solicitudes, competencias y membresías.

## 19. Verificación de tablas

Consulta SQL de inspección:

```sql
SELECT DB_NAME() AS DatabaseName;

SELECT name AS TableName
FROM sys.tables
ORDER BY name;
```

La base relacional contempla las 14 tablas de dominio y la tabla de historial de migraciones.

La inspección de tablas no sustituye la validación de claves, restricciones y persistencia.

## 20. Auditoría de solicitudes y membresías

Consulta de solicitudes:

```sql
SELECT
    Id,
    InitiativeId,
    ApplicantId,
    State,
    CreatedAt,
    UpdatedAt,
    DecidedAt
FROM dbo.ParticipationRequests
ORDER BY CreatedAt DESC;
```

Consulta de periodos:

```sql
SELECT
    Id,
    InitiativeId,
    UserId,
    SourceRequestId,
    State,
    JoinedAt,
    RetiredAt
FROM dbo.Memberships
ORDER BY JoinedAt DESC;
```

Consulta de eventos:

```sql
SELECT
    e.Id,
    m.InitiativeId,
    m.UserId,
    e.MembershipId,
    e.ActorId,
    e.RequestId,
    e.Type,
    e.OccurredAt
FROM dbo.MembershipEvents AS e
INNER JOIN dbo.Memberships AS m
    ON m.Id = e.MembershipId
ORDER BY e.OccurredAt DESC;
```

Comprobar solicitudes pendientes duplicadas:

```sql
SELECT
    InitiativeId,
    ApplicantId,
    COUNT(*) AS PendingCount
FROM dbo.ParticipationRequests
WHERE State = 'pending'
GROUP BY InitiativeId, ApplicantId
HAVING COUNT(*) > 1;
```

Comprobar membresías activas duplicadas:

```sql
SELECT
    InitiativeId,
    UserId,
    COUNT(*) AS ActiveCount
FROM dbo.Memberships
WHERE State = 'active'
GROUP BY InitiativeId, UserId
HAVING COUNT(*) > 1;
```

Las últimas dos consultas deben devolver cero filas en una base consistente.

## 21. Resultados de verificación

Durante EF04 se verificó la reconstrucción, las restricciones y la inicialización de datos.

EF07 y EF08 incorporaron pruebas de relaciones, búsquedas, escritura y actualización de migraciones.

EF09 verificó archivado, eliminación y conservación del historial.

EF15 registró 102 comprobaciones ejecutadas exitosamente.

EF16 incorporó evidencia de persistencia SQL, solicitudes, membresías, eventos, archivado y eliminación, además de la limpieza de datos sintéticos.

Los resultados se documentan en los registros y capturas correspondientes.

No se considera que una prueba funcional sustituya la revisión de todas las restricciones o escenarios concurrentes posibles.

## 22. Referencias

- [Contrato API](api-contract.md)
- [Datos SQL](datos-sql-entrega-final.md)
- [Respuestas](respuestas.md)
- [Matriz de evaluación](matriz-evaluacion-entrega-final.md)
- [Auditoría EF15](../pruebas/ef15-auditoria-solicitudes.sql)
- [Evidencias](evidencias/entrega-final/)
- [Capturas EF16](capturas/entrega-final/ef16/20261209200848-e2ea/)
- [Entidades](../servidor-net/Modelos/)
- [Configuraciones EF](../servidor-net/Datos/Configuraciones/)
- [Migraciones](../servidor-net/Migrations/)

El diccionario histórico completo, incluyendo los tipos, longitudes, restricciones y decisiones de las primeras migraciones, permanece disponible en:

[Modelo de datos histórico — EF11](https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub/blob/90a98950ec7b3f5002aea1f6b753aef1171ba1a3/docs/modelo-datos.md)

La definición efectiva del esquema corresponde a las migraciones y configuraciones del modelo.

---

Daniel Campos Sánchez.

Francisco José Torres Sandoval.

Universidad CENFOTEC — 2026.

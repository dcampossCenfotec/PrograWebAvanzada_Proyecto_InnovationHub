# Innovation Hub

Plataforma universitaria para la gestión de iniciativas, colaboración interdisciplinaria, solicitudes de participación y desarrollo de proyectos.

## Información académica

| Información | Detalle |
| --- | --- |
| Universidad | Universidad CENFOTEC |
| Escuela | Ingeniería del Software |
| Curso | SOFT-12 — Programación Web Avanzada |
| Sección | SCV2 |
| Periodo | III cuatrimestre de 2026 |
| Docente | Álvaro Cordero Peña |
| Proyecto | Innovation Hub |
| Entrega | Entrega final — Entrega 3 |
| Fecha | 9 de diciembre de 2026 |
| Integrantes | Daniel Campos Sánchez y Francisco José Torres Sandoval |

---

## 1. Descripción general

Innovation Hub facilita la colaboración entre integrantes de una comunidad universitaria mediante la publicación de iniciativas, identificación de competencias, solicitudes de participación y conformación de equipos.

El sistema permite que los usuarios publiquen propuestas, encuentren oportunidades de colaboración, administren sus perfiles y participen en iniciativas de otros miembros.

Durante el proyecto se desarrollaron tres etapas:

| Etapa | Tecnologías | Objetivo |
| --- | --- | --- |
| Avance 1 | HTML, JavaScript, Bootstrap y Sass | Prototipo e interfaz de usuario |
| Avance 2 | React, Express y MongoDB | Aplicación web funcional con API REST |
| Entrega final | React, ASP.NET Core, EF Core y SQL Server | Migración parcial del servidor conservando el contrato HTTP |

## 2. Objetivo general

Desarrollar una aplicación web que facilite la colaboración interdisciplinaria mediante una arquitectura que permita sustituir la implementación del servidor y la tecnología de persistencia sin modificar el contrato de comunicación con el cliente.

### Objetivos específicos

- Implementar servicios web mediante ASP.NET Core.
- Utilizar Entity Framework Core para la persistencia relacional.
- Conservar la compatibilidad del cliente React desarrollado en el Avance 2.
- Aplicar mecanismos de autenticación y autorización.
- Garantizar la integridad de las relaciones y el historial.
- Validar el comportamiento mediante pruebas funcionales, contractuales y de integración.
- Documentar las decisiones técnicas y comparar ambas implementaciones.

## 3. Alcance de la entrega final

La entrega final implementa las siguientes funcionalidades sobre ASP.NET Core:

### Autenticación

- Registro de usuarios.
- Inicio de sesión.
- Consulta de sesión.
- Cierre de sesión.
- Protección de contraseñas mediante scrypt.
- Tokens opacos con expiración y revocación.

### CRUD A — Iniciativas

- Creación de iniciativas.
- Listado general.
- Listado de iniciativas propias.
- Consulta de detalle.
- Modificación.
- Archivado.
- Eliminación conforme a las reglas del dominio.
- Búsqueda, filtros y paginación.
- Control de propiedad y visibilidad.

### CRUD B — Solicitudes de participación

- Envío de solicitudes.
- Consulta de solicitudes propias.
- Consulta de solicitudes recibidas.
- Consulta individual.
- Modificación de solicitudes pendientes.
- Cancelación.
- Aceptación y rechazo.
- Conservación del historial de intentos.

### Funcionalidades auxiliares

- Consulta de categorías.
- Consulta de competencias.
- Directorio de usuarios.
- Consulta de perfiles.
- Actualización del perfil propio.
- Consulta de miembros de iniciativas.
- Retiro de miembros.
- Conservación de periodos y eventos de membresía.

### Fuera del alcance de la migración seleccionada

- Conversión de iniciativas en proyectos mediante .NET.
- Listado y detalle de proyectos mediante .NET.
- Migración completa de todas las funcionalidades del servidor Express.
- Integraciones externas desde el nuevo servidor.

La integración con GitHub permanece en el cliente conforme al diseño del Avance 2.

El servidor Express se conserva para permitir el uso de la implementación anterior y la comparación académica entre tecnologías.

## 4. Arquitectura del sistema

El cliente React consume una API REST mediante HTTP y JSON.

Ambas implementaciones del servidor permanecen disponibles dentro del repositorio.

```mermaid
flowchart TD
    R[React + Vite]

    R -->|HTTP / JSON| E[Node.js + Express]
    R -->|HTTP / JSON| N[ASP.NET Core Web API]

    E --> M[Mongoose]
    M --> MD[(MongoDB)]

    N --> C[Controllers]
    C --> S[Servicios]
    S --> EF[Entity Framework Core]
    EF --> SQL[(SQL Server)]
```

La implementación utilizada depende de la configuración de la URL del API en el ambiente del cliente.

### Arquitectura del servidor .NET

```mermaid
flowchart TD
    A[Petición HTTP]
    B[Middleware y autenticación]
    C[Controller]
    D[Servicio]
    E[DbContext]
    F[(SQL Server)]
    G[DTO de salida]
    H[Respuesta HTTP]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> E
    E --> D
    D --> G
    G --> C
    C --> H
```

| Componente | Responsabilidad |
| --- | --- |
| Controllers | Recibir peticiones HTTP y traducir resultados |
| Servicios | Validaciones, permisos, reglas de negocio y persistencia |
| Modelos | Entidades relacionales |
| Datos | DbContext, configuraciones y datos iniciales |
| Dtos | Representaciones de entrada y salida |
| Infraestructura | Autenticación, CORS, middleware y errores |
| Migrations | Evolución reproducible del esquema |

Los controladores reciben los servicios mediante inyección de dependencias y no consultan directamente la base de datos.

## 5. Tecnologías utilizadas

| Tecnología | Propósito |
| --- | --- |
| React | Interfaz de usuario |
| Vite | Servidor de desarrollo y compilación |
| Bootstrap | Componentes y diseño responsivo |
| Sass | Estilos |
| JavaScript | Implementación del cliente y servidor anterior |
| Node.js | Entorno de ejecución de JavaScript |
| Express | API REST del Avance 2 |
| Mongoose | Persistencia documental |
| MongoDB | Base de datos NoSQL |
| C# | Implementación del servidor final |
| ASP.NET Core | API REST de la entrega final |
| Entity Framework Core | Mapeo objeto-relacional |
| SQL Server | Persistencia relacional |
| Docker | Ejecución aislada de bases de datos |
| Git y GitHub | Control de versiones |
| Vitest y Supertest | Pruebas del Avance 2 |
| HTTP y SQL | Verificación funcional y de persistencia |

### Versiones fijadas

| Herramienta | Versión |
| --- | --- |
| .NET SDK | 10.0.404 |
| Entity Framework Core | 10.0.15 |
| Node.js | 22.12 o superior |
| MongoDB | 8.0.34-noble |
| Python | 3.x |

Las versiones de los paquetes se conservan mediante los archivos de bloqueo del repositorio.

## 6. Estructura del repositorio

```text
innovation-hub/
├── README.md
├── avance1/
├── cliente/
├── servidor-js/
├── servidor-net/
│   ├── Controllers/
│   ├── Datos/
│   ├── Dtos/
│   ├── Infraestructura/
│   ├── Migrations/
│   ├── Modelos/
│   ├── Servicios/
│   ├── scripts/
│   └── Program.cs
├── docs/
│   ├── api-contract.md
│   ├── modelo-datos.md
│   ├── respuestas.md
│   ├── plan-entrega-final.md
│   ├── matriz-evaluacion-entrega-final.md
│   ├── instalacion-entrega-final.md
│   ├── ef16-integracion.md
│   ├── ef17-checklist.md
│   ├── capturas/
│   └── evidencias/
└── pruebas/
```

## 7. Instalación de la entrega final

### 7.1 Requisitos previos

- Git.
- Docker Desktop o una instancia accesible de SQL Server.
- .NET SDK 10.0.404.
- Node.js y npm.
- Python 3.

SQL Server Management Studio es opcional.

### 7.2 Obtener el repositorio

```bash
git clone https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub.git
cd PrograWebAvanzada_Proyecto_InnovationHub
```

Para ejecutar la versión académica definitiva, utilizar la etiqueta entrega-3 una vez publicada.

### 7.3 SQL Server mediante Docker

Si no se dispone de una instancia SQL Server, puede utilizarse Docker.

Ejemplo de preparación en PowerShell:

```powershell
$securePassword = Read-Host "Contraseña administrativa de SQL Server" -AsSecureString
$env:MSSQL_SA_PASSWORD = [System.Net.NetworkCredential]::new("", $securePassword).Password

docker volume create innovation-hub-sql-data

docker run -d `
  --name innovation-hub-sqlserver `
  -e ACCEPT_EULA=Y `
  -e MSSQL_PID=Developer `
  -e MSSQL_SA_PASSWORD `
  -p 127.0.0.1:1433:1433 `
  -v innovation-hub-sql-data:/var/opt/mssql `
  mcr.microsoft.com/mssql/server:2022-latest

Remove-Item Env:MSSQL_SA_PASSWORD
```

La contraseña debe cumplir los requisitos de complejidad de SQL Server.

Si el contenedor ya existe, iniciarlo en lugar de crear otro:

```bash
docker start innovation-hub-sqlserver
docker ps
```

No eliminar volúmenes existentes para resolver problemas de autenticación.

### 7.4 Restaurar y compilar el backend

Desde la raíz:

```bash
cd servidor-net

dotnet --version
dotnet tool restore
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
dotnet ef --version
```

La compilación debe finalizar correctamente antes de continuar con comandos que utilicen --no-build.

### 7.5 Configuración privada

Desde servidor-net:

```bash
python scripts/configure-local-connection.py
python scripts/configure-final-demo.py
```

Si todavía no se ha configurado la clave de tokens:

```bash
python scripts/configure-token-key.py
```

Los asistentes almacenan la configuración mediante .NET User Secrets.

Secretos utilizados:

| Clave | Propósito |
| --- | --- |
| ConnectionStrings:InnovationHub | Conexión SQL Server |
| Demo:Password | Contraseña privada para inicialización de cuentas |
| Token:Key | Protección criptográfica de tokens |

No publicar valores de estos secretos en GitHub.

Regenerar Token:Key invalida los tokens previamente emitidos.

### 7.6 Bases de datos

| Base | Propósito |
| --- | --- |
| InnovationHub_Final_Dev | Desarrollo y demostración |
| InnovationHub_Final_Baseline | Referencia estática |
| InnovationHub_Final_Test | Pruebas aisladas y desechables |

Las bases de desarrollo no deben reconstruirse mediante comandos destinados a pruebas destructivas.

### 7.7 Aplicar migraciones e inicializar datos

Desde servidor-net:

```bash
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=check

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=migrate

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=demo

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=verify-demo
```

El proceso aplica las cinco migraciones existentes, completa los datos derivados e inicializa las cuentas de demostración.

La inicialización es idempotente y no debe duplicar registros.

### 7.8 Iniciar el backend

```bash
dotnet run --no-build --launch-profile http -- --final-database=demo
```

URL:

http://127.0.0.1:5080/api

Health check:

```bash
curl http://127.0.0.1:5080/api/health
```

El health check comprueba la disponibilidad del host HTTP, no sustituye la validación de persistencia SQL.

### 7.9 Instalar el frontend

Desde otra terminal ubicada en la raíz:

```bash
cd cliente
npm ci
```

#### Git Bash

```bash
VITE_API_MODE=real VITE_API_BASE_URL=http://127.0.0.1:5080/api npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

#### PowerShell

```powershell
$env:VITE_API_MODE = "real"
$env:VITE_API_BASE_URL = "http://127.0.0.1:5080/api"

npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

Abrir:

http://localhost:5173

El origen localhost coincide con la política CORS configurada.

El cliente debe ejecutarse en modo real y consumir el servidor .NET, no el adaptador mock.

## 8. Usuarios de demostración

| Usuario | Correo | Escenario |
| --- | --- | --- |
| Ana | ana.owner@example.test | Propietaria de iniciativas |
| Luis | luis.applicant@example.test | Solicitante |
| Carla | carla.outsider@example.test | Usuario ajeno |
| Elena | elena.member@example.test | Miembro de equipo |
| Diego | diego.inactive@example.test | Usuario inactivo |

La contraseña corresponde al valor configurado privadamente en Demo:Password durante la inicialización.

Las contraseñas no forman parte del repositorio.

Diego debe recibir HTTP 401 al intentar iniciar sesión.

## 9. API REST

Se contemplan 24 operaciones funcionales migradas, además del health check.

Todas las rutas utilizan el prefijo /api.

### 9.1 Autenticación — 4 operaciones

| Método | Ruta | Funcionalidad |
| --- | --- | --- |
| POST | /auth/register | Registro |
| POST | /auth/login | Inicio de sesión |
| GET | /auth/me | Identidad autenticada |
| POST | /auth/logout | Revocación de sesión |

### 9.2 Usuarios y catálogos — 5 operaciones

| Método | Ruta | Funcionalidad |
| --- | --- | --- |
| GET | /users | Directorio |
| GET | /users/{id} | Perfil |
| PUT | /users/me | Actualización de perfil |
| GET | /categories | Categorías |
| GET | /skills | Competencias |

### 9.3 Iniciativas — 7 operaciones

| Método | Ruta | Funcionalidad |
| --- | --- | --- |
| GET | /initiatives | Listado general |
| GET | /initiatives/mine | Iniciativas propias |
| GET | /initiatives/{id} | Detalle |
| POST | /initiatives | Creación |
| PUT | /initiatives/{id} | Modificación |
| POST | /initiatives/{id}/archive | Archivado |
| DELETE | /initiatives/{id} | Eliminación |

### 9.4 Solicitudes — 6 operaciones

| Método | Ruta | Funcionalidad |
| --- | --- | --- |
| GET | /requests | Listado de solicitudes |
| GET | /requests/{id} | Detalle |
| POST | /initiatives/{id}/requests | Envío |
| PUT | /requests/{id} | Edición |
| POST | /requests/{id}/cancel | Cancelación |
| POST | /requests/{id}/decision | Aceptación o rechazo |

### 9.5 Membresías — 2 operaciones

| Método | Ruta | Funcionalidad |
| --- | --- | --- |
| GET | /initiatives/{id}/members | Listado de miembros |
| DELETE | /initiatives/{id}/members/{userId} | Retiro |

### 9.6 Health check

| Método | Ruta |
| --- | --- |
| GET | /health |

Health no se contabiliza entre las 24 operaciones del alcance funcional.

### 9.7 Operaciones de proyectos conservadas en Express

| Método | Ruta |
| --- | --- |
| POST | /initiatives/{id}/project |
| GET | /projects |
| GET | /projects/{id} |

Estas tres operaciones pertenecen al contrato original, pero quedan fuera del alcance migrado.

## 10. Contrato HTTP

El contrato definido en el Avance 2 permanece como referencia de ambas implementaciones.

Documento:

[Contrato API](docs/api-contract.md)

### Respuesta individual

```json
{
  "data": {
    "id": "uuid"
  }
}
```

### Respuesta paginada

```json
{
  "data": [],
  "pagination": {
    "page": 1,
    "size": 12,
    "total": 0,
    "totalPages": 0
  }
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

### Códigos HTTP

| Código | Significado |
| --- | --- |
| 200 | Operación completada |
| 201 | Recurso creado |
| 204 | Operación sin contenido |
| 400 | Datos inválidos |
| 401 | Autenticación requerida o inválida |
| 403 | Permisos insuficientes |
| 404 | Recurso inexistente o no accesible |
| 409 | Conflicto de estado o concurrencia |
| 500 | Error interno controlado |

## 11. Modelo de datos

La implementación relacional utiliza 14 tablas de dominio.

| Tabla | Responsabilidad |
| --- | --- |
| Users | Usuarios |
| Sessions | Sesiones |
| Categories | Categorías |
| Skills | Competencias |
| UserSkills | Competencias de usuarios |
| UserInterests | Intereses |
| Initiatives | Iniciativas |
| InitiativeSkills | Competencias requeridas |
| InitiativeTags | Etiquetas |
| ParticipationRequests | Solicitudes |
| Memberships | Periodos de membresía |
| MembershipEvents | Historial de membresías |
| Projects | Proyectos |
| ProjectTechnologies | Tecnologías de proyectos |

Adicionalmente, Entity Framework administra la tabla __EFMigrationsHistory.

La existencia de tablas de proyectos no implica que sus endpoints estén incluidos en la migración final.

### Relaciones principales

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
    Initiatives ||--o| Projects : origina
    Projects ||--o{ ProjectTechnologies : utiliza
```

Consultar el [modelo de datos completo](docs/modelo-datos.md).

## 12. Reglas de negocio

### Iniciativas

- Solo el propietario puede modificar o eliminar su iniciativa.
- Las consultas respetan las reglas de visibilidad.
- Archivar y eliminar son operaciones independientes.
- Una iniciativa con historial protegido no se elimina.
- El archivado conserva la información relacionada.

### Solicitudes

- El solicitante debe estar autenticado.
- El propietario no puede solicitar participación en su propia iniciativa.
- La competencia ofrecida debe ser válida, activa y pertenecer al perfil.
- No pueden existir dos solicitudes pendientes de la misma persona para una iniciativa.
- Un miembro activo no puede enviar otra solicitud de incorporación.
- Solo el solicitante puede editar o cancelar su solicitud pendiente.
- Solo el propietario puede aceptar o rechazar.
- Una solicitud terminal no se vuelve a abrir.
- Los nuevos intentos generan nuevos registros.

### Estados de solicitud

```mermaid
stateDiagram-v2
    [*] --> pending
    pending --> accepted
    pending --> rejected
    pending --> cancelled
    accepted --> [*]
    rejected --> [*]
    cancelled --> [*]
```

### Membresías

- La aceptación crea una membresía activa y su evento histórico.
- El propietario forma parte del equipo.
- No se permite retirar al propietario.
- El retiro conserva el periodo de membresía.
- La reincorporación crea un nuevo periodo.
- La estimación de integrantes no representa un límite rígido de admisión.
- Los espacios disponibles no pueden ser negativos.

## 13. Transacciones y concurrencia

Las escrituras relacionadas con solicitudes y membresías utilizan transacciones de SQL Server.

La revisión de la iniciativa actúa como mecanismo compartido de coordinación entre operaciones concurrentes.

```mermaid
flowchart TD
    A[Iniciar transacción]
    B[Verificar identidad y estado]
    C[Actualizar Revision de iniciativa]
    D[Aplicar cambios de solicitud]
    E[Actualizar membresía y eventos cuando corresponda]
    F{Operación exitosa}
    G[Commit]
    H[Rollback]

    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F -->|Sí| G
    F -->|No| H
```

Los índices únicos filtrados protegen contra solicitudes pendientes duplicadas y membresías activas duplicadas.

Las operaciones incompatibles pueden responder HTTP 409 sin confirmar cambios parciales.

## 14. Seguridad

Se seleccionó el nivel completo de autorización de la consigna.

### Autenticación

- Hash scrypt de contraseñas.
- Tokens opacos Bearer.
- Protección del token almacenado mediante HMAC-SHA-256.
- Validación de expiración.
- Revocación de sesión.
- Rechazo de usuarios inactivos.

### Autorización

- Identidad obtenida desde la sesión.
- Validación de propietario.
- Validación de solicitante.
- Control de visibilidad.
- HTTP 401 para autenticación inválida.
- HTTP 403 para operaciones sin permiso.

### Protección de información

- User Secrets.
- CORS explícito.
- DTOs declarados como records.
- Exclusión de hashes y campos internos.
- Validación de datos en los servicios.
- Errores controlados.
- Restricciones relacionales.
- Consultas filtradas antes de paginar.

## 15. Pruebas y aseguramiento de calidad

### 15.1 Resultados históricos del bloque Daniel

| Incremento | Resultado registrado |
| --- | --- |
| EF03 | 39 comprobaciones HTTP/configuración y 18 de host |
| EF04 | Reconstrucción SQL, restricciones e inicialización idempotente |
| EF05 | 51 comprobaciones HTTP/SQL |
| EF06 | 87 comprobaciones HTTP/SQL |
| EF07 | 111 comprobaciones HTTP/SQL y 111 comparaciones con Express |
| EF08 | 100 comprobaciones HTTP/SQL y 94 comparaciones de paridad |
| EF09 | 79 comprobaciones HTTP/SQL y 73 comparaciones de paridad |
| EF10 | Cinco respuestas y 18 extractos de código contrastados |
| EF11 | Recepción limpia y compilación; limitaciones registradas |

Estos resultados corresponden al bloque previamente desarrollado y no se presentan como nuevas ejecuciones de Francisco.

### 15.2 Resultados del bloque Francisco

| Incremento | Resultado |
| --- | --- |
| EF12 | Listados y detalle de solicitudes |
| EF13 | Envío, edición y cancelación |
| EF14 | Decisiones y membresías transaccionales |
| EF15 | 102 comprobaciones ejecutadas exitosamente |
| EF16 | 23 comprobaciones principales y 13 complementarias aprobadas |
| EF16 | 18 fragmentos del documento de respuestas contrastados |
| EF16 | Auditoría de 61 imágenes presentes y sin archivos dañados |
| EF17 | Consolidación documental y preparación de publicación |

Los resultados de EF15 y EF16 corresponden a las ejecuciones reportadas durante el desarrollo del bloque de Francisco.

### 15.3 Pruebas de contrato

Instalar las dependencias de Express si todavía no están disponibles:

```bash
cd servidor-js
npm ci
```

Desde servidor-net:

```bash
dotnet build --no-restore --warnaserror

node --check scripts/verify-participation-contract.mjs

node scripts/verify-participation-contract.mjs --confirm=InnovationHub_Final_Test
```

La ejecución de EF15 obtuvo:

```text
OK EF15: 102 comprobaciones ejecutadas
```

La suite utiliza la base SQL desechable y una instancia temporal de MongoDB.

No ejecutar contra una base que contenga datos de uso que deban preservarse.

### 15.4 Auditoría SQL

La auditoría comprueba la persistencia, las relaciones y la conservación del historial.

Archivo:

[Auditoría SQL EF15](pruebas/ef15-auditoria-solicitudes.sql)

### 15.5 Integración con React

Se realizaron comprobaciones sobre el cliente React ejecutado en modo real, incluyendo:

- Autenticación.
- Consulta y administración de iniciativas.
- Envío y consulta de solicitudes.
- Decisiones.
- Membresías.
- Visibilidad y autorización.
- Persistencia relacional.
- Verificación de tráfico HTTP.
- Limpieza de los datos sintéticos utilizados.

Evidencias:

- [Integración EF16](docs/ef16-integracion.md)
- [Capturas EF16](docs/capturas/entrega-final/ef16/20261209200848-e2ea/)
- [Evidencias de la entrega final](docs/evidencias/entrega-final/)

La compatibilidad se comprueba mediante las operaciones funcionales y la comparación del árbol del cliente y del contrato.

### 15.6 Verificación mediante Git

```bash
git diff 90a98950ec7b3f5002aea1f6b753aef1171ba1a3 HEAD -- cliente/

git diff 90a98950ec7b3f5002aea1f6b753aef1171ba1a3 HEAD -- docs/api-contract.md
```

La referencia corresponde al bloque recibido de Daniel.

La comparación con entrega-2 requiere confirmar primero la referencia académica realmente entregada.

## 16. Ejecución del servidor anterior

El servidor Express permanece en servidor-js.

Desde la raíz:

```bash
docker compose up -d
```

Consultar la configuración de MongoDB, el Replica Set, los datos iniciales y las variables de ambiente en:

[Servidor Express](servidor-js/README.md)

Instalar dependencias:

```bash
cd servidor-js
npm ci
```

Utilizar la configuración local del servidor y los comandos de arranque documentados en su README.

Para consumir Express desde React, configurar la URL real correspondiente a su API.

No ejecutar simultáneamente ambos servidores sobre el mismo puerto.

## 17. Distribución de responsabilidades

### Daniel Campos Sánchez — EF01 a EF11

| Incremento | Contribución |
| --- | --- |
| EF01 | Planificación y selección del alcance |
| EF02 | Preservación del servidor Express y compatibilidad |
| EF03 | Infraestructura ASP.NET Core |
| EF04 | Modelo relacional, migraciones y cuentas demo |
| EF05 | Registro, autenticación y sesiones |
| EF06 | Catálogos y perfiles |
| EF07 | Consultas de iniciativas |
| EF08 | Creación y modificación de iniciativas |
| EF09 | Archivado y eliminación |
| EF10 | Documento inicial de respuestas |
| EF11 | Verificación de recepción y continuidad técnica |

### Francisco José Torres Sandoval — EF12 a EF17

| Incremento | Contribución |
| --- | --- |
| EF12 | Consultas, filtros, paginación y permisos de solicitudes |
| EF13 | Creación, modificación y cancelación de solicitudes |
| EF14 | Aceptación, rechazo, membresías e historial |
| EF15 | Comparación del contrato, escenarios funcionales y auditoría SQL |
| EF16 | Integración con React, capturas, evidencias y respuestas |
| EF17 | Consolidación documental, instalación y preparación de entrega |

### Responsabilidades compartidas

- Compatibilidad entre implementaciones.
- Conservación del contrato HTTP.
- Cumplimiento de la rúbrica.
- Revisión de la documentación.
- Integridad del repositorio.
- Verificación del entregable académico.

## 18. Documento de respuestas

Las cinco preguntas obligatorias se desarrollan en:

[docs/respuestas.md](docs/respuestas.md)

| Pregunta | Contenido |
| --- | --- |
| 1 | Arquitectura ASP.NET Core |
| 2 | Entity Framework Core y relaciones |
| 3 | DTOs |
| 4 | Records |
| 5 | Comparación de servidores y bases de datos |

Las respuestas utilizan extractos del código del proyecto y evidencias del funcionamiento.

## 19. Limitaciones conocidas

Durante la recepción EF11 se registraron:

- 211 pruebas unitarias aprobadas y 23 omitidas.
- Dos errores heredados de ESLint relacionados con preserve-caught-error.
- Cuatro hallazgos de dependencias en cliente.
- Cinco hallazgos de dependencias en Express.
- Un límite heredado de carga de competencias en determinadas pantallas.

La compilación independiente del cliente fue exitosa durante EF11.

Estos hallazgos no se consideran resueltos sin una verificación posterior.

No se realizaron cambios arbitrarios de dependencias ni del cliente para ocultar limitaciones.

Las operaciones de proyectos quedan fuera del alcance migrado.

La aclaración sobre la sustitución de la presentación por respuestas y capturas fue comunicada por Daniel y se conserva separada del texto original de la consigna.

## 20. Documentación complementaria

### Documentación final

- [Consigna](docs/fuentes/consigna-entrega-final.md)
- [Plan de trabajo](docs/plan-entrega-final.md)
- [Matriz de evaluación](docs/matriz-evaluacion-entrega-final.md)
- [Contrato REST](docs/api-contract.md)
- [Modelo de datos](docs/modelo-datos.md)
- [Respuestas](docs/respuestas.md)
- [Instalación](docs/instalacion-entrega-final.md)
- [Integración React](docs/ef16-integracion.md)
- [Checklist de entrega](docs/ef17-checklist.md)

### Documentación técnica

- [Servidor .NET](servidor-net/README.md)
- [Servidor Express](servidor-js/README.md)
- [Cliente React](cliente/README.md)
- [SQL Server](docs/datos-sql-entrega-final.md)
- [Autenticación](docs/autenticacion-net.md)
- [Perfiles y catálogos](docs/perfiles-catalogos-net.md)
- [Consultas de iniciativas](docs/iniciativas-consultas-net.md)
- [Escritura de iniciativas](docs/iniciativas-escrituras-net.md)
- [Archivo y eliminación](docs/iniciativas-archivo-net.md)

### Evidencias históricas

- [EF03](docs/evidencias/entrega-final/ef03-verificacion.md)
- [EF04](docs/evidencias/entrega-final/ef04-verificacion.md)
- [EF05](docs/evidencias/entrega-final/ef05-verificacion.md)
- [EF06](docs/evidencias/entrega-final/ef06-verificacion.md)
- [EF07](docs/evidencias/entrega-final/ef07-verificacion.md)
- [EF08](docs/evidencias/entrega-final/ef08-verificacion.md)
- [EF09](docs/evidencias/entrega-final/ef09-verificacion.md)
- [EF11](docs/evidencias/entrega-final/ef11-recepcion.md)

### Conservación de antecedentes

La documentación original del Avance 1, Avance 2 y del bloque técnico previo a EF12 permanece disponible en el historial de Git.

Referencia histórica:

[README recibido de Daniel](https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub/blob/90a98950ec7b3f5002aea1f6b753aef1171ba1a3/README.md)

## 21. Entrega y versionado

Repositorio académico:

https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub

La etiqueta entrega-3 identifica el commit definitivo una vez completadas las verificaciones de publicación.

El archivo TXT entregado en Moodle contiene el enlace al repositorio.

Los commits reflejan los incrementos reales de desarrollo. No se alteran fechas ni autorías para simular actividad.

## 22. Conclusión

Innovation Hub demuestra la migración de un servidor basado en Express y MongoDB hacia ASP.NET Core, Entity Framework Core y SQL Server.

La implementación conserva el contrato HTTP y el cliente React, utiliza persistencia relacional, autenticación y autorización, y aplica transacciones para proteger el historial de las operaciones.

La separación entre controladores, servicios, DTOs y persistencia facilita el mantenimiento y permite comparar dos plataformas de desarrollo sobre un mismo dominio.

---

## Integrantes

Daniel Campos Sánchez

Francisco José Torres Sandoval

Universidad CENFOTEC — Programación Web Avanzada.

III cuatrimestre de 2026.

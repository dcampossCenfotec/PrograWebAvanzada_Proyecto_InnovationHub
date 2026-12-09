# Innovation Hub — Instalación de la entrega final

## Información académica

Universidad CENFOTEC  
Programación Web Avanzada — SOFT-12

Integrantes:

- Daniel Campos Sánchez
- Francisco José Torres Sandoval

## Arquitectura

React y Vite constituyen el cliente de la aplicación.

La implementación anterior utiliza Express y MongoDB.

La migración final utiliza ASP.NET Core, Entity Framework Core y SQL Server.

El contrato HTTP permanece como referencia común.

## Alcance migrado

- Registro.
- Inicio de sesión.
- Consulta de sesión.
- Cierre de sesión.
- CRUD A: iniciativas.
- CRUD B: solicitudes de participación.
- Listado y retiro de miembros.
- Catálogos y perfiles auxiliares.

La conversión a proyectos y las restantes funcionalidades del servidor anterior no forman parte de la migración seleccionada.

Se utiliza el nivel completo de autorización.

## Requisitos

- Git.
- Docker Desktop.
- Node.js 22.12 o superior.
- .NET SDK 10.0.404.
- Entity Framework Core 10.0.15.
- Python 3.
- SQL Server disponible en localhost:1433.

SQL Server Management Studio es opcional.

## Clonar el repositorio

```powershell
git clone https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub.git

cd PrograWebAvanzada_Proyecto_InnovationHub
```

## Backend .NET

```powershell
cd servidor-net

dotnet --version
dotnet tool restore
dotnet restore --locked-mode
dotnet build --no-restore --warnaserror
```

## Configuración privada

SQL Server debe estar disponible antes de inicializar la base.

Utilizar los asistentes de configuración existentes:

```powershell
python scripts/configure-local-connection.py
python scripts/configure-final-demo.py
```

Si Token:Key todavía no existe:

```powershell
python scripts/configure-token-key.py
```

No regenerar innecesariamente la clave del token porque se invalidarían las sesiones anteriores.

Los secretos se almacenan mediante User Secrets:

- ConnectionStrings:InnovationHub
- Demo:Password
- Token:Key

No incluir sus valores en GitHub, capturas ni documentos.

## Crear y verificar la base relacional

Desde servidor-net:

```powershell
dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=check

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=migrate

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=demo

dotnet run --no-build --launch-profile http -- --final-database=demo --final-operation=verify-demo
```

El proceso utiliza las migraciones existentes y prepara datos de demostración.

Repetir la inicialización no debe duplicar cuentas ni sobrescribir hashes previamente establecidos.

## Iniciar la API

```powershell
dotnet run --no-build --launch-profile http -- --final-database=demo
```

Dirección:

http://127.0.0.1:5080/api

Comprobación básica:

```powershell
Invoke-RestMethod http://127.0.0.1:5080/api/health
```

La respuesta de health no sustituye una prueba de conexión y persistencia SQL.

## Iniciar el cliente

Desde una terminal independiente, ubicada en la raíz:

```powershell
cd cliente

npm ci

$env:VITE_API_MODE = "real"
$env:VITE_API_BASE_URL = "http://127.0.0.1:5080/api"

npm run dev -- --host 127.0.0.1 --port 5173 --strictPort
```

Abrir:

http://localhost:5173

El origen localhost debe coincidir con la configuración CORS.

## Usuarios de demostración

| Usuario | Correo | Rol en los escenarios |
| --- | --- | --- |
| Ana | ana.owner@example.test | Propietaria |
| Luis | luis.applicant@example.test | Solicitante |
| Carla | carla.outsider@example.test | Usuaria ajena |
| Elena | elena.member@example.test | Miembro |
| Diego | diego.inactive@example.test | Usuario inactivo |

La contraseña corresponde al secreto Demo:Password utilizado al inicializar las cuentas.

Diego debe recibir HTTP 401 al intentar iniciar sesión.

## Pruebas de contrato

Instalar las dependencias del servidor Express:

```powershell
cd servidor-js
npm ci
```

Desde servidor-net:

```powershell
dotnet build --no-restore --warnaserror

node scripts/verify-participation-contract.mjs --confirm=InnovationHub_Final_Test
```

Este procedimiento reconstruye la base desechable InnovationHub_Final_Test e inicia una instancia temporal de MongoDB.

No debe utilizarse cuando otra persona está utilizando esa base de pruebas.

Ejecutar posteriormente:

pruebas/ef15-auditoria-solicitudes.sql

La auditoría verifica la persistencia de solicitudes, periodos de membresía y eventos históricos.

Las suites adicionales y las limitaciones conocidas se documentan en el plan de entrega y las evidencias.

## Documentación

- [README principal](../README.md)
- [Contrato HTTP](api-contract.md)
- [Modelo de datos](modelo-datos.md)
- [Plan de entrega](plan-entrega-final.md)
- [Matriz de evaluación](matriz-evaluacion-entrega-final.md)
- [Documento de respuestas](respuestas.md)
- [Integración React](ef16-integracion.md)

## Seguridad

- Contraseñas almacenadas mediante scrypt.
- Tokens opacos.
- Hash de token almacenado en el servidor.
- Autorización por identidad, propietario y visibilidad.
- CORS explícito.
- Validaciones realizadas en el servidor.
- DTOs para entrada y salida.
- Transacciones SQL para preservar relaciones e historial.

## Limitaciones

Los resultados históricos de Daniel registran un fallo heredado de ESLint y alertas de dependencias.

Estas limitaciones deben volver a comprobarse y documentarse sin alterar arbitrariamente React, los archivos lock ni el contrato HTTP.

Las evidencias históricas y las nuevas deben diferenciarse claramente.

## Publicación

La entrega-3 debe apuntar exclusivamente al commit final revisado y aprobado.

No crear una etiqueta entrega-2 sin comprobar la referencia histórica realmente entregada.

No publicar secretos ni documentos personales de handoff.

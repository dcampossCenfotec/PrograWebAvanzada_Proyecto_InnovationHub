# Plan de trabajo y cierre — Entrega final Innovation Hub

## 1. Información académica

| Información | Detalle |
| --- | --- |
| Universidad | Universidad CENFOTEC |
| Curso | SOFT-12 — Programación Web Avanzada |
| Docente | Álvaro Cordero Peña |
| Periodo | III cuatrimestre de 2026 |
| Proyecto | Innovation Hub |
| Fecha de entrega | 9 de diciembre de 2026 |
| Integrantes | Daniel Campos Sánchez y Francisco José Torres Sandoval |

## 2. Objetivo

Migrar el registro, inicio de sesión y dos CRUD del servidor Express hacia ASP.NET Core y Entity Framework Core, utilizando SQL Server y conservando el contrato HTTP definido durante el Avance 2.

El cliente React permanece como consumidor de ambas implementaciones.

## 3. Alcance aprobado

### Funcionalidades principales

- Registro e inicio de sesión.
- Consulta y cierre de sesión.
- CRUD A: iniciativas.
- CRUD B: solicitudes de participación.
- Operaciones auxiliares necesarias para las pantallas.
- Autorización completa.

### Operaciones auxiliares

- Categorías.
- Competencias.
- Directorio.
- Perfiles.
- Listado de miembros.
- Retiro de miembros.

### Exclusiones

- Migración completa de proyectos.
- Migración de todas las funcionalidades de Express.
- Integración de GitHub desde el nuevo servidor.
- Swagger/OpenAPI como requisito obligatorio.
- Implementación de CI/CD como requisito obligatorio.
- Validación declarativa como requisito obligatorio.
- CRUD administrativo de competencias.

## 4. Estrategia técnica

La entrega se construye sobre el código del Avance 2.

Se reutiliza la base técnica existente de ASP.NET Core cuando resulta compatible con la consigna.

Las entidades, relaciones y migraciones anteriores se conservan.

Las nuevas operaciones utilizan:

- Controladores.
- Servicios.
- DTOs declarados como records.
- DbContext.
- Consultas LINQ asincrónicas.
- Transacciones.
- Inyección de dependencias.
- Configuración mediante User Secrets.
- Errores contractuales.

No se modifica el contrato para acomodar diferencias de implementación.

## 5. Distribución de responsabilidades

| Integrante | Incrementos | Responsabilidad |
| --- | --- | --- |
| Daniel Campos Sánchez | EF01–EF11 | Infraestructura, persistencia, autenticación, iniciativas y recepción |
| Francisco José Torres Sandoval | EF12–EF17 | Solicitudes, membresías, pruebas, integración y cierre |

Los integrantes comparten la responsabilidad sobre la calidad del producto final y la documentación académica.

## 6. Inventario de operaciones

| Grupo | Cantidad | Responsable principal |
| --- | ---: | --- |
| Autenticación | 4 | Daniel |
| Usuarios y catálogos | 5 | Daniel |
| Iniciativas | 7 | Daniel |
| Solicitudes | 6 | Francisco |
| Membresías | 2 | Francisco |
| Total | 24 | Equipo |

GET /api/health se conserva como operación de infraestructura y no se contabiliza entre las 24 operaciones funcionales.

### Autenticación

- POST /api/auth/register
- POST /api/auth/login
- GET /api/auth/me
- POST /api/auth/logout

### Usuarios y catálogos

- GET /api/categories
- GET /api/skills
- GET /api/users
- GET /api/users/{id}
- PUT /api/users/me

### Iniciativas

- GET /api/initiatives
- GET /api/initiatives/mine
- GET /api/initiatives/{id}
- POST /api/initiatives
- PUT /api/initiatives/{id}
- POST /api/initiatives/{id}/archive
- DELETE /api/initiatives/{id}

### Solicitudes

- GET /api/requests
- GET /api/requests/{id}
- POST /api/initiatives/{id}/requests
- PUT /api/requests/{id}
- POST /api/requests/{id}/cancel
- POST /api/requests/{id}/decision

### Membresías

- GET /api/initiatives/{id}/members
- DELETE /api/initiatives/{id}/members/{userId}

## 7. Incrementos de Daniel

### EF01 — Alcance, fuente y trazabilidad

Responsable: Daniel.

Objetivo:

Establecer la interpretación de la consigna, los CRUD seleccionados, la autorización y la planificación.

Entregables:

- Plan de trabajo.
- Alcance técnico.
- Matriz de evaluación.
- Inventario de rutas.
- Distribución de responsabilidades.

Estado: realizado en el bloque recibido.

### EF02 — Estructura del servidor Express

Responsable: Daniel.

Objetivo:

Conservar la implementación del Avance 2 y organizarla en servidor-js.

Entregables:

- Express conservado.
- Referencias estructurales actualizadas.
- Regresiones documentadas.
- Compatibilidad histórica preservada.

Estado: realizado.

Evidencia:

[EF02](evidencias/entrega-final/ef02-verificacion.md)

### EF03 — Infraestructura ASP.NET Core

Responsable: Daniel.

Objetivo:

Establecer la infraestructura HTTP, servicios, records, errores y CORS.

Entregables:

- Controladores.
- Middleware.
- Resultados tipados.
- Configuración transversal.
- Health check.

Resultado registrado:

39 comprobaciones HTTP/configuración y 18 comprobaciones de host.

Estado: verificado en el bloque histórico.

Evidencia:

[EF03](evidencias/entrega-final/ef03-verificacion.md)

### EF04 — SQL Server y datos de demostración

Responsable: Daniel.

Objetivo:

Garantizar una base reproducible y cuentas utilizables.

Entregables:

- Entidades relacionales.
- DbContext.
- Restricciones.
- Migraciones.
- Inicialización de cuentas.
- Separación de bases Dev, Baseline y Test.

Resultado registrado:

Reconstrucción, restricciones, idempotencia e interoperabilidad de contraseñas.

Estado: verificado en el bloque histórico.

Evidencia:

[EF04](evidencias/entrega-final/ef04-verificacion.md)

### EF05 — Registro y sesiones

Responsable: Daniel.

Objetivo:

Implementar autenticación compatible con React.

Entregables:

- Registro.
- Login.
- Me.
- Logout.
- Hash scrypt.
- Tokens opacos.
- Expiración y revocación.

Resultado registrado:

51 comprobaciones HTTP/SQL y recorrido React.

Estado: verificado en el bloque histórico.

Evidencia:

[EF05](evidencias/entrega-final/ef05-verificacion.md)

### EF06 — Catálogos y perfiles

Responsable: Daniel.

Objetivo:

Migrar las operaciones auxiliares.

Entregables:

- Categorías.
- Competencias.
- Directorio.
- Perfiles.
- Actualización propia.
- Privacidad.

Resultado registrado:

87 comprobaciones HTTP/SQL y seis capturas React.

Estado: verificado en el bloque histórico.

Evidencia:

[EF06](evidencias/entrega-final/ef06-verificacion.md)

### EF07 — Consultas de iniciativas

Responsable: Daniel.

Objetivo:

Migrar listado general, listado propio y detalle.

Entregables:

- Filtros.
- Paginación.
- Visibilidad.
- Proyección DTO.
- Campos derivados de búsqueda y ordenamiento.

Resultado registrado:

- 111 comprobaciones HTTP/SQL.
- 111 comparaciones Express/MongoDB.
- Nueve capturas React.

Estado: verificado en el bloque histórico.

Evidencia:

[EF07](evidencias/entrega-final/ef07-verificacion.md)

### EF08 — Creación y modificación de iniciativas

Responsable: Daniel.

Objetivo:

Completar las escrituras de iniciativas.

Entregables:

- Creación.
- Modificación.
- Validaciones.
- Transacciones.
- Coordinación de Revision.
- Quinta migración.

Resultado registrado:

- 100 comprobaciones HTTP/SQL.
- 94 comparaciones exactas.
- Seis capturas React.

Estado: verificado en el bloque histórico.

Evidencia:

[EF08](evidencias/entrega-final/ef08-verificacion.md)

### EF09 — Archivado y eliminación

Responsable: Daniel.

Objetivo:

Implementar operaciones independientes de archivo y borrado.

Entregables:

- Archivado.
- Eliminación.
- Restricciones de historial.
- Verificación transaccional.
- Conflictos de estado.

Resultado registrado:

- 79 comprobaciones HTTP/SQL.
- 73 comparaciones de paridad.

El recorrido visual quedó pendiente inicialmente por indisponibilidad del navegador.

La integración EF16 retoma las verificaciones visuales y de persistencia relacionadas.

Estado histórico: backend verificado; limitación visual inicial registrada.

Evidencia:

[EF09](evidencias/entrega-final/ef09-verificacion.md)

### EF10 — Documento de respuestas

Responsable: Daniel.

Objetivo:

Redactar las cinco preguntas de la consigna.

Entregables:

- Arquitectura.
- Entity Framework.
- DTOs.
- Records.
- Comparación de servidores y bases.

Resultado histórico:

18 fragmentos contrastados y capturas auténticas.

Estado: documento inicial realizado; revisión posterior en EF16.

Evidencia:

[Respuestas](respuestas.md)

### EF11 — Recepción técnica

Responsable: Daniel.

Objetivo:

Preparar la continuidad del proyecto.

Entregables:

- Revisión de una copia limpia.
- Documentación técnica.
- Registro de limitaciones.
- Plan de continuidad.
- Referencia de recepción.

Commit técnico entregado:

90a98950ec7b3f5002aea1f6b753aef1171ba1a3

Estado: realizado.

Evidencia:

[EF11](evidencias/entrega-final/ef11-recepcion.md)

## 8. Incrementos de Francisco

### EF12 — Listados y detalle de solicitudes

Responsable: Francisco.

Objetivo:

Implementar las operaciones de lectura del CRUD B.

Operaciones:

- GET /api/requests.
- GET /api/requests/{id}.

Contribuciones:

- Consultas scope mine y received.
- Restricción de resultados por actor.
- Filtros de iniciativa, estado, competencia, rol y fechas.
- Ordenamiento.
- Paginación.
- DTOs de salida.
- Validación de consultas.
- Control de privacidad.

Archivos principales:

- servidor-net/Dtos/ParticipationRequestDtos.cs
- servidor-net/Servicios/ParticipationValidation.cs
- servidor-net/Servicios/RequestsService.cs
- servidor-net/Controllers/RequestsController.cs
- servidor-net/Infraestructura/ContractApi.cs

Criterios de aceptación:

- Solicitudes propias y recibidas correctamente diferenciadas.
- Acceso restringido al solicitante y propietario.
- Parámetros inválidos rechazados.
- Autorización aplicada antes del total.
- Respuestas compatibles con el contrato.

Mensaje del incremento:

feat(solicitudes): incorporar listados y detalle con permisos por participante

Estado: implementado e incluido en las verificaciones integradas posteriores.

### EF13 — Creación, edición y cancelación

Responsable: Francisco.

Objetivo:

Completar las operaciones de escritura del CRUD B previas a la decisión.

Operaciones:

- POST /api/initiatives/{id}/requests.
- PUT /api/requests/{id}.
- POST /api/requests/{id}/cancel.

Contribuciones:

- DTOs de creación y modificación.
- Validaciones de campos.
- Verificación de competencia propia y activa.
- Restricciones de duplicados.
- Protección de estados terminales.
- Coordinación de Revision.
- Transacciones.
- Conservación del historial.

Archivos principales:

- servidor-net/Dtos/RequestWriteDtos.cs
- servidor-net/Servicios/RequestWriteValidation.cs
- servidor-net/Servicios/RequestsService.Transactions.cs
- servidor-net/Servicios/RequestsService.Writes.cs
- servidor-net/Controllers/RequestsController.Writes.cs

Criterios de aceptación:

- Creación válida con HTTP 201.
- Edición por el solicitante.
- Cancelación sin eliminación física.
- Rechazo de solicitudes incompatibles.
- Conservación de intentos históricos.
- Nuevo identificador para cada nuevo intento.

Mensaje del incremento:

feat(solicitudes): implementar envio, edicion y cancelacion conservando el historial

Estado: implementado e incluido en las verificaciones integradas posteriores.

### EF14 — Decisiones y membresías

Responsable: Francisco.

Objetivo:

Completar los flujos de participación y administración del equipo.

Operaciones:

- POST /api/requests/{id}/decision.
- GET /api/initiatives/{id}/members.
- DELETE /api/initiatives/{id}/members/{userId}.

Contribuciones:

- Aceptación.
- Rechazo.
- Creación de membresía.
- Eventos de ingreso.
- Listado de integrantes activos.
- Retiro de integrantes.
- Eventos de retiro.
- Coordinación concurrente.
- Protección de relaciones.
- Reincorporación mediante nuevos periodos.

Archivos principales:

- servidor-net/Dtos/MembershipDtos.cs
- servidor-net/Servicios/RequestDecisionValidation.cs
- servidor-net/Servicios/RequestsService.Decisions.cs
- servidor-net/Servicios/RequestsService.Members.cs
- servidor-net/Controllers/RequestsController.Decisions.cs
- servidor-net/Controllers/MembersController.cs

Criterios de aceptación:

- Solo el propietario puede decidir.
- Aceptar genera membresía y evento.
- Rechazar no genera membresía.
- Retirar conserva historial.
- No duplicar periodos activos.
- No retirar al propietario.
- Mantener consistencia frente a operaciones incompatibles.

Mensaje del incremento:

feat(solicitudes): resolver decisiones y mantener membresias de forma transaccional

Estado: implementado e incluido en las verificaciones integradas posteriores.

### EF15 — Contrato y regresiones

Responsable: Francisco.

Objetivo:

Verificar los flujos migrados mediante pruebas de integración contra Express/MongoDB y ASP.NET Core/SQL Server.

Entregables:

- Comparador contractual.
- Escenarios positivos.
- Escenarios negativos.
- Validaciones de sesión.
- Validaciones de permisos.
- Validaciones de estados.
- Comprobaciones de concurrencia contempladas.
- Auditoría de persistencia.

Archivos principales:

- servidor-net/scripts/verify-participation-contract.mjs
- pruebas/ef15-auditoria-solicitudes.sql

Comando de verificación:

```bash
node scripts/verify-participation-contract.mjs --confirm=InnovationHub_Final_Test
```

Resultado reportado:

```text
OK EF15: 102 comprobaciones ejecutadas
```

La prueba utiliza una base SQL aislada y una instancia temporal de MongoDB.

El resultado representa las comprobaciones ejecutadas por la suite y no una cobertura exhaustiva de todas las posibles combinaciones del contrato.

Mensaje del incremento:

test(contrato): verificar autenticacion y CRUD migrados contra Express y SQL Server

Estado: ejecución satisfactoria reportada.

### EF16 — React, evidencias y respuestas

Responsable: Francisco.

Objetivo:

Verificar el funcionamiento de los flujos migrados mediante el cliente React original y completar las evidencias académicas.

Actividades:

- Configuración de React en modo real.
- Autenticación.
- Registro y perfil.
- Operaciones de iniciativas.
- Solicitudes propias y recibidas.
- Envío, edición y cancelación.
- Aceptación y rechazo.
- Administración del equipo.
- Validación de visibilidad.
- Validación de autorización.
- Persistencia en SQL Server.
- Comprobación de tráfico HTTP.
- Revisión de los cinco apartados académicos.
- Verificación de imágenes.
- Limpieza de datos sintéticos.

Resultados reportados:

| Verificación | Resultado |
| --- | --- |
| Suite principal | 23/23 |
| Suite complementaria | 13/13 |
| Fragmentos de código | 18/18 |
| Auditoría de imágenes | 61 presentes; ninguna dañada |
| Persistencia SQL | Verificada |
| Tráfico HTTP | Verificado |
| Visibilidad y autorización | Verificadas |
| Comparación Git | Verificada |
| Limpieza | Satisfactoria |

La auditoría de imágenes corresponde al conjunto revisado, incluyendo evidencias de la entrega.

Ubicación de capturas EF16:

docs/capturas/entrega-final/ef16/20261209200848-e2ea/

Documentación:

- [Integración EF16](ef16-integracion.md)
- [Respuestas](respuestas.md)
- [Capturas EF16](capturas/entrega-final/ef16/20261209200848-e2ea/)

Mensaje del incremento:

test(integracion): verificar flujos desde React y completar documento de respuestas

Estado: verificaciones reportadas; publicación sujeta a revisión del repositorio.

### EF17 — Consolidación y preparación de entrega

Responsable: Francisco.

Objetivo:

Preparar una entrega académica coherente, documentada y reproducible.

Entregables:

- README principal.
- README del servidor .NET.
- Modelo de datos.
- Plan de trabajo consolidado.
- Matriz de evaluación.
- Guía de instalación.
- Checklist de publicación.
- Archivo TXT para Moodle.
- Etiqueta entrega-3.

Actividades:

- Sincronizar documentación con el alcance.
- Incorporar responsabilidades de ambos integrantes.
- Registrar resultados históricos y finales.
- Conservar evidencias auténticas.
- Verificar instrucciones de instalación.
- Revisar secretos.
- Revisar referencias Git.
- Comprobar enlaces y archivos.
- Preparar la publicación.

Mensaje del incremento:

chore(entrega): completar instalacion reproducible y preparar entrega-3

Estado: consolidación documental preparada; validación final y publicación pendientes de confirmación.

## 9. Resumen de incrementos

| Incremento | Responsable | Estado técnico |
| --- | --- | --- |
| EF01 | Daniel | Realizado |
| EF02 | Daniel | Realizado |
| EF03 | Daniel | Verificado |
| EF04 | Daniel | Verificado |
| EF05 | Daniel | Verificado |
| EF06 | Daniel | Verificado |
| EF07 | Daniel | Verificado |
| EF08 | Daniel | Verificado |
| EF09 | Daniel | Backend verificado; pendiente visual histórico retomado en EF16 |
| EF10 | Daniel | Documento inicial realizado |
| EF11 | Daniel | Recepción realizada |
| EF12 | Francisco | Implementado |
| EF13 | Francisco | Implementado |
| EF14 | Francisco | Implementado |
| EF15 | Francisco | Ejecución satisfactoria reportada |
| EF16 | Francisco | Verificaciones satisfactorias reportadas |
| EF17 | Francisco | Documentación y cierre en preparación |

Los estados técnicos no constituyen una certificación independiente de los commits publicados.

La existencia y autoría de cada commit se comprueba mediante Git.

## 10. Estrategia de calidad

Cada incremento contempla:

1. Identificación del requisito.
2. Diseño.
3. Implementación.
4. Compilación.
5. Verificación funcional.
6. Corrección de discrepancias.
7. Evidencia.
8. Documentación.
9. Revisión de cambios.
10. Commit y publicación.

No se generan evidencias simuladas.

Las verificaciones históricas se distinguen de las nuevas ejecuciones.

## 11. Evidencias

Directorios:

- docs/evidencias/entrega-final/
- docs/capturas/entrega-final/

Los resultados deben permitir identificar:

- Escenario.
- Fecha.
- Ambiente.
- Operación ejecutada.
- Resultado.
- Evidencia correspondiente.
- Limitaciones cuando existan.

No se incluyen secretos ni tokens completos.

## 12. Riesgos y limitaciones

| Riesgo | Tratamiento |
| --- | --- |
| Cambios incompatibles en React | Comparación Git y configuración por ambiente |
| Diferencias contractuales | Pruebas de paridad |
| Datos inconsistentes | Transacciones y restricciones SQL |
| Escrituras concurrentes | Revision e índices únicos |
| Credenciales publicadas | User Secrets y revisión Git |
| Destrucción accidental de datos | Bases separadas |
| Documentación obsoleta | Consolidación EF17 |
| Capturas incorrectas | Auditoría de imágenes y resultados |
| Dependencias vulnerables | Registro de hallazgos y evaluación de cambios |
| Referencia histórica incorrecta | Corroboración antes de etiquetar |

Se conservan los hallazgos de lint y dependencias detectados durante EF11.

No se modifican fechas ni autorías.

La referencia entrega-2 debe corresponder a la versión efectivamente entregada.

## 13. Verificación final

- [x] Alcance y CRUD seleccionados.
- [x] Implementación de infraestructura.
- [x] Modelo relacional.
- [x] Registro e inicio de sesión.
- [x] CRUD de iniciativas.
- [x] CRUD de solicitudes.
- [x] Operaciones de membresía.
- [x] Pruebas integradas EF15 reportadas.
- [x] Comprobaciones EF16 reportadas.
- [x] Cinco preguntas desarrolladas.
- [x] Evidencias visuales auditadas.
- [ ] Reconstrucción final desde copia limpia posterior a todos los cambios.
- [ ] Revisión del índice y archivos de publicación.
- [ ] Confirmación de referencia entrega-2.
- [ ] Commit definitivo EF17.
- [ ] Etiqueta entrega-3 publicada.
- [ ] Archivo TXT entregado en Moodle.

Las casillas de publicación se actualizan únicamente después de ejecutar las acciones correspondientes.

## 14. Referencias

- [README](../README.md)
- [Consigna](fuentes/consigna-entrega-final.md)
- [Contrato](api-contract.md)
- [Modelo de datos](modelo-datos.md)
- [Matriz](matriz-evaluacion-entrega-final.md)
- [Respuestas](respuestas.md)
- [Instalación](instalacion-entrega-final.md)
- [Checklist](ef17-checklist.md)

El plan detallado original, incluyendo los checklists y escenarios específicos definidos antes de la implementación de EF12, permanece disponible en:

[Plan original recibido en EF11](https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub/blob/90a98950ec7b3f5002aea1f6b753aef1171ba1a3/docs/plan-entrega-final.md)

---

Daniel Campos Sánchez.

Francisco José Torres Sandoval.

Universidad CENFOTEC — 2026.

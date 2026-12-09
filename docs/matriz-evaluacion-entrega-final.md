# Matriz de evaluación y evidencias — Innovation Hub

## 1. Información general

Universidad CENFOTEC.

Curso: SOFT-12 — Programación Web Avanzada.

Docente: Álvaro Cordero Peña.

Entrega final: 9 de diciembre de 2026.

Integrantes:

- Daniel Campos Sánchez.
- Francisco José Torres Sandoval.

## 2. Objetivo

Relacionar los requisitos de la consigna con la implementación, las pruebas funcionales, las evidencias y el documento de respuestas de Innovation Hub.

La matriz constituye un instrumento de verificación interna del equipo.

La calificación definitiva corresponde al docente.

## 3. Distribución de la evaluación

| Componente | Criterios | Puntaje máximo | Peso |
| --- | --- | ---: | ---: |
| Producto funcional | 1 al 8 | 32 | 80 % |
| Documento de respuestas | 9 al 13 | 20 | 20 % |
| Total | 13 criterios | 52 | 100 % |

Cada criterio se evalúa sobre un máximo de cuatro puntos.

Los criterios del producto representan individualmente un 10 % de la nota base cien.

Los criterios del documento representan individualmente un 4 %.

## 4. Matriz de criterios

| ID | Criterio | Implementación | Evidencia relacionada | Estado interno |
| --- | --- | --- | --- | --- |
| C01 | Cumplimiento del contrato | Rutas migradas, JSON, códigos HTTP y React conservado | EF07–09, EF15, EF16 | Verificación reportada |
| C02 | Funcionalidad | Autenticación, iniciativas y solicitudes | EF05–09, EF12–16 | Verificación reportada |
| C03 | Estructura por capas | Controllers, Servicios, Datos, Dtos y Modelos | EF03, EF12–14 | Implementado |
| C04 | Modelo relacional | 14 tablas, restricciones, relaciones y migraciones | EF04, EF07–08, EF15–16 | Verificado históricamente; reconstrucción final por confirmar |
| C05 | Entidades, DbContext y EF | Consultas async, proyecciones y persistencia | EF06–09, EF12–15 | Implementado y probado |
| C06 | DTOs y records | Separación de entidades, entrada y salida | EF03, EF05–09, EF12–14 | Implementado |
| C07 | Reglas de negocio y autorización | Propiedad, visibilidad, estados y conflictos | EF05, EF07–09, EF12–16 | Verificación reportada |
| C08 | Autenticación y secretos | Scrypt, tokens opacos, revocación y User Secrets | EF04–05, EF15–16 | Verificación reportada |
| C09 | Documento: arquitectura | Recorrido completo de petición | EF10, EF16 | Respuesta desarrollada |
| C10 | Documento: Entity Framework | Relaciones, consultas y tracking | EF10, EF16 | Respuesta desarrollada |
| C11 | Documento: DTO | Comparación de entidad, entrada y salida | EF10, EF16 | Respuesta desarrollada |
| C12 | Documento: records | Records posicionales, inmutabilidad y entidades | EF10, EF16 | Respuesta desarrollada |
| C13 | Documento: comparación | Express/MongoDB y ASP.NET Core/SQL Server | EF10, EF15–16 | Respuesta desarrollada |

## 5. C01 — Cumplimiento del contrato

### Meta de evaluación

Conservar el comportamiento definido en el contrato del Avance 2 y utilizar React sin modificaciones de código para las operaciones migradas.

### Implementación

- Prefijo /api.
- Rutas compatibles.
- Verbos HTTP.
- Formato JSON.
- Respuestas paginadas.
- Errores contractuales.
- Tokens compatibles.
- Configuración de URL mediante variables de ambiente.

### Evidencias

- Comparaciones históricas EF07, EF08 y EF09.
- Suite EF15 con 102 comprobaciones reportadas.
- Integración EF16.
- Comparación Git del cliente y contrato.
- Comprobación de tráfico HTTP.

### Archivos

- [Contrato API](api-contract.md)
- [Comparador EF15](../servidor-net/scripts/verify-participation-contract.mjs)
- [Integración EF16](ef16-integracion.md)

### Estado

Verificación funcional reportada.

La identificación factual de la referencia académica entrega-2 debe corroborarse antes del cierre definitivo.

## 6. C02 — Funcionalidad

### Meta de evaluación

Registro e inicio de sesión y los dos CRUD seleccionados funcionando desde React.

### Autenticación

- Registro.
- Login.
- Me.
- Logout.

### CRUD A

- Crear iniciativa.
- Listar iniciativas.
- Consultar detalle.
- Editar.
- Archivar.
- Eliminar conforme al dominio.

### CRUD B

- Enviar solicitud.
- Listar propias y recibidas.
- Consultar detalle.
- Editar.
- Cancelar.
- Aceptar.
- Rechazar.

### Funciones auxiliares

- Catálogos.
- Perfiles.
- Listado de integrantes.
- Retiro de integrantes.

### Evidencias

- EF05–EF09.
- EF12–EF14.
- EF15.
- EF16.

### Estado

Implementación y verificaciones de integración reportadas.

## 7. C03 — Arquitectura por capas

### Meta de evaluación

Separar las responsabilidades de cada componente.

| Capa | Responsabilidad |
| --- | --- |
| Controllers | Recepción y traducción HTTP |
| Servicios | Validación y reglas de negocio |
| Datos | Contexto y configuración |
| Modelos | Entidades |
| Dtos | Entrada y salida |
| Infraestructura | Configuración transversal |

Los controladores reciben servicios mediante inyección de dependencias.

No deben ejecutar consultas SQL directamente.

### Evidencias

- Código fuente del servidor.
- Pregunta 1.
- Infraestructura EF03.
- Controladores y servicios EF12–EF14.

### Estado

Implementado.

## 8. C04 — Modelo relacional

### Meta de evaluación

Representar el dominio mediante tablas, claves, restricciones y una base reproducible.

### Implementación

- 14 tablas de dominio.
- Claves primarias.
- Claves foráneas.
- Relaciones uno a muchos.
- Relaciones muchos a muchos.
- Claves compuestas.
- Restricciones CHECK.
- Índices únicos filtrados.
- Cinco migraciones.
- Datos de demostración.
- Bases separadas para desarrollo y pruebas.

### Evidencias

- [Modelo de datos](modelo-datos.md)
- [Migraciones](../servidor-net/Migrations/)
- [Configuraciones](../servidor-net/Datos/Configuraciones/)
- [Verificación EF04](evidencias/entrega-final/ef04-verificacion.md)
- [Auditoría SQL](../pruebas/ef15-auditoria-solicitudes.sql)

### Estado

Reconstrucción y restricciones verificadas en el bloque histórico.

Persistencia final reportada durante EF15 y EF16.

Reconstrucción de una copia limpia posterior a todos los cambios: comprobación de cierre EF17.

## 9. C05 — Entity Framework Core

### Meta de evaluación

Utilizar correctamente entidades, navegaciones, DbContext, consultas y seguimiento de cambios.

### Implementación

- DbSet por entidad.
- Relaciones configuradas.
- Consultas asincrónicas.
- AsNoTracking.
- Select a DTO.
- Where.
- LongCountAsync.
- Skip.
- Take.
- ToListAsync.
- FindAsync.
- SaveChangesAsync.
- Transacciones.
- Token de concurrencia Revision.

### Evidencias

- Consultas EF07.
- Escrituras EF08.
- Archivado y eliminación EF09.
- Consultas EF12.
- Escrituras EF13.
- Decisiones y membresías EF14.
- Pregunta 2.
- Persistencia EF15 y EF16.

### Estado

Implementado y probado dentro de los escenarios reportados.

## 10. C06 — DTOs y records

### Meta de evaluación

No exponer entidades directamente y utilizar records para los mensajes del contrato.

### Implementación

- DTOs de creación.
- DTOs de actualización.
- DTOs de salida.
- DTOs de solicitudes.
- DTOs de decisiones.
- DTOs de membresías.
- Proyecciones mediante Select.

### Protección

No exponer directamente:

- PasswordHash.
- TokenHash.
- Revision.
- Campos derivados internos.
- Relaciones completas no autorizadas.

### Evidencias

- [DTOs](../servidor-net/Dtos/)
- Pregunta 3.
- Pregunta 4.
- Respuestas HTTP verificadas.

### Estado

Implementado.

## 11. C07 — Reglas de negocio y autorización

### Meta de evaluación

Aplicar validaciones y permisos mediante los servicios y conservar los códigos del contrato.

### Autorización seleccionada

Nivel completo.

### Reglas contempladas

- Identidad de sesión.
- Propiedad de iniciativas.
- Visibilidad.
- Privacidad de solicitudes.
- Competencia ofrecida válida.
- Solicitudes pendientes únicas.
- Membresías activas únicas.
- Estados terminales.
- Transacciones.
- Retiro con historial.
- Archivado independiente de eliminación.
- Protección de historial.
- Concurrencia.

### Códigos

| Código | Aplicación |
| --- | --- |
| 400 | Validación |
| 401 | Autenticación |
| 403 | Autorización |
| 404 | Recurso inexistente o no revelable |
| 409 | Estado, duplicados o concurrencia |

### Evidencias

- EF07–EF09.
- EF12–EF15.
- EF16.
- Auditoría SQL.

### Estado

Implementación y verificaciones reportadas.

Las pruebas no representan cobertura exhaustiva de todas las combinaciones concurrentes posibles.

## 12. C08 — Autenticación y secretos

### Meta de evaluación

Proteger las contraseñas, utilizar sesiones compatibles y mantener los secretos fuera del repositorio.

### Implementación

- Hash scrypt.
- Tokens opacos.
- Protección HMAC-SHA-256 del token almacenado.
- Expiración.
- Revocación.
- Rutas protegidas.
- User Secrets.
- CORS explícito.

### Evidencias

- [Autenticación](autenticacion-net.md)
- [EF05](evidencias/entrega-final/ef05-verificacion.md)
- EF15.
- EF16.
- Instrucciones de instalación.

### Estado

Verificación funcional reportada.

La revisión final de secretos versionados corresponde a EF17.

## 13. C09 — Documento de arquitectura

### Requisito

Explicar una petición real utilizando el controlador, servicio, contexto o entidad y DTO.

### Evidencia

Pregunta 1 de respuestas.md.

El documento explica el recorrido de la petición desde React hasta SQL Server y el retorno de la respuesta.

### Estado

Respuesta desarrollada y sometida a control de fragmentos.

## 14. C10 — Documento de Entity Framework

### Requisito

Explicar una relación relacional, consulta, generación de SQL, ejecución y persistencia de cambios.

### Evidencia

Pregunta 2 de respuestas.md.

Incluye relaciones, consultas LINQ, seguimiento de entidades, SaveChangesAsync y concurrencia mediante Revision.

### Estado

Respuesta desarrollada.

Las consultas SQL estimadas deben distinguirse de las capturadas durante una ejecución real.

## 15. C11 — Documento de DTO

### Requisito

Comparar una entidad con los DTOs de entrada y salida de una operación.

### Evidencia

Pregunta 3 de respuestas.md.

Explica los campos controlados por el servidor, la proyección y los riesgos de exponer entidades.

### Estado

Respuesta desarrollada.

## 16. C12 — Documento de records

### Requisito

Mostrar al menos dos records reales y explicar su utilización.

### Evidencia

Pregunta 4 de respuestas.md.

Explica:

- Record frente a class.
- Constructor posicional.
- Propiedades init.
- Igualdad por valor.
- Deconstruct.
- Expresión with.
- Inmutabilidad superficial.
- Separación de entidades y DTOs.

### Estado

Respuesta desarrollada.

## 17. C13 — Comparación de servidores y bases

### Requisito

Comparar una misma operación en ambas implementaciones.

### Evidencia

Pregunta 5 de respuestas.md.

Se contrastan:

- Express.
- ASP.NET Core.
- MongoDB.
- SQL Server.
- Mongoose.
- Entity Framework Core.
- Relaciones documentales y relacionales.
- Responsabilidades de los frameworks.
- Ventajas y costos.

### Estado

Respuesta desarrollada.

## 18. Catálogo de casos de aceptación

Los identificadores se conservan del plan original.

Las siguientes tablas describen resultados esperados y sirven para consultar las evidencias.

No deben interpretarse como afirmación de que cada combinación fue ejecutada individualmente.

### 18.1 Contrato

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| CT01 | Comparación de cliente y contrato | Sin cambios incompatibles |
| CT02 | JSON, UUID, query y campos inválidos | HTTP 400 contractual |
| CT03 | Sesión y permisos inválidos | 401, 403 o 404 |
| CT04 | Creación, eliminación y errores | 201/Location, 204 vacío y errores contractuales |
| CT05 | Filtros, ordenamiento y paginación | Resultados y totales correctos |
| CT06 | Comparación de ambos servidores | Compatibilidad semántica |

### 18.2 Arquitectura

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| AR01 | Inspección de capas y DI | Responsabilidades separadas |
| AR02 | Recorrido de una petición | Controlador, servicio, EF y DTO |

### 18.3 Base de datos

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| DB01 | Reconstrucción | Esquema y restricciones creados |
| DB02 | Inicialización repetida | Sin duplicación |
| DB03 | Datos inválidos y rollback | Integridad conservada |
| DB04 | Guardas de destino | Protección de otras bases |
| DB05 | Consultas y actualización EF | Filtrado SQL y persistencia |

### 18.4 DTOs

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| DT01 | Respuestas y records | Sin entidades o secretos expuestos |
| DT02 | Perfil propio y ajeno | Privacidad respetada |

### 18.5 Autenticación

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| AU01 | Registro válido e inválido | 201, 400 o 409 |
| AU02 | Login y cuenta inactiva | 200 o 401 |
| AU03 | Consulta de sesión | 200 o 401 |
| AU04 | Logout | 204 y revocación |
| AU05 | Almacenamiento protegido | Hash y secretos privados |
| AU06 | Registro, perfil y solicitud | Flujo integrado funcional |

### 18.6 Iniciativas

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| IN01 | Crear y editar | Persistencia correcta |
| IN02 | Datos inválidos | 400 sin cambios parciales |
| IN03 | Visibilidad | Acceso según actor |
| IN04 | Draft y archived | Restricciones contractuales |
| IN05 | Archivo | Historia conservada |
| IN06 | Eliminación permitida | 204 sin huérfanos |
| IN07 | Eliminación con historia | 409 sin eliminar |
| IN08 | Estimación y concurrencia | Consistencia |

### 18.7 Solicitudes y membresías

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| SO01 | Mine, received y detalle | Privacidad y permisos correctos |
| SO02 | Envío válido | 201 y estado pending |
| SO03 | Duplicados y competencia inválida | 400 o 409 |
| SO04 | Edición propia, ajena y terminal | 200, 403 o 409 |
| SO05 | Cancelación y nuevo intento | Historia conservada |
| SO06 | Aceptación y rechazo | Transición y membresía correspondientes |
| SO07 | Operaciones concurrentes | Un resultado consistente |
| SO08 | Listado y retiro de integrantes | Periodos e historial conservados |
| SO09 | Iniciativas archivadas o convertidas | Reglas de estado respetadas |

### 18.8 Integración visual

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| UI01 | Registro, login y logout | Sesión funcional |
| UI02 | CRUD A | Operaciones y estados visibles |
| UI03 | CRUD B y membresías | Participación y persistencia |
| UI04 | Rutas auxiliares y persistencia | Datos coherentes tras recarga |

## 19. Resultados históricos de Daniel

| Incremento | Verificación | Resultado registrado |
| --- | --- | --- |
| EF03 | Infraestructura | 39 + 18 comprobaciones |
| EF04 | SQL | Reconstrucción y restricciones |
| EF05 | Autenticación | 51 HTTP/SQL |
| EF06 | Perfiles y catálogos | 87 HTTP/SQL |
| EF07 | Consultas de iniciativas | 111 HTTP/SQL y 111 comparaciones |
| EF08 | Escrituras | 100 HTTP/SQL y 94 comparaciones |
| EF09 | Archivado y eliminación | 79 HTTP/SQL y 73 comparaciones |
| EF10 | Documento | Cinco respuestas y 18 extractos |
| EF11 | Recepción | Compilación y resultados registrados |

Las pruebas históricas mantienen sus propias limitaciones.

El bloqueo inicial del navegador durante EF09 permanece registrado como antecedente.

## 20. Resultados de Francisco

### EF12

Cobertura implementada:

- SO01.
- Consultas.
- Filtros.
- Paginación.
- Privacidad.

### EF13

Cobertura implementada:

- SO02.
- SO03.
- SO04.
- SO05.
- Validaciones.
- Historial.
- Transacciones.

### EF14

Cobertura implementada:

- SO06.
- SO07.
- SO08.
- SO09.
- Decisiones.
- Membresías.
- Eventos.
- Concurrencia.

La cobertura indicada corresponde al alcance técnico de cada incremento.

Los resultados individuales deben consultarse en los registros de ejecución.

### EF15

Resultado reportado:

```text
OK EF15: 102 comprobaciones ejecutadas
```

Áreas relacionadas:

- Autenticación.
- Contrato.
- Iniciativas.
- Solicitudes.
- Membresías.
- Estados.
- Permisos.
- Persistencia.
- Concurrencia contemplada.

### EF16

| Verificación | Resultado reportado |
| --- | --- |
| Ejecución principal | 23/23 |
| Ejecución complementaria | 13/13 |
| Control de fragmentos | 18/18 |
| Auditoría del conjunto de imágenes | 61 imágenes presentes |
| Imágenes dañadas | 0 |
| Persistencia SQL | Verificada |
| Network | Verificado |
| Visibilidad y autorización | Verificadas |
| Comparación Git | Verificada |
| Limpieza | Satisfactoria |

Directorio de capturas:

[capturas/entrega-final/ef16/20261209200848-e2ea/](capturas/entrega-final/ef16/20261209200848-e2ea/)

Registros complementarios reportados:

- resultado.json.
- resultado-complementario.json.
- 35-control-fragmentos.json.

Consultar los archivos efectivamente generados y versionados para determinar el resultado individual de cada caso.

### EF17

Cobertura documental:

- README.
- README del servidor.
- Modelo de datos.
- Plan.
- Matriz.
- Instalación.
- Checklist.

La verificación de una copia limpia y la publicación final deben registrarse después de su ejecución.

## 21. Validación de las cinco preguntas

| Pregunta | Evidencia exigida |
| --- | --- |
| P1 | Controlador, servicio, contexto o entidad y DTO |
| P2 | Relación, consulta, SQL y modificación |
| P3 | Entidad, DTO de entrada, DTO de salida y mapping |
| P4 | Dos records reales y explicación técnica |
| P5 | Misma operación en ambas implementaciones |

Archivo entregable:

[respuestas.md](respuestas.md)

Se debe mantener correspondencia entre cada fragmento y el código real del repositorio.

El resultado reportado durante EF16 fue de 18/18 fragmentos contrastados.

## 22. Instrucciones adicionales de la consigna

| Instrucción | Resolución |
| --- | --- |
| ASP.NET Core | Implementado |
| Entity Framework Core | Implementado |
| SQL Server | Implementado |
| Un CRUD A | Iniciativas |
| Un CRUD B | Solicitudes |
| Autenticación | Implementada |
| Autorización | Nivel completo |
| React conservado | Comparación Git y configuración de URL |
| Express conservado | servidor-js |
| DTOs records | Implementados |
| Base reproducible | Cinco migraciones |
| Datos iniciales | Inicialización privada |
| Secretos | User Secrets |
| CORS | Origen explícito |
| Cinco respuestas | docs/respuestas.md |
| Evidencias | Capturas y registros |
| README | Consolidación EF17 |
| Historial | Revisión de commits reales |
| entrega-3 | Publicación pendiente de comprobación |
| Archivo TXT | Preparado para Moodle |

La aclaración sobre la sustitución de la presentación por respuestas y capturas fue comunicada por Daniel.

La consigna original y dicha aclaración deben conservarse diferenciadas.

## 23. Limitaciones

### Cliente

Durante EF11 se registraron 211 pruebas unitarias aprobadas y 23 omitidas.

El comando npm test presentó dos errores de ESLint relacionados con preserve-caught-error.

La compilación independiente fue satisfactoria.

### Dependencias

Se registraron cuatro hallazgos en el cliente y cinco en Express durante EF11, incluidos hallazgos críticos.

No se consideran resueltos sin una auditoría posterior.

### Alcance

Los endpoints de proyectos permanecen fuera de la migración.

### Verificaciones

Las pruebas realizadas no cubren necesariamente todas las combinaciones posibles de estados, filtros y concurrencia.

### Publicación

No se afirma que la etiqueta entrega-3 esté publicada antes de comprobarlo.

La referencia entrega-2 debe identificarse factual y académicamente.

## 24. Checklist de cierre

### Producto

- [x] Autenticación implementada.
- [x] CRUD A implementado.
- [x] CRUD B implementado.
- [x] Membresías implementadas.
- [x] Consultas auxiliares implementadas.
- [x] Modelo relacional implementado.
- [x] DTOs y records.
- [x] Transacciones y restricciones.
- [x] Verificación EF15 reportada.
- [x] Verificación EF16 reportada.

### Documento

- [x] Pregunta 1.
- [x] Pregunta 2.
- [x] Pregunta 3.
- [x] Pregunta 4.
- [x] Pregunta 5.
- [x] Control de fragmentos reportado.
- [x] Auditoría de imágenes reportada.

### Publicación

- [ ] Comprobación final de copia limpia.
- [ ] Revisión final de archivos.
- [ ] Revisión de secretos.
- [ ] Corroboración de entrega-2.
- [ ] Commit EF17 publicado.
- [ ] Etiqueta entrega-3 publicada.
- [ ] TXT entregado en Moodle.

## 25. Protocolo de evidencias

Cada prueba debe identificar:

- Caso.
- Fecha.
- Ambiente.
- Comando o acción.
- Resultado esperado.
- Resultado observado.
- Estado.
- Archivo de evidencia.

Las pruebas no ejecutadas deben permanecer identificadas como tales.

No se deben modificar resultados históricos ni fabricar capturas.

## 26. Referencias

- [Consigna](fuentes/consigna-entrega-final.md)
- [Plan](plan-entrega-final.md)
- [Contrato](api-contract.md)
- [Modelo de datos](modelo-datos.md)
- [Respuestas](respuestas.md)
- [Instalación](instalacion-entrega-final.md)
- [Integración EF16](ef16-integracion.md)
- [Evidencias](evidencias/entrega-final/)
- [Capturas](capturas/entrega-final/)
- [Checklist](ef17-checklist.md)

El catálogo histórico completo y los resultados detallados anteriores a EF12 permanecen disponibles en:

[Matriz original recibida en EF11](https://github.com/dcampossCenfotec/PrograWebAvanzada_Proyecto_InnovationHub/blob/90a98950ec7b3f5002aea1f6b753aef1171ba1a3/docs/matriz-evaluacion-entrega-final.md)

---

Daniel Campos Sánchez.

Francisco José Torres Sandoval.

Universidad CENFOTEC — 2026.

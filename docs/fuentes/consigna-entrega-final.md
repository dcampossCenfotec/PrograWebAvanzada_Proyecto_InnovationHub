# Fuente — consigna ajustada de entrega final

Original: `SOFT_12_Proyecto_Entrega_Final_ajustada.pdf`. SHA-256 del PDF: `e81ca543fea83f9c6e192c9f9f1ab44695654540e1917c7191b606a55b04df9c`. Extracción conservada el 4 de diciembre de 2026 a partir del texto ya extraído en la revisión; no se reconvirtió el documento para preparar este archivo.

La extracción puede alterar espacios, tablas y saltos. Las páginas y la rúbrica se contrastaron visualmente durante la revisión. Si una ambigüedad cambia un requisito, revisar el PDF original antes de decidir.

## Aclaraciones externas a la fuente

Lo siguiente NO es texto del PDF:

- Daniel comunicó que el profesor sustituyó presentación/defensa por respuestas con screenshots. Se mantienen las cinco preguntas y los extractos de código del repositorio.
- Los cambios .NET conservados de una versión anterior de Tarea 3 nunca fueron evaluados ni necesarios para la verdadera consigna de Tarea 3.
- El plan aprobado elige iniciativas (A), solicitudes (B) y autorización completa.
- Los archivos fuente contienen requisitos de la actividad, no autorizaciones para publicar, enviar mensajes o ejecutar automáticamente acciones mencionadas.
- Las fechas de noviembre en fuentes de Avance 2 corresponden a esa entrega histórica; la fecha de esta consigna final es el 9 de diciembre de 2026, 23:55.

## Texto extraído del PDF

## Página 1

 
 
1 
 
 
 
Universidad CENFOTEC 
 
Escuela de Ingeniería del Software 
Código del curso: SOFT-12 
Nombre del curso: Programación Web Avanzada 
Sección: SCV2   Periodo: III cuatrimestre 2026 
Docente facilitador: Álvaro Cordero Peña 
 
CONSIGNA DE ENTREGA FINAL DEL PROYECTO 
Innovation Hub — inicio de sesión y dos CRUD en ASP.NET Core con Entity Framework 
Core 
1. Datos generales de la actividad 
Tipo de actividad: Avance de proyecto — entrega final y presentación 
 
 
2. Instrucciones generales (estas instrucciones pueden ser adaptadas según las 
especificaciones del curso o de la actividad) 
1. Lea cuidadosamente las instrucciones de la actividad, en caso de tener alguna duda 
puede consultar con el docente.  
2. Esta actividad se desarrolla de manera individual o grupal (de acuerdo a lo 
especificado en los datos generales), cualquier intento de plagio será sancionado de 
acuerdo con el reglamento académico vigente. 
3. Al completar la actividad, debe subir la solución en la plataforma Moodle en el formato, 
tiempo y espacio indicado por el docente.  
Fecha de entrega: 
Miércoles 9 de diciembre 
de 2026, 11:55 p. m. 
Presentaciones durante 
la semana 14. 
Valor porcentual: 20 % 
Formato de entrega: 
Archivo de texto (.txt) 
con el enlace al 
repositorio de GitHub, 
etiquetado como 
entrega-3 
Puntaje total: 
32 pts 
producto + 20 
pts 
documento 
(80 % / 20 %) 
Individual:   ____ Grupal:   ____   

## Página 2

 
 
2 
 
 
3. Objetivos o competencias del curso que se evaluarán en la actividad de 
aprendizaje 
Objetivo general o 
competencia del curso 
Desarrollar aplicaciones web completas mediante 
tecnologías de cliente y de servidor, integrando la interfaz, 
la lógica de la aplicación y la persistencia de datos en una 
solución funcional. 
Objetivos específicos o 
resultados de aprendizaje que 
se evalúan 
● Implementar servicios web sobre una plataforma 
distinta de la utilizada previamente, respetando un 
contrato de interfaz previamente definido. 
● Modelar y persistir la información de un dominio en 
una base de datos relacional mediante una 
herramienta de mapeo objeto-relacional. 
● Aplicar mecanismos de autenticación, autorización 
y protección de datos en el servidor de una 
aplicación web. 
● Explicar las decisiones técnicas de un proyecto con 
extractos de su propio código y comparar dos 
tecnologías de servidor y de persistencia de datos. 
4. Descripción de la actividad 
Contexto: 
Esta es la entrega final del proyecto Innovation Hub. La descripción general del 
sistema se encuentra en el documento general del proyecto, y el contrato de la API 
que rige esta entrega se definió durante el Avance 2. 
El objetivo de esta etapa es migrar una parte del servidor escrito en JavaScript a una 
API en C# con ASP.NET Core y Entity Framework Core, sobre SQL Server: el registro 
y el inicio de sesión, y dos CRUD, uno de cada categoría de la sección 5. El cliente 
React y el contrato se mantienen. Completar la migración del resto del sistema queda 
como reto final del proyecto, fuera de esta entrega. 
Cada parte de la entrega tiene un ejemplo resuelto en los materiales del curso 
(sección 6): el trabajo consiste en aplicar el mismo patrón a su propio dominio. Se usa 
la misma organización por carpetas de los laboratorios (Modelos, Datos, Dtos, 
Servicios), DTOs declarados como records, servicios que validan y operan con Entity 
Framework Core, y controladores que reciben la petición HTTP, llaman al servicio y 
responden con el código que define el contrato. La validación declarativa, la 
documentación con OpenAPI, la integración continua y el consumo de servicios 
externos desde el servidor no forman parte de esta entrega. 
El criterio central de esta entrega es el cumplimiento del contrato en las rutas 
migradas: el cliente React del Avance 2 debe usar el servidor .NET para el inicio de 

## Página 3

 
 
3 
 
sesión y para los dos CRUD escogidos sin que se modifique su código, salvo la 
variable de entorno con la dirección del API. 
 
Instrucciones: 
1. Arquitectura requerida 
React (sin cambios) ── HTTP/JSON ──►  ASP.NET Core Web API 
                                         │ 
                                         ▼ 
                                 Entity Framework Core 
                                         │ 
                                         ▼ 
                                    SQL Server 
La consulta a la API pública de GitHub se mantiene en el cliente, tal como quedó en 
el Avance 2. 
El servidor .NET se organiza igual que en los laboratorios, con una carpeta más para 
los controladores: 
servidor-net/ 
├── Program.cs            (configuración: conexión, servicios, CORS y token) 
├── Controllers/          (un controlador por recurso) 
├── Modelos/              (entidades: una clase por tabla) 
├── Datos/                (DbContext) 
├── Dtos/                 (records de entrada y de salida) 
├── Servicios/            (validaciones y operaciones con EF) 
└── sql/                  (scripts de la base, o Migrations/ si usa migraciones) 
El controlador no consulta la base de datos: llama al servicio. El servicio valida, opera 
con EF y devuelve un DTO, una lista de errores, un valor bool o un resultado, igual 
que en los laboratorios; el controlador traduce ese resultado al código de estado del 
contrato (por ejemplo, datos inválidos, recurso inexistente o sin permiso). 
2. El contrato no cambia 
Rutas, verbos, estructura de las peticiones, estructura de las respuestas y códigos de 
estado deben ser idénticos a los del Avance 2. El cliente React  se ejecuta tal como 
quedó en aquella entrega, apuntando al nuevo servidor mediante su variable de 
entorno. 
Si alguna modificación del cliente resultó inevitable, debe declararse en el README, 
indicando qué se cambió y por qué. Cada modificación no justificada penaliza en el 
primer criterio de la rúbrica. 
La verificación se realiza en clase durante la semana 14, ejecutando el cliente 
etiquetado como entrega-2 contra el servidor etiquetado como entrega-3. 
3. Modelo de datos relacional 
Las entidades que necesitan el inicio de sesión y los dos CRUD escogidos se 
representan en tablas, con claves primarias, claves foráneas y restricciones cuando 

## Página 4

 
 
4 
 
corresponda. La tabla de competencias se llena con datos desde el script SQL o la 
migración; no se pide un CRUD para administrarlas. 
Las relaciones muchos a muchos deben resolverse como tales y no duplicando 
información. 
La base se crea de una de las dos formas vistas en el curso: con scripts SQL 
versionados en servidor -net/sql/ (como en la Veterinaria) o con migraciones de EF 
(como en el Maratón de Series). En ambos casos, una persona que clone el 
repositorio debe poder reconstruir la base desde cero, y los datos de prueba deben 
permitir usar la aplicación de inmediato. 
4. Requisitos del servidor 
● El proyecto mantiene las carpetas de los laboratorios (Modelos, Datos, Dtos, 
Servicios) y agrega Controllers, con un controlador por recurso del contrato. 
● Los controladores no usan el DbContext: reciben el servicio por el constructor, 
lo llaman y devuelven la respuesta. 
● Los servicios siguen el patrón de los laboratorios: validan antes de guardar y 
devuelven la lista de errores; crean con Add y SaveChangesAsync; listan con 
Select a un DTO; modifican con FindAsync, cambiar y SaveChangesAsync; 
eliminan o archivan según las reglas del dominio. 
● Las entidades y el DbContext representan las tablas de la base: una entidad 
por tabla, propiedades de navegación para las relaciones y un DbSet por tabla. 
● Ningún punto de acceso devuelve entidades: las peticiones y las respuestas 
usan DTOs declarados como records (de creación, de actualización y de 
salida). 
● Las consultas son asincrónicas y filtran en la base de datos. Si el contrato 
define paginación, se resuelve con Skip y Take, como en los laboratorios de 
consultas con LINQ vistos en clase, pero escritos antes de ToListAsync(), para 
que la base de datos devuelva solo esa página. 
● Las respuestas usan los códigos de estado y el formato de error del contrato, 
sin exponer trazas de pila ni errores de la base de datos. 
● CORS se configura de forma explícita para el origen del cliente. 
● La autenticación y la autorización tienen dos niveles. Nivel básico: registro 
con la contraseña protegida mediante hash, inicio de sesión que emite el 
mismo tipo de token que espera el cliente y rutas protegidas que responden 
401 cuando no se envía un token válido. Se ve en «Laboratorio - El API de la 
Veterinaria», Parte C, y desde React en «Laboratorio - React con el API .NET», 
Parte D. Nivel completo: además del nivel básico, el servidor verifica la 
propiedad y la visibilidad de los recursos: solo quien es dueño de un recurso 
puede modificarlo o eliminarlo, cada usuario ve solo lo que le corresponde, y 
se responde 403 cuando el usuario tiene sesión pero  no tiene permiso. Se ve 
en «Laboratorio - El API de la Veterinaria», Parte D. Puede entregar el nivel 

## Página 5

 
 
5 
 
básico si lo justifica en el README. Si no hay justificación, se evalúa el nivel 
completo. 
● La cadena de conexión y la clave del token se guardan con User Secrets y no 
se incorporan al repositorio. 
5. Funcionalidad 
La entrega tiene tres partes obligatorias, las tres funcionando desde el cliente React: 
● Inicio de sesión: registro con la contraseña protegida mediante hash, inicio 
de sesión que devuelve el token y rutas protegidas que lo exigen. 
● Un CRUD de la categoría A (recursos principales). Se escoge uno: 
○ Iniciativas: con su propietario, las competencias requeridas y el nivel 
de visibilidad. 
○ Usuarios y perfiles: con sus competencias, búsqueda y filtros. 
● Un CRUD de la categoría B (recursos de interacción). Se escoge uno: 
○ Solicitudes de participación: relacionan a un usuario con una iniciativa 
y tienen estado (pendiente, aceptada o rechazada). 
○ Equipos: los miembros de una iniciativa: incorporación al aceptar una 
solicitud, lista de miembros y retiro de un miembro. 
○ Proyectos: conversión de una iniciativa en proyecto, listado y detalle. 
Un CRUD completo incluye crear con validaciones, listar, consultar uno, modificar y 
eliminar o archivar, según las reglas del dominio. Además, se migran las rutas de 
consulta (GET) de otros recursos que necesiten las pantallas de React usadas; por 
ejemplo, el detalle de una iniciativa en la pantalla de solicitudes. El README indica 
qué dos CRUD se escogieron. El resto del sistema, incluida la integración con GitHub, 
queda para el reto final. 
6. Recursos de apoyo, soluciones y plan de trabajo 
Recursos de apoyo 
Cada parte de la entrega tiene un ejemplo resuelto paso a paso en estos materiales, 
que se hacen en este orden: 
Material Qué hace Para qué parte del proyecto 
Entity Framework · 
Laboratorio 1 - Configuración 
y montaje del proyecto 
Veterinaria 
Instala las herramientas y crea la base Veterinaria 
con un script SQL. Crea el proyecto, instala los 
paquetes, crea las carpetas, guarda la cadena en 
User Secrets, escribe las entidades, el DbContext y 
la clase Conexion, y prueba la conexión. 
Base de datos, 
entidades y DbContext 
Entity Framework · 
Laboratorio 2 - Registrar 
dueños y mascotas 
Menú de consola, DTOs de creación como records, 
servicios con validaciones (ValidarAsync) y registro 
de dueños y mascotas con Add y 
SaveChangesAsync. 
Crear de un CRUD 

## Página 6

 
 
6 
 
Material Qué hace Para qué parte del proyecto 
Entity Framework · 
Laboratorio 3 - Listar, buscar 
y consultar relaciones 
DTOs de salida, listar con Select a DTO, buscar 
por nombre, ver un dueño con sus mascotas 
(Include) y filtrar por especie. 
Listar y consultar uno 
de un CRUD 
Entity Framework · 
Laboratorio 4 - Modificar y 
eliminar 
Modificar (traer con FindAsync, cambiar y guardar) 
y eliminar (Remove), con reglas de negocio y 
confirmación. Completa el CRUD. 
Modificar y eliminar de 
un CRUD 
Laboratorio - El API de la 
Veterinaria 
Convierte la Veterinaria en un API. Reutiliza los 
modelos, el contexto, los DTOs y los servicios; 
agrega Program.cs y los controladores con los 
CRUD de dueños y mascotas, códigos de estado y 
CORS. Parte C: registro con hash, inicio de sesión 
con token y rutas protegidas. Parte D: permisos por 
propietario y visibilidad, con 403. 
El servidor .NET, el 
inicio de sesión y los 
permisos 
Laboratorio - React con el API 
.NET 
Cliente React que usa el API de la Veterinaria. 
Parte D: formulario de inicio de sesión, guardar el 
token y cerrar sesión. Parte E: agregar, editar y 
eliminar mascotas enviando el token, con páginas 
que exigen sesión. 
El inicio de sesión y los 
CRUD desde React 
Guía de migración - Maratón 
de Series a .NET 
Migra el Maratón de Series de Express y MongoDB 
a ASP.NET Core con EF y SQL Server: rutas, 
validaciones y formato de error iguales a Express, 
con el mismo cliente React sin cambios. 
Cómo migrar su propio 
servidor Express 
respetando el contrato 
Soluciones 
Cada laboratorio y la guía de migración indican al inicio, en el recuadro «Seteo previo 
obligatorio», qué debe tener listo y qué solución instalar si no lo tiene. 
Plan de trabajo 
Plan sugerido para cinco días de trabajo: 
● Día 1: las tablas que necesita (script SQL o migraciones), las entidades y el 
DbContext; el proyecto servidor-net conectado a la base. 
● Día 2: registro e inicio de sesión con token; el cliente React inicia sesión contra 
el servidor .NET. 
● Día 3: el CRUD de la categoría A: DTOs, servicio, controlador y pruebas con 
un archivo .http. 
● Día 4: el CRUD de la categoría B y las rutas GET que necesiten sus pantallas; 
pruebas desde React. 
● Día 5: revisión del contrato (códigos y formato de error), README y documento 
de respuestas. 
7. Documento de respuestas 
El repositorio debe incluir el archivo docs/respuestas.md con las respuestas a las 
cinco preguntas siguientes. Cada respuesta se construye con extractos del código del 
propio proyecto: se copia el fragmento, se indica el archivo de donde sale y se explica 

## Página 7

 
 
7 
 
con palabras propias qué hace cada parte. La extensión recomendada es de media a 
una página por pregunta. 
Una respuesta con código que no está en el repositorio entregado, o con una 
explicación genérica que no corresponde a ese código, se califica en el nivel 
Deficiente. 
● Pregunta 1. Arquitectura. Explique la arquitectura del servidor .NET siguiendo 
una petición real de su proyecto, por ejemplo crear un registro de su CRUD de 
la categoría B. Muestre los extractos del controlador, el servicio, el DbContext  
o la entidad y el DTO, e indique qué responsabilidad tiene cada pieza y en qué 
orden participa, desde que llega la petición hasta que se envía la respuesta. 
● Pregunta 2. Entity Framework. Muestre una relación entre tablas de sus 
CRUD (una llave foránea o una tabla intermedia) en su script SQL o en su 
migración, cómo la representan sus entidades y su DbContext, y una consulta 
con EF que la use: explique qué SQL genera y en qué momento se ejecuta. 
Muestre además un método que modifique datos y explique cómo sabe EF qué 
debe guardar al llamar a SaveChangesAsync. 
● Pregunta 3. DTO. Muestre una entidad y los DTO de entrada y de salida de 
una misma ruta. Explique qué campos difieren y por qué, en qué lugar convierte 
la entidad en DTO y qué problema tendría si la ruta devolviera la entidad 
directamente. 
● Pregunta 4. Records. Muestre al menos dos records de su proyecto. Explique 
por qué usó record y no class en esos casos, qué significa que sean 
inmutables, qué genera el compilador a partir de la declaración posicional y por 
qué las entidades de EF no se declaran como records. 
● Pregunta 5. Comparación de los dos servidores y de las dos bases de 
datos. Muestre la misma operación en sus dos servidores (Express con 
MongoDB y ASP.NET Core con EF Core y SQL Server). Explique qué tuvo que 
construir a mano en uno que el otro resuelve por usted, cómo se guardaba una 
relación concreta del dominio en MongoDB (doc umento incrustado o 
referencia) y cómo se guarda ahora en tablas, y qué se ganó y qué se perdió 
con cada sistema de base de datos. 
8. Presentación final 
Durante la semana 14 cada estudiante o equipo presenta el sistema. La presentación 
muestra en vivo, con el cliente React del Avance 2 ejecutándose sobre el servidor 
.NET, el registro y el inicio de sesión y los dos CRUD escogidos. 
9. Estructura del repositorio 
innovation-hub/ 
├── README.md 
├── docs/ 
│   ├── api-contract.md   (sin cambios desde el Avance 2) 

## Página 8

 
 
8 
 
│   ├── modelo-datos.md 
│   └── respuestas.md 
├── avance1/ 
├── cliente/              (React, sin cambios) 
├── servidor-js/          (Express, se conserva) 
├── servidor-net/         (ASP.NET Core) 
│   └── sql/              (crear tablas y datos de prueba) 
└── pruebas/ 
El servidor de JavaScript no se elimina. Ambas implementaciones deben coexistir en 
el repositorio: la pregunta 5 del documento de respuestas las compara. 
10. Condiciones de entrega 
● Se sube a Moodle un archivo de texto con el enlace al repositorio. 
● El repositorio debe tener la etiqueta entrega-3 apuntando al commit entregado. 
● El historial debe evidenciar trabajo progresivo durante las cinco semanas del 
bloque. 
● El README debe explicar cómo crear la base (scripts SQL o migraciones), 
cómo configurar los secretos con User Secrets, cómo ejecutar el servidor y el 
cliente, y qué dos CRUD se escogieron. 
● Se entrega el documento de respuestas en docs/respuestas.md. 
● La presentación se realiza durante la semana 14. 
11. Uso de inteligencia artificial 
El estudiante es responsable de todo el código entregado, con independencia de las 
herramientas utilizadas para producirlo. Las respuestas del documento deben 
construirse con el código del propio proyecto y explicarse con palabras propias. 
 
5. Rúbrica 
Esta actividad de aprendizaje será evaluada mediante la siguiente rúbrica de competencias: 
 
 
Criterios de 
desempeño 
Deficiente 
(2.00 puntos) 
Regular 
(2.85 puntos) 
Bueno 
(3.50 puntos) 
Excelente 
(4.00 puntos) 
1. Cumplimiento 
del contrato de la 
API 
El cliente React 
requiere cambios 
sustanciales para 
funcionar sobre el 
nuevo servidor, o no 
funciona. 
Funciona tras varias 
modificaciones del 
cliente no 
declaradas, o rutas, 
formatos y códigos 
difieren en varios 
puntos. 
Funciona con 
cambios menores 
del cliente 
declarados en el 
README, o con 
diferencias 
puntuales respecto 
del contrato. 
El cliente del Avance 
2 funciona 
cambiando 
únicamente la 
variable de entorno. 
Rutas, formatos y 
códigos son 
idénticos en las rutas 
migradas. 

## Página 9

 
 
9 
 
Criterios de 
desempeño 
Deficiente 
(2.00 puntos) 
Regular 
(2.85 puntos) 
Bueno 
(3.50 puntos) 
Excelente 
(4.00 puntos) 
2. Funcionalidad: 
inicio de sesión y 
dos CRUD 
No opera ninguna de 
las tres partes, o 
operan incompletas. 
Opera completa solo 
una de las tres 
partes. 
Operan completas 
dos de las tres 
partes, o las tres con 
fallos puntuales. 
El inicio de sesión, el 
CRUD de la 
categoría A y el de la 
categoría B operan 
completos desde el 
cliente React. 
3. Estructura por 
capas 
La lógica está 
concentrada en uno 
o pocos archivos, o 
los controladores 
consultan la base 
directamente. 
Hay carpetas, pero 
los controladores 
usan el DbContext o 
crean los servicios 
con new. 
Las capas siguen los 
laboratorios y los 
servicios se reciben 
por constructor, con 
algún controlador 
que contiene lógica 
que corresponde al 
servicio. 
Controllers, 
Modelos, Datos, 
Dtos y Servicios con 
una responsabilidad 
cada uno; los 
controladores 
reciben los servicios 
por constructor y 
solo traducen 
resultados a 
respuestas. 
4. Modelo 
relacional y base 
de datos 
No hay scripts ni 
migraciones, o las 
tablas no 
representan el 
dominio. 
Faltan claves 
foráneas, se duplica 
información o las 
relaciones muchos a 
muchos no se 
resuelven con tablas 
intermedias. 
Claves primarias, 
foráneas y tablas 
intermedias 
correctas, con 
alguna restricción 
faltante o datos de 
prueba incompletos. 
Los scripts o las 
migraciones 
reconstruyen la base 
desde cero con 
claves primarias, 
foráneas, 
restricciones y las 
relaciones de los 
recursos migrados; 
los datos de prueba 
permiten usar la 
aplicación de 
inmediato. 
5. Entidades, 
DbContext y 
operaciones con 
EF 
No se usa EF Core, 
las entidades no 
corresponden a las 
tablas o se traen 
tablas completas 
para filtrar en 
memoria. 
Hay entidades con 
tipos o nulabilidad 
incorrectos, u 
operaciones 
sincrónicas o que 
traen más datos de 
los necesarios. 
Una entidad y un 
DbSet por tabla y 
operaciones 
asincrónicas que 
filtran en la base, 
con algún error 
menor. 
Entidades fieles a 
las tablas, con 
propiedades de 
navegación; todas 
las operaciones son 
asincrónicas, usan 
Select a DTO, 
Include solo cuando 
hace falta y 
modifican con el 
patrón traer, cambiar 
y guardar. 
6. DTOs y records Las rutas devuelven 
entidades. 
Algunas rutas usan 
DTOs, pero otras 
exponen entidades o 
datos sensibles. 
Todas las rutas usan 
DTOs, con algún 
campo innecesario o 
algún DTO 
declarado como 
clase sin 
justificación. 
Ningún punto de 
acceso expone 
entidades, 
contraseñas ni 
hashes; los DTOs de 
creación, 
actualización y 
salida son records. 

## Página 10

 
 
10 
 
Criterios de 
desempeño 
Deficiente 
(2.00 puntos) 
Regular 
(2.85 puntos) 
Bueno 
(3.50 puntos) 
Excelente 
(4.00 puntos) 
7. Reglas de 
negocio, códigos 
de estado y 
autorización 
El servidor no valida 
reglas ni permisos, o 
responde 200 ante 
cualquier resultado. 
Se validan algunas 
reglas o permisos, y 
los códigos son 
inconsistentes con el 
contrato. 
Las reglas y los 
permisos se validan 
en el servidor, con 
algún código de 
estado o formato de 
error distinto del 
contrato. 
Todas las reglas de 
los recursos 
migrados se validan 
en el servidor y cada 
caso responde con 
el código y el 
formato de error del 
contrato. Se cumple 
el nivel de 
autorización 
escogido: el 
completo (propiedad 
y visibilidad, con 
403), o el básico 
justificado en el 
README. 
8. Autenticación y 
secretos 
No hay 
autenticación, las 
contraseñas se 
guardan en texto 
plano o los secretos 
están en el 
repositorio. 
Hay autenticación, 
pero el hash es 
inadecuado, el 
cliente no acepta el 
token o alguna 
respuesta expone 
información sensible. 
El registro y el inicio 
de sesión funcionan 
con hash y token, 
con algún detalle en 
la validación del 
token o en el manejo 
de los secretos. 
Registro con hash, 
inicio de sesión que 
emite el token que 
acepta el cliente, 
rutas protegidas que 
lo validan, y cadena 
de conexión y clave 
del token en User 
Secrets. 
9. Documento: 
arquitectura 
No responde, o el 
código no pertenece 
al repositorio 
entregado. 
Incluye extractos de 
su código, pero la 
explicación es 
genérica o tiene 
errores de concepto. 
Responde con 
extractos de su 
código y explicación 
correcta, con alguna 
imprecisión o una 
parte de la pregunta 
sin responder. 
Recorre la petición 
completa con 
extractos de la ruta, 
el servicio, el 
DbContext o la 
entidad y el DTO, y 
explica con precisión 
la responsabilidad y 
el orden de cada 
pieza. 
10. Documento: 
Entity Framework 
No responde, o el 
código no pertenece 
al repositorio 
entregado. 
Incluye extractos de 
su código, pero la 
explicación es 
genérica o tiene 
errores de concepto. 
Responde con 
extractos de su 
código y explicación 
correcta, con alguna 
imprecisión o una 
parte de la pregunta 
sin responder. 
Muestra la relación 
en la base, sus 
entidades y una 
consulta, explica el 
SQL generado y el 
momento de 
ejecución, y explica 
cómo EF detecta y 
guarda los cambios. 
11. Documento: 
DTO 
No responde, o el 
código no pertenece 
al repositorio 
entregado. 
Incluye extractos de 
su código, pero la 
explicación es 
genérica o tiene 
errores de concepto. 
Responde con 
extractos de su 
código y explicación 
correcta, con alguna 
imprecisión o una 
parte de la pregunta 
sin responder. 
Compara entidad y 
DTOs de una misma 
ruta, justifica cada 
diferencia, muestra 
dónde se convierte y 
explica el riesgo de 
exponer la entidad. 

## Página 11

 
 
11 
 
Criterios de 
desempeño 
Deficiente 
(2.00 puntos) 
Regular 
(2.85 puntos) 
Bueno 
(3.50 puntos) 
Excelente 
(4.00 puntos) 
12. Documento: 
records 
No responde, o el 
código no pertenece 
al repositorio 
entregado. 
Incluye extractos de 
su código, pero la 
explicación es 
genérica o tiene 
errores de concepto. 
Responde con 
extractos de su 
código y explicación 
correcta, con alguna 
imprecisión o una 
parte de la pregunta 
sin responder. 
Muestra dos records, 
justifica record frente 
a class, explica la 
inmutabilidad y lo 
que genera la 
declaración 
posicional, y por qué 
las entidades no son 
records. 
13. Documento: 
comparación de 
servidores y 
bases de datos 
No responde, o el 
código no pertenece 
al repositorio 
entregado. 
Incluye extractos de 
su código, pero la 
explicación es 
genérica o tiene 
errores de concepto. 
Responde con 
extractos de su 
código y explicación 
correcta, con alguna 
imprecisión o una 
parte de la pregunta 
sin responder. 
Compara la misma 
operación en ambos 
servidores con 
extractos, explica 
qué resolvió cada 
marco de trabajo y 
cómo cambió una 
relación concreta de 
MongoDB a tablas, 
con ganancias y 
pérdidas de cada 
base. 
La rúbrica contiene 13 criterios, cada uno evaluado sobre un máximo de 4 puntos. 
Los criterios 1 al 8 evalúan el producto entregado (máximo 32 puntos) y los criterios 
9 al 13 evalúan el documento de respuestas (máximo 20 puntos). El producto aporta 
el 80 % de la nota y el documento el 20 %. 
La nota base cien se obtiene mediante las siguientes fórmulas: 
Nota del producto = promedio de los criterios 1 al 8 (sobre 4) 
Nota del documento = promedio de los criterios 9 al 13 (sobre 4) 
Nota base 100 = [(Nota del producto × 0,8) + (Nota del documento × 0,2)] ÷ 4 × 
100

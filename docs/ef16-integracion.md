# EF16 — Integración final con React

## Objetivo

Comprobar que el cliente React del Avance 2 consume las operaciones migradas de ASP.NET Core y SQL Server sin modificar su código fuente.

## Configuración

Backend:

- URL: http://127.0.0.1:5080/api
- Base de datos: InnovationHub_Final_Dev

Frontend:

- URL: http://localhost:5173
- VITE_API_MODE=real
- VITE_API_BASE_URL=http://127.0.0.1:5080/api

No utilizar mocks ni el servidor Express para demostrar la migración.

## Matriz de aceptación visual

| ID | Escenario | Resultado esperado |
| --- | --- | --- |
| UI01 | Registro | Cuenta creada y sesión iniciada |
| UI02 | Login | Sesión válida |
| UI03 | Perfil y competencias | Información persistida |
| UI04 | Crear iniciativa | Iniciativa publicada |
| UI05 | Editar iniciativa | Datos actualizados tras recargar |
| UI06 | Archivar iniciativa | Estado archivado |
| UI07 | Eliminar iniciativa sin historia | Eliminación confirmada |
| UI08 | Eliminar iniciativa con historia | Conflicto, sin archivado automático |
| UI09 | Enviar solicitud | Estado pendiente |
| UI10 | Consultar solicitudes propias | Solo solicitudes del actor |
| UI11 | Consultar solicitudes recibidas | Solo iniciativas propias |
| UI12 | Editar solicitud | Cambios persistidos |
| UI13 | Cancelar solicitud | Estado cancelado |
| UI14 | Rechazar solicitud | Estado rechazado |
| UI15 | Aceptar solicitud | Membresía activa |
| UI16 | Consultar equipo | Miembros activos |
| UI17 | Retirar integrante | Periodo retirado |
| UI18 | Nueva solicitud después de retiro | Nuevo intento |
| UI19 | Permisos de usuario ajeno | Acceso denegado |
| UI20 | Logout | Sesión revocada |

Los resultados de la tabla son expectativas, no pruebas aprobadas.

## Capturas

Guardar únicamente imágenes obtenidas durante la ejecución real en:

docs/capturas/entrega-final/

Nombres sugeridos:

- ef16-registro.jpg
- ef16-login.jpg
- ef16-iniciativa-archivada.jpg
- ef16-iniciativa-eliminada.jpg
- ef16-eliminacion-con-historia.jpg
- ef16-solicitud-enviada.jpg
- ef16-solicitudes-propias.jpg
- ef16-solicitudes-recibidas.jpg
- ef16-solicitud-editada.jpg
- ef16-solicitud-cancelada.jpg
- ef16-solicitud-rechazada.jpg
- ef16-solicitud-aceptada.jpg
- ef16-miembros-activos.jpg
- ef16-miembro-retirado.jpg
- ef16-reincorporacion.jpg

No incluir contraseñas, tokens ni credenciales SQL.

## Pendiente EF09

Completar el recorrido documentado en iniciativas-archivo-net.md, sección Recorrido React pendiente de ejecutar.

Utilizar únicamente los fixtures generados para dicha comprobación y aplicar su procedimiento de limpieza.

## Verificación del contrato

Comprobar mediante Git que cliente/ y docs/api-contract.md permanecen sin cambios respecto al commit recibido de Daniel.

La comparación contra la entrega-2 oficial requiere identificar y corroborar previamente el commit que efectivamente fue entregado.

## Documento de respuestas

Revisar las cinco preguntas de respuestas.md.

Comprobar:

- Correspondencia de los extractos con los archivos reales.
- Explicación de responsabilidades por capa.
- Modelo relacional.
- Consultas y seguimiento de EF Core.
- Uso de DTOs y records.
- Comparación de Express y ASP.NET Core.
- Evidencias auténticas y enlaces válidos.

El manifiesto EF10 permanece como evidencia histórica de los extractos anteriores. No constituye por sí mismo una validación de los extractos incorporados en EF16.

## Estado de aceptación

Pendiente de ejecución y comprobación en el equipo responsable.

No declarar aprobado EF16 hasta disponer de los resultados reales.

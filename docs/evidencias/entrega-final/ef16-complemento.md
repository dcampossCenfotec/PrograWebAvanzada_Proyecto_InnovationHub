# Evidencias complementarias EF16

Fecha UTC: 2026-12-09T20:36:23.386Z. Ejecución original: 20261209200848-e2ea.

- [Resultado original](../../capturas/entrega-final/ef16/20261209200848-e2ea/resultado.json)
- [Resultado complementario](../../capturas/entrega-final/ef16/20261209200848-e2ea/resultado-complementario.json)
- [Persistencia SQL](../../capturas/entrega-final/ef16/20261209200848-e2ea/24-persistencia-sql.txt)
- [Red CDP](../../capturas/entrega-final/ef16/20261209200848-e2ea/25-network-cdp.json)
- [Comparación Git](../../capturas/entrega-final/ef16/20261209200848-e2ea/34-comparacion-git.txt)
- [Fragmentos](../../capturas/entrega-final/ef16/20261209200848-e2ea/35-control-fragmentos.json)

- PASS Network CDP: GET /api/initiatives HTTP 200; origen 127.0.0.1:5080
- PASS 26-institucional-anonimo-401: GET /initiatives/10000000-0000-4000-8000-000000000004 HTTP 401
- PASS 27-restringida-anonimo-401: GET /initiatives/10000000-0000-4000-8000-000000000003 HTTP 401
- PASS 28-privada-anonimo-404: GET /initiatives/10000000-0000-4000-8000-000000000006 HTTP 404
- PASS 29-institucional-autenticado-200: GET /initiatives/10000000-0000-4000-8000-000000000004 HTTP 200
- PASS 30-restringida-ajena-403: GET /initiatives/10000000-0000-4000-8000-000000000003 HTTP 403
- PASS 31-privada-ajena-404: GET /initiatives/10000000-0000-4000-8000-000000000006 HTTP 404
- PASS 32-privada-propietaria-200: GET /initiatives/10000000-0000-4000-8000-000000000006 HTTP 200
- PASS 33-archivada-propietaria-200: GET /initiatives/15233fa5-efd7-49da-8667-c2f368f1af00 HTTP 200
- PASS Persistencia SQL: 5 solicitudes; 3 membresías; 4 eventos; temporal ausente; estado archivado
- PASS Comparación Git: Cliente y contrato sin diferencias frente al commit del handoff
- PASS Cinco respuestas: 18/18 fragmentos de código siguen vigentes; cinco secciones presentes
- PASS Limpieza: Transacción confirmada para IDs exactos; sin reset ni borrado global.

## Límites

- No hay huellas de las 14 tablas tomadas antes del recorrido original; no se afirma igualdad histórica. Sesiones de Ana/Luis/Carla no identificadas individualmente se preservaron.
- Evidencia de red obtenida por CDP y captura del catálogo; no es una captura de la interfaz DevTools.
- EF09: las operaciones principales de archivo/borrado están cubiertas en la ejecución EF16 original; no se ejecutó el helper histórico prepare/verify/cleanup ni su comprobación de huellas.
- No se reinició API/navegador para una prueba adicional completa UI04; no se ejecutó el flujo de proyectos/GitHub, fuera del alcance migrado.
- Los hashes verifican vigencia de los 18 extractos, no implican revisión semántica exhaustiva de las cinco respuestas.

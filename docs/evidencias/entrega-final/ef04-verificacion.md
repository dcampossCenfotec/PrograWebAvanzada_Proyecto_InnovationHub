# Evidencia EF04 — SQL y credenciales demo

Fecha de ejecución: 4 de diciembre de 2026. Base de código: EF03 d1d7851 más cambios EF04 sin commit. Estas verificaciones fueron ejecutadas por el asistente contra SQL Server real; no se atribuyen a una prueba manual del usuario.

## Resultados ejecutados

- SDK 10.0.404, EF Core 10.0.15; compilación servidor/verificador de datos sin advertencias.
- Dos migraciones originales aplicadas desde cero; 14 tablas, 107 filas. Reconstrucción de Test ejecutada dos veces y comparada por huella completa con Baseline.
- Baseline y Test aprobaron, cada uno, 15 + 17 rechazos esperados de SQL: FK, CHECK, unicidad normalizada, pendientes/miembros activos duplicados y protección del historial. Casos positivos de Unicode, cascada, reintento y reincorporación también aprobados. Todas las escrituras de estas pruebas se revirtieron.
- Migración repetida no duplica filas. Demo inicializa cinco hashes y una repetición escribe cero; la huella no cambia. Cambiar la configuración de clave tampoco restablece cuentas.
- Cuatro cuentas activas y una inactiva preservadas. Cinco hashes verificables con la clave privada, cinco rechazos de clave incorrecta y cinco sales distintas.
- Interoperabilidad scrypt Express→.NET y .NET→Express, Unicode/espacios, sal aleatoria y formatos/parámetros inválidos comprobados. El protocolo del probe de pruebas usa datos efímeros por stdin; sus hashes no aparecen en el log.
- Rechazos previstos de perfil ajeno, Production, operación sin perfil, perfiles mezclados, borrado sin confirmación y borrado de Dev. Inicializar Baseline y ejecutar pruebas estáticas en Dev se rechazan. Configuración demo inválida deja el fingerprint intacto.
- Huella histórica Dev antes/después: `18CB07D7FE3C95C0363F7C946E0EE51D9065282CDF64804B1410A5E7D87C7E41`. Coincide con Baseline reconstruido. No se dirigió ninguna operación final a las bases históricas.
- Regresión HTTP: 39 casos del verificador y 18 de host principal/paridad con Express aprobados; cero SQL en esas suites.
- No hay cambios pendientes de modelo. Cliente, contrato, entidades, HasData, migraciones y snapshot sin diferencias respecto de EF03.

## Archivos y reproducción

La [guía SQL](../../datos-sql-entrega-final.md) contiene configuración privada, cuentas sin claves y comandos con sus resultados esperados.

Comando integral efectivamente ejecutado inicialmente, desde servidor-net:

```sh
node scripts/verify-final-data.mjs --confirm=InnovationHub_Final_Test
```

Resultado inicial: exit 0 y `OK EF04`; log [SQL inicial](ef04-sql-inicial.log). Esa versión exigía la base histórica de Daniel. Tras detectar la incompatibilidad con un equipo nuevo, Daniel autorizó hacer opcional **únicamente** la comparación histórica. La corrección agrega `--verify-legacy`; no modifica aserciones finales, guardas ni operaciones de reconstrucción.

Comandos finales efectivamente ejecutados:

```sh
node scripts/verify-final-data.mjs --confirm=InnovationHub_Final_Test
node scripts/verify-final-data.mjs --confirm=InnovationHub_Final_Test --verify-legacy
```

Ambos terminaron con exit 0 y `OK EF04`, después de recorrer todas las comprobaciones finales. El modo normal se ejecutó mediante un wrapper privado que seleccionó Final_Dev en la variable de conexión del proceso, sin cambiar User Secrets: no usó la base histórica como precondición. El modo con bandera comprobó además la huella histórica antes/después y dio `PASS comparación histórica adicional: Dev permanece intacta.`

- [Modo portable completo](ef04-sql-portable.log).
- [Modo con comparación histórica](ef04-sql-historico-opcional.log).
- [Compilación de regresión HTTP](ef04-http-compilacion.log).
- [39 comprobaciones HTTP](ef04-http-regresion.log).
- [18 comprobaciones del host/paridad](ef04-host-regresion.log).

Logs iniciales y regresiones reales se conservan junto a este archivo. Los mensajes de rechazo dentro del log son **casos negativos previstos**; no representan fallos omitidos. Ningún resultado se convierte en un screenshot artificial.

## Cobertura y límites

DB01–DB04 cubiertos a nivel de SQL/seed y credenciales, y base criptográfica de criterio 8. Criterio 4 todavía requiere las evidencias finales de uso y modelo; DB02 necesita además login HTTP en EF05. No se afirma que autenticación, CRUD, capturas ni las cinco respuestas estén completos.

Las dos migraciones conservan sus nombres y contenido. La clave demo generada para este equipo está solo en User Secrets; no se guarda en logs, guía ni Git. El secreto de conexión y su catálogo original se conservaron. Token:Key se configura/usa en EF05.

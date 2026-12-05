# Verificación HTTP — base EF03

Ejecutable de comprobaciones sobre Kestrel real; no usa SQL ni un proveedor de persistencia en memoria. Reutiliza la configuración HTTP de producción y añade ProbeController/ProbeService exclusivamente como ApplicationPart de este ejecutable. El servidor principal no referencia este proyecto.

Desde `servidor-net/`, para que se aplique su global.json:

```sh
dotnet restore ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --locked-mode
dotnet build ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-http/InnovationHub.VerificacionHttp.csproj --no-build
node scripts/verify-http-foundation.mjs
```

Esperado: build sin advertencias; `OK EF03: 39` y `OK EF03 host principal: 18`. El segundo comando de verificación necesita las dependencias Express instaladas dentro de servidor-js. Para instalarlas, desde servidor-js: `npm ci --cache /private/tmp/innovation-hub-npm-cache`.

El ejecutable abre dos hosts locales temporales: uno normal y otro que recibe un IHealthService que lanza una excepción sintética, para comprobar sanitización de 500. No agrega una ruta pública de fallos. Comprueba JSON, records de salida, validación de binding/query, fechas, null, 201/Location, 204, estados de error, request ID y CORS. Los datos de ProbeService son fixtures de pruebas y no ejemplos de persistencia implementada.

El script Node inicia el host principal con Testing y una conexión SQL ficticia; no se consulta. Compara health, errores y CORS con Express real sin módulos de persistencia, comprueba ausencia de las rutas de prueba y valida casos negativos de las lecturas existentes. Cierra los procesos al terminar.

Esto no verifica todavía el login, CRUD, consultas SQL o migraciones. Esos casos se agregan en sus tareas. Al incorporar comprobaciones pertinentes, actualizar este README y conservar los resultados observados. Ante una discrepancia, informar, corregir la causa y repetir las verificaciones sin pedir confirmación por cada corrección.

Resultados y antecedente de la corrección aprobada: [evidencia EF03](../../docs/evidencias/entrega-final/ef03-verificacion.md).

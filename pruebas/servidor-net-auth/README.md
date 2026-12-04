# Verificador de autenticación HTTP + SQL

Ejecutar desde servidor-net para aplicar global.json. Ver [guía EF05](../../docs/autenticacion-net.md) y [evidencia](../../docs/evidencias/entrega-final/ef05-verificacion.md).

```sh
dotnet restore ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --locked-mode
dotnet build ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --no-restore --warnaserror
dotnet run --project ../pruebas/servidor-net-auth/InnovationHub.VerificacionAuth.csproj --no-build -- --confirm=InnovationHub_Final_Test
```

Requiere SQL Server real y ConnectionStrings:InnovationHub/Token:Key privados. Selecciona únicamente Final_Test en memoria, valida seed limpio antes de escribir, inicia Kestrel con el código de producción, comprueba 51 respuestas HTTP más invariantes SQL y limpia las filas que creó. No usa Mongo ni mocks de EF. El fallo 500 del caso de rollback es intencional: se agrega un CHECK temporal exclusivo de esta prueba y se elimina en finally.

El modo --verify-ui sirve para comprobar y limpiar exactamente las dos cuentas efímeras del recorrido de navegador, identificadas por un archivo privado con email/id, sin contraseña. Exige --confirm=InnovationHub_Final_Dev y --ui-state=<ruta>; valida prefijo, identidades, hashes y tres sesiones revocadas antes de borrarlas en transacción. No es un comando de mantenimiento general y no debe ejecutarse con cuentas propias. Las cuentas de la ejecución documentada ya se eliminaron; no volver a ejecutar esa limpieza.

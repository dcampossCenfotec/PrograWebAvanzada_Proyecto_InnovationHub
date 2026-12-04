import assert from 'node:assert/strict'
import { spawnSync } from 'node:child_process'
import { fileURLToPath } from 'node:url'
import { hashPassword, verifyPassword } from '../../servidor-js/src/security/password.js'

const cwd = fileURLToPath(new URL('../', import.meta.url))
const dll = 'bin/Debug/net10.0/InnovationHub.ServidorNet.dll'
const probe = '../pruebas/servidor-net-datos/bin/Debug/net10.0/InnovationHub.VerificacionDatos.dll'
const verifyLegacy = process.argv.includes('--verify-legacy')
const env = { ...process.env, DOTNET_ENVIRONMENT: 'Development', ASPNETCORE_ENVIRONMENT: 'Development' }
assert.equal(process.argv.includes('--confirm=InnovationHub_Final_Test'), true,
  'Confirma exclusivamente la base desechable: --confirm=InnovationHub_Final_Test')

function run(args, label, success = true, input) {
  const result = spawnSync('dotnet', args, { cwd, env, input, encoding: 'utf8', timeout: 180000, maxBuffer: 8 * 1024 * 1024 })
  assert.equal(result.error, undefined, label + ': no se pudo ejecutar')
  assert.equal(success ? result.status === 0 : result.status !== 0, true, label + ': resultado inesperado; detenerse y revisar')
  return result.stdout + result.stderr
}
function operation(profile, action, extra = [], success = true) {
  const text = run([dll, '--final-database=' + profile, '--final-operation=' + action, ...extra], profile + '/' + action, success)
  // El modo terminal filtra comandos SQL y nunca imprime claves/hashes individuales.
  console.log(text.trim())
  return text
}
function fingerprint(profile) {
  const text = operation(profile, 'fingerprint')
  const hash = /SNAPSHOT [^ ]+ ([A-F0-9]{64})/.exec(text)?.[1]
  assert.ok(hash, 'Falta huella SQL')
  return hash
}
function legacyFingerprint() {
  const text = run([dll, '--database-fingerprint=true'], 'huella histórica')
  const hash = /SNAPSHOT InnovationHub_Tarea3_Dev ([A-F0-9]{64})/.exec(text)?.[1]
  assert.ok(hash, 'La referencia privada debe seguir apuntando a la base histórica Dev durante esta verificación')
  return hash
}
function cryptoProbe(Operation, Password, Encoded = null) {
  return JSON.parse(run([probe], 'interoperabilidad scrypt', true, JSON.stringify({ Operation, Password, Encoded })))
}

// Datos efímeros de prueba; nunca son la clave de las cuentas demo.
const sample = '  Interoperabilidad2026! á😀  '
const netHash = cryptoProbe('hash', sample)
const otherHash = cryptoProbe('hash', sample)
assert.notEqual(netHash, otherHash)
assert.equal(await verifyPassword(sample, netHash), true)
assert.equal(await verifyPassword(sample + 'x', netHash), false)
const jsHash = await hashPassword(sample)
assert.equal(cryptoProbe('verify', sample, jsHash), true)
assert.equal(cryptoProbe('verify', sample + 'x', jsHash), false)
for (const invalid of [null, '', 'plain', netHash.replace('N=16384', 'N=1073741824'),
  netHash + '$extra', netHash.replace('scrypt$', 'SCRYPT$'), 'a'.repeat(513),
  'scrypt$N=16384$r=8$p=1$!invalid!$bad', 'scrypt$N=16384$r=8$p=1$a$a']) {
  assert.equal(cryptoProbe('verify', sample, invalid), false)
}
console.log('PASS scrypt: Express valida .NET, .NET valida Express, Unicode/espacios, sal aleatoria y entradas inválidas.')

const historical = verifyLegacy ? legacyFingerprint() : null
console.log(verifyLegacy
  ? 'INFO comparación histórica adicional activada mediante --verify-legacy.'
  : 'INFO comparación histórica no solicitada; todas las pruebas finales siguen siendo obligatorias.')
operation('demo', 'check')
operation('baseline', 'check')
operation('test', 'check')
operation('ajeno', 'check', [], false)
operation('demo', 'reset-test', ['--confirm=InnovationHub_Final_Test'], false)
operation('test', 'reset-test', [], false)
operation('test', 'check', ['--environment=Production'], false)
run([dll, '--final-operation=check'], 'rechazo sin perfil', false)
run([dll, '--final-database=test', '--use-test-database=true'], 'rechazo perfiles mezclados', false)
console.log('PASS guardas: perfiles exactos, Development, confirmación y rechazo de borrado de Dev.')

operation('baseline', 'migrate')
const baseline = fingerprint('baseline')
operation('baseline', 'migrate')
operation('baseline', 'baseline')
assert.equal(fingerprint('baseline'), baseline, 'Las pruebas de restricciones deben revertir todas sus escrituras')
operation('baseline', 'demo', [], false)
assert.equal(fingerprint('baseline'), baseline)

operation('test', 'reset-test', ['--confirm=InnovationHub_Final_Test'])
operation('test', 'absent')
operation('test', 'migrate')
assert.equal(fingerprint('test'), baseline, 'La reconstrucción coincide con el baseline: esquema, filas e historial')
operation('test', 'migrate')
operation('test', 'baseline')
assert.equal(fingerprint('test'), baseline)
operation('test', 'demo', ['--Demo:Password='], false)
assert.equal(fingerprint('test'), baseline, 'La configuración inválida no debe escribir datos')
assert.match(operation('test', 'demo'), /credenciales inicializadas: 5;/)
operation('test', 'verify-demo')
const initialized = fingerprint('test')
assert.notEqual(initialized, baseline)
assert.match(operation('test', 'demo'), /credenciales inicializadas: 0;/)
assert.equal(fingerprint('test'), initialized)
// Una configuración nueva no restablece hashes existentes (valor efímero, no credencial real).
assert.match(operation('test', 'demo', ['--Demo:Password=OtraConfiguracion2026!']), /credenciales inicializadas: 0;/)
assert.equal(fingerprint('test'), initialized)
operation('test', 'verify-demo')
operation('test', 'reset-test', ['--confirm=InnovationHub_Final_Test'])
operation('test', 'absent')
operation('test', 'migrate')
assert.equal(fingerprint('test'), baseline, 'Segunda reconstrucción desde cero idéntica')

operation('demo', 'migrate')
operation('demo', 'demo')
operation('demo', 'verify-demo')
const demo = fingerprint('demo')
operation('demo', 'migrate')
assert.match(operation('demo', 'demo'), /credenciales inicializadas: 0;/)
assert.equal(fingerprint('demo'), demo)
operation('demo', 'baseline', [], false)
assert.equal(fingerprint('demo'), demo)
assert.equal(fingerprint('baseline'), baseline)
if (verifyLegacy) {
  assert.equal(legacyFingerprint(), historical, 'La base histórica permanece intacta')
  console.log('PASS comparación histórica adicional: Dev permanece intacta.')
}
run(['ef', 'migrations', 'has-pending-model-changes', '--no-build', '--', '--environment=Development', '--final-database=test'],
  'modelo sin cambios pendientes')
console.log('OK EF04: reconstrucción doble, migraciones/credenciales idempotentes, restricciones SQL y aislamiento.')

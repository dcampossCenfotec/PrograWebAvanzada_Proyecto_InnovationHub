import assert from 'node:assert/strict'
import { randomBytes } from 'node:crypto'
import { spawn } from 'node:child_process'
import { once } from 'node:events'
import { fileURLToPath } from 'node:url'
import { setTimeout as delay } from 'node:timers/promises'
import { createApp } from '../../servidor-js/src/app.js'

// Solo HTTP sin persistencia: el host principal recibe un destino SQL ficticio.
const cwd = fileURLToPath(new URL('../', import.meta.url))
const origin = 'http://localhost:5173'
let host, reference, output = '', count = 0
const app = createApp({ config: { clientOrigin: origin, bodyLimit: '100kb' },
  logger: { info() {}, error() {} } })

async function stopHost() {
  if (!host || host.exitCode !== null || host.signalCode !== null) return
  const closed = once(host, 'close')
  const timeout = setTimeout(() => host.kill('SIGKILL'), 5000)
  timeout.unref()
  host.kill('SIGTERM')
  try { await closed } finally { clearTimeout(timeout) }
}

async function response(base, path, options = {}) {
  const result = await fetch(base + path, { ...options, signal: AbortSignal.timeout(10000) })
  const text = await result.text()
  assert.match(result.headers.get('x-request-id') ?? '', /^[0-9a-f-]{36}$/)
  return { status: result.status, body: text ? JSON.parse(text) : null, result }
}

try {
  reference = app.listen(0, '127.0.0.1')
  await once(reference, 'listening')
  const referenceUrl = 'http://127.0.0.1:' + reference.address().port
  host = spawn('dotnet', [
    fileURLToPath(new URL('../bin/Debug/net10.0/InnovationHub.ServidorNet.dll', import.meta.url)),
    '--environment=Testing', '--urls=http://127.0.0.1:0', '--Client:Origin=' + origin,
  ], { cwd, stdio: ['ignore', 'pipe', 'pipe'], env: { ...process.env,
    ASPNETCORE_ENVIRONMENT: 'Testing', DOTNET_ENVIRONMENT: 'Testing',
    Token__Key: randomBytes(48).toString('base64'), // Clave efímera del host aislado; no usa secretos reales.
    ConnectionStrings__InnovationHub: 'Server=127.0.0.1,1;Database=InnovationHub_EF03_Unused;Integrated Security=true;Connect Timeout=1;Encrypt=false',
  } })
  host.stdout.on('data', data => { output += data.toString() })
  host.stderr.on('data', data => { output += data.toString() })
  let base
  for (let attempt = 0; attempt < 200; attempt += 1) {
    base = /Now listening on:\s*(http:\/\/127\.0\.0\.1:\d+)/.exec(output)?.[1]
    if (base) break
    assert.equal(host.exitCode, null, 'El servidor principal no inició.')
    await delay(50)
  }
  assert.ok(base, 'El servidor principal no inició en el tiempo esperado.')
  const cases = [
    ['/api/health', 200],
    ['/api/health?q=libre', 200],
    ['/api/health', 200, { headers: { Origin: origin } }],
    ['/api/desconocido', 404],
    ['/api/health', 404, { method: 'POST' }],
    ['/api/desconocido', 400, { method: 'POST',
      headers: { 'Content-Type': 'application/json' }, body: '{"name":' }],
    ['/api/desconocido', 400, { method: 'POST',
      headers: { 'Content-Type': 'application/json' }, body: '42' }],
    ['/api/desconocido', 400, { method: 'POST',
      headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ name: 'a'.repeat(103000) }) }],
    ['/api/health', 403, { headers: { Origin: 'https://otro.example' } }],
    ['/api/health', 403, { method: 'OPTIONS', headers: { Origin: 'https://otro.example',
      'Access-Control-Request-Method': 'GET' } }],
    ['/api/health', 204, { method: 'OPTIONS', headers: { Origin: origin,
      'Access-Control-Request-Method': 'GET', 'Access-Control-Request-Headers': 'authorization,content-type' } }],
    ['/__verification/probe', 404],
    ['/api/desconocido', 404, { headers: { Accept: 'text/html' } }],
  ]
  for (const [path, status, options] of cases) {
    const [expected, actual] = await Promise.all([response(referenceUrl, path, options), response(base, path, options)])
    assert.equal(expected.status, status)
    assert.equal(actual.status, status)
    assert.deepEqual(actual.body, expected.body, 'JSON diferente para ' + path)
    assert.equal(actual.result.headers.get('access-control-allow-origin'),
      expected.result.headers.get('access-control-allow-origin'))
    count++
    console.log('PASS paridad Express/.NET ' + status + ': ' + path)
  }
  for (const [path, status, options] of [
    ['/api/categories?extra=1', 400],
    ['/api/categories?extra=1&extra=2', 400],
    ['/api/initiatives/invalido', 400],
    ['/api/initiatives/invalido?extra=1', 400],
    ['/api/initiatives/invalido', 401, { headers: { Authorization: 'Bearer roto' } }],
  ]) {
    const actual = await response(base, path, options)
    assert.equal(actual.status, status)
    assert.equal(typeof actual.body.error.fields, 'object')
    count++
    console.log('PASS lectura conservada sin SQL ' + status + ': ' + path)
  }
  await stopHost()
  assert.equal(/(?:Executed|Failed executing) DbCommand/.test(output), false, 'No debe consultarse SQL.')
  console.log('OK EF03 host principal: ' + count + ' comprobaciones; paridad de errores/CORS y rutas de prueba ausentes; sin SQL.')
} finally {
  await stopHost()
  if (reference) await new Promise(resolve => reference.close(resolve))
}

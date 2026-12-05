import assert from 'node:assert/strict'
import { execFile } from 'node:child_process'
import { once } from 'node:events'
import { readFile } from 'node:fs/promises'
import { createRequire } from 'node:module'
import { promisify } from 'node:util'
import { randomBytes, randomUUID } from 'node:crypto'
import { hashToken } from '../../servidor-js/src/security/token.js'
import { createApp } from '../../servidor-js/src/app.js'
import { createAuthModule } from '../../servidor-js/src/modules/auth.module.js'
import { createUsersModule } from '../../servidor-js/src/modules/users.module.js'
import { createInitiativesModule } from '../../servidor-js/src/modules/initiatives.module.js'

assert.ok(process.argv.includes('--confirm=temporary-mongo'), 'Confirma Mongo temporal, sin volúmenes.')
const path = process.argv.find(a => a.startsWith('--input='))?.slice(8)
assert.ok(path, 'Falta el dataset exportado por el verificador SQL.')
const data = JSON.parse(await readFile(path, 'utf8'))
assert.ok(data.cases.length > 100 && data.initiatives.length > 30, 'Exportación completa requerida.')
const require = createRequire(new URL('../../servidor-js/package.json', import.meta.url))
const mongoose = require('mongoose')
const run = promisify(execFile)
let container, connection, server
function dates(entry) {
  return Object.fromEntries(Object.entries(entry).map(([key, value]) => [key, value !== null && key.endsWith('At') ? new Date(value) : value]))
}
try {
  const result = await run('docker', ['run', '--detach', '--rm', '--name', 'innovation-hub-ef07-' + process.pid,
    '--publish', '127.0.0.1::27017', 'mongo:8.0.34-noble'], { timeout: 120000 })
  container = result.stdout.trim()
  assert.match(container, /^[a-f0-9]{64}$/)
  const published = await run('docker', ['port', container, '27017/tcp'])
  const port = /^127\.0\.0\.1:(\d+)\s*$/.exec(published.stdout)?.[1]
  assert.ok(port, 'Mongo debe publicar exclusivamente en loopback.')
  connection = await mongoose.createConnection('mongodb://127.0.0.1:' + port + '/innovation_hub_ef07_contract', { serverSelectionTimeoutMS: 15000 }).asPromise()
  const catalogs = JSON.parse(await readFile(new URL('../../pruebas/fixtures/catalogs.json', import.meta.url), 'utf8'))
  const users = JSON.parse(await readFile(new URL('../../pruebas/fixtures/users.json', import.meta.url), 'utf8'))
  await connection.collection('users').insertMany(users.map(dates))
  await connection.collection('categories').insertMany(catalogs.categories)
  await connection.collection('skills').insertMany(catalogs.skills)
  for (const name of ['initiatives', 'memberships', 'requests']) await connection.collection(name).insertMany(data[name].map(dates))
  const authModule = await createAuthModule({ connection, sessionTtlMinutes: 480 })
  // Evitar que el TTL borre la sesión de expiración durante la matriz; solo en este contenedor desechable.
  await connection.collection('sessions').dropIndex('session_expiration_ttl')
  const usersModule = await createUsersModule({ connection, requireSession: authModule.requireSession })
  const initiativesModule = await createInitiativesModule({ connection, requireSession: authModule.requireSession })
  const app = createApp({ config: { clientOrigin: 'http://localhost:5173', bodyLimit: '100kb' },
    authModule, usersModule, initiativesModule, logger: { error() {}, info() {} } })
  server = app.listen(0, '127.0.0.1'); await once(server, 'listening')
  const base = 'http://127.0.0.1:' + server.address().port
  const actors = { owner: '11111111-1111-4111-8111-111111111111', member: '55555555-5555-4555-8555-555555555555',
    outsider: '33333333-3333-4333-8333-333333333333', applicant: '22222222-2222-4222-8222-222222222222',
    inactive: '44444444-4444-4444-8444-444444444444', expired: '11111111-1111-4111-8111-111111111111', revoked: '11111111-1111-4111-8111-111111111111' }
  const tokens = {}
  for (const [actor, userId] of Object.entries(actors)) {
    const token = randomBytes(32).toString('base64url'); tokens[actor] = token
    await connection.collection('sessions').insertOne({ id: randomUUID(), userId,
      tokenHash: hashToken(token), createdAt: new Date(Date.now() - 3600000),
      expiresAt: new Date(Date.now() + (actor === 'expired' ? -1000 : 3600000)), revokedAt: actor === 'revoked' ? new Date() : null })
  }
  let count = 0
  for (const entry of data.cases) {
    const headers = entry.actor === null ? {} : { Authorization: entry.actor === 'invalid' ? 'Bearer roto'
      : entry.actor === 'empty' ? '' : 'Bearer ' + tokens[entry.actor] }
    const response = await fetch(base + entry.path, { headers, signal: AbortSignal.timeout(15000) })
    const body = await response.json()
    assert.equal(response.status, entry.status, entry.path + ' / ' + entry.actor)
    assert.deepEqual(body, entry.body, 'JSON distinto: ' + entry.path + ' / ' + entry.actor)
    count++; console.log('PASS paridad HTTP/JSON ' + entry.status + ': ' + entry.path + ' / ' + (entry.actor ?? 'visitor'))
  }
  console.log('OK EF07 PARIDAD: ' + count + ' respuestas reales de Express/Mongo equivalentes a los casos .NET/SQL, sin normalizar diferencias.')
} finally {
  if (server) await new Promise(resolve => server.close(resolve))
  if (connection) await connection.close()
  if (container) await run('docker', ['stop', container], { timeout: 30000 })
}

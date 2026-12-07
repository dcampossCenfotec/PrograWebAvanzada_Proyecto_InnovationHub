import assert from 'node:assert/strict'
import { execFile } from 'node:child_process'
import { once } from 'node:events'
import { readFile } from 'node:fs/promises'
import { createRequire } from 'node:module'
import { promisify } from 'node:util'
import { randomBytes, randomUUID } from 'node:crypto'
import { setTimeout as delay } from 'node:timers/promises'
import { hashToken } from '../../servidor-js/src/security/token.js'
import { createApp } from '../../servidor-js/src/app.js'
import { createAuthModule } from '../../servidor-js/src/modules/auth.module.js'
import { createUsersModule } from '../../servidor-js/src/modules/users.module.js'
import { createInitiativesModule } from '../../servidor-js/src/modules/initiatives.module.js'
import { createInitiativesController } from '../../servidor-js/src/controllers/initiatives.controller.js'
import { createInitiativeRemovalService } from '../../servidor-js/src/services/initiative-removal.service.js'

assert.ok(process.argv.includes('--confirm=temporary-mongo'), 'Solo Mongo desechable sin volúmenes.')
const input = process.argv.find(a => a.startsWith('--input='))?.slice(8)
assert.ok(input, 'Falta exportación HTTP/SQL de escrituras.')
const data = JSON.parse(await readFile(input, 'utf8'))
assert.ok(data.cases.length > 40 && data.fixtures.initiatives.length > 15)
const require = createRequire(new URL('../../servidor-js/package.json', import.meta.url))
const mongoose = require('mongoose'), run = promisify(execFile)
let container, connection, server, moment
const dates = entry => Object.fromEntries(Object.entries(entry).map(([key, value]) => [key, value !== null && key.endsWith('At') ? new Date(value) : value]))
try {
  const started = await run('docker', ['run', '--detach', '--rm', '--name', 'innovation-hub-ef09-' + process.pid,
    '--publish', '127.0.0.1::27017', 'mongo:8.0.34-noble', '--replSet', 'rs0', '--bind_ip_all'], { timeout: 120000 })
  container = started.stdout.trim(); assert.match(container, /^[a-f0-9]{64}$/)
  let primary = false
  for (let attempt = 0; attempt < 90; attempt++) {
    try {
      await run('docker', ['exec', container, 'mongosh', '--quiet', '--eval', 'try { rs.initiate({_id:"rs0",members:[{_id:0,host:"127.0.0.1:27017"}]}) } catch (e) { if(e.codeName!=="AlreadyInitialized") throw e }; if(!db.hello().isWritablePrimary) quit(2)'])
      primary = true; break
    } catch { await delay(250) }
  }
  assert.ok(primary, 'Replica set temporal debe tener primario para transacciones reales.')
  const published = await run('docker', ['port', container, '27017/tcp'])
  const port = /^127\.0\.0\.1:(\d+)\s*$/.exec(published.stdout)?.[1]; assert.ok(port)
  connection = await mongoose.createConnection('mongodb://127.0.0.1:' + port + '/innovation_hub_ef09?replicaSet=rs0&directConnection=true', { serverSelectionTimeoutMS: 15000 }).asPromise()
  const catalogs = JSON.parse(await readFile(new URL('../../pruebas/fixtures/catalogs.json', import.meta.url), 'utf8'))
  for (const name of ['users', 'initiatives', 'requests', 'memberships', 'membership-events', 'projects']) {
    const rows = JSON.parse(await readFile(new URL('../../pruebas/fixtures/' + name + '.json', import.meta.url), 'utf8'))
    await connection.collection(name === 'membership-events' ? 'membershipEvents' : name).insertMany(rows.map(dates))
  }
  await connection.collection('categories').insertMany(catalogs.categories)
  await connection.collection('skills').insertMany(catalogs.skills)
  for (const [name, rows] of Object.entries(data.fixtures)) {
    if (rows.length) await connection.collection(name).insertMany(rows.map(dates))
  }
  const authModule = await createAuthModule({ connection, sessionTtlMinutes: 480 })
  const usersModule = await createUsersModule({ connection, requireSession: authModule.requireSession })
  const original = await createInitiativesModule({ connection, requireSession: authModule.requireSession })
  const removal = createInitiativeRemovalService({ connection, initiativesRepository: original.repository,
    removalRepository: original.removalRepository, clock: () => new Date(moment) })
  const initiativesModule = { ...original,
    controller: createInitiativesController(original.service, original.queriesService, removal) }
  const app = createApp({ config: { clientOrigin: 'http://localhost:5173', bodyLimit: '100kb' }, authModule, usersModule, initiativesModule, logger: { error() {}, info() {} } })
  server = app.listen(0, '127.0.0.1'); await once(server, 'listening')
  const base = 'http://127.0.0.1:' + server.address().port, tokens = {}
  for (const [actor, userId] of Object.entries({ owner: '11111111-1111-4111-8111-111111111111', outsider: '33333333-3333-4333-8333-333333333333' })) {
    tokens[actor] = randomBytes(32).toString('base64url')
    await connection.collection('sessions').insertOne({ id: randomUUID(), userId, tokenHash: hashToken(tokens[actor]), createdAt: new Date(Date.now() - 1000), expiresAt: new Date(Date.now() + 3600000), revokedAt: null })
  }
  let count = 0
  for (const entry of data.cases) {
    moment = entry.moment
    const headers = entry.actor === null ? {} : { Authorization: 'Bearer ' + tokens[entry.actor] }
    if (entry.input !== null) headers['Content-Type'] = entry.contentType
    const response = await fetch(base + entry.path, { method: entry.method, headers,
      ...(entry.input !== null ? { body: entry.input } : {}), signal: AbortSignal.timeout(20000) })
    const raw = await response.text()
    const body = raw.length ? JSON.parse(raw) : null
    if (entry.status === 204) assert.equal(raw, '', '204 sin cuerpo')
    assert.equal(response.status, entry.status, entry.method + ' ' + entry.path)
    assert.equal(response.headers.get('location'), entry.location, 'Location contractual')
    assert.deepEqual(body, entry.body, 'JSON distinto: ' + entry.method + ' ' + entry.path)
    count++; console.log('PASS paridad ' + entry.status + ': ' + entry.method + ' ' + entry.path)
  }
  console.log('OK EF09 PARIDAD: ' + count + ' respuestas HTTP/JSON/Location equivalentes; fixtures sintéticos y reloj de prueba; incluye 204 vacío, sin normalizar diferencias.')
} finally {
  if (server) await new Promise(resolve => server.close(resolve))
  if (connection) await connection.close()
  if (container) await run('docker', ['stop', container], { timeout: 30000 })
}

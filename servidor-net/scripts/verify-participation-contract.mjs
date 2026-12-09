import assert from 'node:assert/strict'
import { execFile, spawn } from 'node:child_process'
import { randomBytes } from 'node:crypto'
import { once } from 'node:events'
import { readFile } from 'node:fs/promises'
import { createRequire } from 'node:module'
import { fileURLToPath } from 'node:url'
import { promisify } from 'node:util'
import { setTimeout as delay } from 'node:timers/promises'

import { createApp } from '../../servidor-js/src/app.js'
import { createAuthModule } from '../../servidor-js/src/modules/auth.module.js'
import { createUsersModule } from '../../servidor-js/src/modules/users.module.js'
import { createInitiativesModule } from '../../servidor-js/src/modules/initiatives.module.js'
import { createRequestsModule } from '../../servidor-js/src/modules/requests.module.js'
import { hashPassword } from '../../servidor-js/src/security/password.js'

const run = promisify(execFile)

const require = createRequire(
  new URL('../../servidor-js/package.json', import.meta.url)
)

const mongoose = require('mongoose')

const cwd = fileURLToPath(new URL('../', import.meta.url))

const dll = fileURLToPath(
  new URL(
    '../bin/Debug/net10.0/InnovationHub.ServidorNet.dll',
    import.meta.url
  )
)

assert.ok(
  process.argv.includes('--confirm=InnovationHub_Final_Test'),
  'Se requiere confirmar la base SQL desechable.'
)

const password =
  'Ef15Aa1!' + randomBytes(16).toString('hex')

const env = {
  ...process.env,
  ASPNETCORE_ENVIRONMENT: 'Development',
  DOTNET_ENVIRONMENT: 'Development',
  Demo__Password: password
}

const skillId =
  'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaa3'

const applicantId =
  '22222222-2222-4222-8222-222222222222'

const fixtureRequest =
  '20000000-0000-4000-8000-000000000004'

const unknownId =
  '99999999-9999-4999-8999-999999999999'

const uuidPattern =
  /^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/

const datePattern =
  /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{3}Z$/

let mongoContainer
let mongoConnection
let expressServer
let netProcess
let netOutput = ''
let checks = 0

async function sqlOperation(action, extra = []) {
  await run(
    'dotnet',
    [
      dll,
      '--final-database=test',
      `--final-operation=${action}`,
      ...extra
    ],
    {
      cwd,
      env,
      timeout: 180000,
      maxBuffer: 8 * 1024 * 1024
    }
  )

  console.log(`SQL Test: ${action} completado`)
}

function parseDates(row) {
  return Object.fromEntries(
    Object.entries(row).map(([key, value]) => [
      key,
      value !== null && key.endsWith('At')
        ? new Date(value)
        : value
    ])
  )
}

async function readFixture(name) {
  return JSON.parse(
    await readFile(
      new URL(
        `../../pruebas/fixtures/${name}.json`,
        import.meta.url
      ),
      'utf8'
    )
  )
}

function checkPrivateFields(value) {
  if (!value || typeof value !== 'object') return

  const forbidden = [
    '_id',
    '__v',
    'password',
    'passwordHash',
    'tokenHash',
    'emailNormalized',
    'revision',
    'searchText',
    'publicSearchText',
    'titleNormalized'
  ]

  for (const [key, item] of Object.entries(value)) {
    assert.ok(
      !forbidden.includes(key),
      `Campo interno expuesto: ${key}`
    )

    checkPrivateFields(item)
  }
}

async function http(
  base,
  method,
  path,
  token = null,
  body = undefined
) {
  const headers = {}

  if (token) {
    headers.Authorization = `Bearer ${token}`
  }

  if (body !== undefined) {
    headers['Content-Type'] = 'application/json'
  }

  const response = await fetch(
    `${base}/api${path}`,
    {
      method,
      headers,
      ...(body !== undefined
        ? { body: JSON.stringify(body) }
        : {}),
      signal: AbortSignal.timeout(30000)
    }
  )

  const text = await response.text()

  const result = {
    status: response.status,
    location: response.headers.get('location'),
    body: text ? JSON.parse(text) : null
  }

  checkPrivateFields(result.body)

  return result
}

async function expect(
  base,
  method,
  path,
  token,
  body,
  status,
  errorCode
) {
  const response =
    await http(base, method, path, token, body)

  assert.equal(
    response.status,
    status,
    `${method} ${path}: HTTP inesperado`
  )

  if (errorCode) {
    assert.equal(response.body?.error?.code, errorCode)

    assert.ok(
      response.body.error.fields !== null &&
      typeof response.body.error.fields === 'object' &&
      !Array.isArray(response.body.error.fields)
    )
  }

  if (status === 204) {
    assert.equal(response.body, null)
  }

  if (status === 201) {
    assert.ok(response.location)
  }

  checks++

  console.log(`PASS ${status} ${method} ${path}`)

  return response
}

function checkSession(session) {
  assert.match(session.user.id, uuidPattern)

  assert.ok(
    typeof session.accessToken === 'string' &&
    /^[A-Za-z0-9_-]{20,512}$/.test(session.accessToken),
    'Formato de token inesperado'
  )

  assert.match(session.expiresAt, datePattern)

  assert.ok(
    Date.parse(session.expiresAt) > Date.now(),
    'La sesión debe expirar en el futuro'
  )
}

function checkRequest(request, state) {
  assert.match(request.id, uuidPattern)
  assert.match(request.initiative.id, uuidPattern)
  assert.match(request.applicant.id, uuidPattern)
  assert.match(request.offeredSkill.id, uuidPattern)
  assert.match(request.createdAt, datePattern)
  assert.match(request.updatedAt, datePattern)
  assert.equal(request.state, state)

  assert.deepEqual(
    Object.keys(request).sort(),
    [
      'id',
      'initiative',
      'applicant',
      'message',
      'offeredSkill',
      'role',
      'availability',
      'state',
      'decisionComment',
      'createdAt',
      'updatedAt',
      'decidedAt'
    ].sort()
  )

  if (state === 'accepted' || state === 'rejected') {
    assert.match(request.decidedAt, datePattern)
  } else {
    assert.equal(request.decidedAt, null)
  }
}

async function login(base, email) {
  const response = await expect(
    base,
    'POST',
    '/auth/login',
    null,
    { email, password },
    200
  )

  checkSession(response.body.data)

  return response.body.data.accessToken
}

async function startMongo() {
  const started = await run(
    'docker',
    [
      'run',
      '--detach',
      '--rm',
      '--name',
      `innovation-hub-ef15-${process.pid}`,
      '--publish',
      '127.0.0.1::27017',
      'mongo:8.0.34-noble',
      '--replSet',
      'rs0',
      '--bind_ip_all'
    ],
    { timeout: 180000 }
  )

  mongoContainer = started.stdout.trim()

  let ready = false

  for (let attempt = 0; attempt < 120; attempt++) {
    try {
      await run(
        'docker',
        [
          'exec',
          mongoContainer,
          'mongosh',
          '--quiet',
          '--eval',
          'try { rs.initiate({_id:"rs0",members:[{_id:0,host:"127.0.0.1:27017"}]}) } catch(e) { if(e.codeName!=="AlreadyInitialized") throw e }; if(!db.hello().isWritablePrimary) quit(2)'
        ]
      )

      ready = true
      break
    } catch {
      await delay(500)
    }
  }

  assert.ok(ready, 'MongoDB no tiene primario disponible')

  const published = await run(
    'docker',
    ['port', mongoContainer, '27017/tcp']
  )

  const port =
    /^127\.0\.0\.1:(\d+)\s*$/
      .exec(published.stdout)?.[1]

  assert.ok(port)

  mongoConnection = await mongoose.createConnection(
    `mongodb://127.0.0.1:${port}/innovation_hub_ef15?replicaSet=rs0&directConnection=true`,
    { serverSelectionTimeoutMS: 15000 }
  ).asPromise()

  for (const name of [
    'users',
    'initiatives',
    'requests',
    'memberships',
    'membership-events',
    'projects'
  ]) {
    const rows = (await readFixture(name)).map(parseDates)

    if (name === 'users') {
      for (const row of rows) {
        row.passwordHash = await hashPassword(password)
      }
    }

    if (name === 'initiatives') {
      for (const row of rows) {
        row.revision ??= 0
      }
    }

    const collection =
      name === 'membership-events'
        ? 'membershipEvents'
        : name

    await mongoConnection
      .collection(collection)
      .insertMany(rows)
  }

  const catalogs = await readFixture('catalogs')

  await mongoConnection
    .collection('categories')
    .insertMany(catalogs.categories)

  await mongoConnection
    .collection('skills')
    .insertMany(catalogs.skills)

  const authModule = await createAuthModule({
    connection: mongoConnection,
    sessionTtlMinutes: 480
  })

  const options = {
    connection: mongoConnection,
    requireSession: authModule.requireSession
  }

  const usersModule = await createUsersModule(options)

  const initiativesModule =
    await createInitiativesModule(options)

  const requestsModule =
    await createRequestsModule(options)

  const app = createApp({
    config: {
      clientOrigin: 'http://localhost:5173',
      bodyLimit: '100kb'
    },
    authModule,
    usersModule,
    initiativesModule,
    requestsModule,
    logger: {
      error() {},
      info() {}
    }
  })

  expressServer = app.listen(0, '127.0.0.1')

  await once(expressServer, 'listening')

  return `http://127.0.0.1:${expressServer.address().port}`
}

async function startNet() {
  netProcess = spawn(
    'dotnet',
    [
      dll,
      '--urls=http://127.0.0.1:0',
      '--final-database=test'
    ],
    {
      cwd,
      env,
      stdio: ['ignore', 'pipe', 'pipe']
    }
  )

  let failure

  netProcess.on('error', error => {
    failure = error
  })

  netProcess.stdout.on('data', data => {
    netOutput += data.toString()
  })

  netProcess.stderr.on('data', data => {
    netOutput += data.toString()
  })

  for (let attempt = 0; attempt < 300; attempt++) {
    if (failure || netProcess.exitCode !== null) {
      throw new Error('No se pudo iniciar .NET Test')
    }

    const url =
      /Now listening on:\s*(http:\/\/127\.0\.0\.1:\d+)/
        .exec(netOutput)?.[1]

    if (url) return url

    await delay(200)
  }

  throw new Error('Timeout al iniciar .NET Test')
}

const initiativeInput = {
  title: 'EF15 Validacion contractual',
  type: 'idea',
  summary: 'Iniciativa sintetica para validar el contrato final.',
  description:
    'Permite comprobar solicitudes, decisiones y membresias.',
  problem:
    'Comprobar la compatibilidad entre ambos servidores.',
  beneficiaries: 'Usuarios de pruebas',
  categoryId: 'education',
  skillIds: [skillId],
  estimatedMembers: 1,
  visibility: 'public',
  tags: ['validacion']
}

const requestInput = {
  message:
    'Puedo colaborar con las actividades del equipo de pruebas.',
  offeredSkillId: skillId,
  role: 'Colaboracion tecnica',
  availability: 'medium'
}

async function scenario(base, owner, applicant, outsider) {
  const verify = (
    method,
    path,
    token,
    body,
    status,
    error
  ) => expect(
    base,
    method,
    path,
    token,
    body,
    status,
    error
  )

  // Autenticacion: las cuatro operaciones.
  const registerInput = {
    firstName: 'Prueba',
    lastName: 'Contractual',
    memberType: 'student',
    email: 'ef15.contract@example.test',
    password,
    passwordConfirmation: password,
    termsAccepted: true
  }

  const registered = await verify(
    'POST', '/auth/register', null, registerInput, 201
  )

  const session = registered.body.data

  checkSession(session)

  assert.equal(
    registered.location,
    `/api/users/${session.user.id}`
  )

  await verify(
    'POST',
    '/auth/register',
    null,
    registerInput,
    409,
    'EMAIL_ALREADY_EXISTS'
  )

  const me = await verify(
    'GET', '/auth/me', session.accessToken, undefined, 200
  )

  assert.equal(me.body.data.id, session.user.id)

  // Cinco operaciones auxiliares.
  await verify(
    'GET', '/categories', null, undefined, 200
  )

  await verify(
    'GET', '/skills?page=1&size=5', null, undefined, 200
  )

  await verify(
    'PUT',
    '/users/me',
    session.accessToken,
    {
      firstName: 'Prueba',
      lastName: 'Contractual',
      memberType: 'student',
      career: null,
      bio: null,
      interests: [],
      availability: 'medium',
      portfolioUrl: null,
      skills: [
        { skillId, level: 'intermediate' }
      ]
    },
    200
  )

  const directory = await verify(
    'GET',
    '/users?q=Contractual',
    owner,
    undefined,
    200
  )

  assert.ok(
    directory.body.data.some(
      user => user.id === session.user.id
    )
  )

  const profile = await verify(
    'GET',
    `/users/${session.user.id}`,
    owner,
    undefined,
    200
  )

  assert.ok(!Object.hasOwn(profile.body.data, 'email'))

  await verify(
    'POST',
    '/auth/logout',
    session.accessToken,
    undefined,
    204
  )

  await verify(
    'GET',
    '/auth/me',
    session.accessToken,
    undefined,
    401,
    'AUTHENTICATION_REQUIRED'
  )

  // CRUD A.
  const created = await verify(
    'POST', '/initiatives', owner, initiativeInput, 201
  )

  const initiativeId = created.body.data.id

  assert.match(initiativeId, uuidPattern)

  assert.equal(
    created.location,
    `/api/initiatives/${initiativeId}`
  )

  const path = `/initiatives/${initiativeId}`

  await verify(
    'GET', '/initiatives', null, undefined, 200
  )

  await verify(
    'GET', '/initiatives/mine', owner, undefined, 200
  )

  await verify('GET', path, applicant, undefined, 200)

  await verify(
    'PUT',
    path,
    owner,
    {
      ...initiativeInput,
      summary:
        'Iniciativa sintetica actualizada para validar el contrato.'
    },
    200
  )

  // CRUD B: envio, filtros, privacidad, edicion.
  await verify(
    'GET',
    '/requests',
    applicant,
    undefined,
    400,
    'INVALID_QUERY'
  )

  await verify(
    'GET',
    '/requests?scope=mine',
    null,
    undefined,
    401,
    'AUTHENTICATION_REQUIRED'
  )

  const first = await verify(
    'POST',
    `${path}/requests`,
    applicant,
    requestInput,
    201
  )

  const firstId = first.body.data.id

  checkRequest(first.body.data, 'pending')

  assert.equal(
    first.location,
    `/api/requests/${firstId}`
  )

  await verify(
    'POST',
    `${path}/requests`,
    applicant,
    requestInput,
    409,
    'PENDING_REQUEST_EXISTS'
  )

  const mine = await verify(
    'GET',
    `/requests?scope=mine&initiativeId=${initiativeId}`,
    applicant,
    undefined,
    200
  )

  assert.equal(mine.body.pagination.total, 1)
  assert.equal(mine.body.data[0].id, firstId)

  const received = await verify(
    'GET',
    `/requests?scope=received&initiativeId=${initiativeId}`,
    owner,
    undefined,
    200
  )

  assert.equal(received.body.pagination.total, 1)

  const otherReceived = await verify(
    'GET',
    `/requests?scope=received&initiativeId=${initiativeId}`,
    outsider,
    undefined,
    200
  )

  assert.equal(otherReceived.body.pagination.total, 0)

  await verify(
    'GET', `/requests/${firstId}`, owner, undefined, 200
  )

  await verify(
    'GET',
    `/requests/${firstId}`,
    outsider,
    undefined,
    403,
    'FORBIDDEN'
  )

  await verify(
    'GET',
    `/requests/${unknownId}`,
    applicant,
    undefined,
    404,
    'NOT_FOUND'
  )

  await verify(
    'PUT',
    `/requests/${firstId}`,
    owner,
    requestInput,
    403,
    'FORBIDDEN'
  )

  const updated = await verify(
    'PUT',
    `/requests/${firstId}`,
    applicant,
    {
      ...requestInput,
      role: 'Colaboracion actualizada'
    },
    200
  )

  assert.equal(
    updated.body.data.role,
    'Colaboracion actualizada'
  )

  const cancelled = await verify(
    'POST',
    `/requests/${firstId}/cancel`,
    applicant,
    undefined,
    200
  )

  checkRequest(cancelled.body.data, 'cancelled')

  await verify(
    'POST',
    `/requests/${firstId}/cancel`,
    applicant,
    undefined,
    409,
    'STATE_CONFLICT'
  )

  // Nuevo intento y rechazo.
  const second = await verify(
    'POST',
    `${path}/requests`,
    applicant,
    requestInput,
    201
  )

  assert.notEqual(second.body.data.id, firstId)

  const rejected = await verify(
    'POST',
    `/requests/${second.body.data.id}/decision`,
    owner,
    {
      decision: 'rejected',
      comment: 'Prueba de rechazo'
    },
    200
  )

  checkRequest(rejected.body.data.request, 'rejected')

  assert.equal(rejected.body.data.membership, null)

  // Aceptacion aun cuando se supera estimatedMembers.
  const third = await verify(
    'POST',
    `${path}/requests`,
    applicant,
    requestInput,
    201
  )

  const thirdId = third.body.data.id

  const accepted = await verify(
    'POST',
    `/requests/${thirdId}/decision`,
    owner,
    {
      decision: 'accepted',
      comment: 'Bienvenido al equipo'
    },
    200
  )

  checkRequest(accepted.body.data.request, 'accepted')

  const membership = accepted.body.data.membership

  assert.match(membership.id, uuidPattern)
  assert.equal(membership.state, 'active')

  const members = await verify(
    'GET',
    `${path}/members`,
    owner,
    undefined,
    200
  )

  assert.equal(members.body.pagination.total, 2)

  assert.ok(
    members.body.data.some(
      member =>
        member.id === membership.id &&
        member.user.id === applicantId &&
        member.state === 'active'
    )
  )

  const detail = await verify(
    'GET', path, owner, undefined, 200
  )

  assert.equal(detail.body.data.memberCount, 2)
  assert.equal(detail.body.data.availableSpaces, 0)
  assert.equal(detail.body.data.state, 'forming_team')

  await verify(
    'POST',
    `${path}/requests`,
    applicant,
    requestInput,
    409,
    'ACTIVE_MEMBER_EXISTS'
  )

  // Retiro y conservacion del periodo historico.
  await verify(
    'DELETE',
    `${path}/members/${applicantId}`,
    outsider,
    undefined,
    403,
    'FORBIDDEN'
  )

  await verify(
    'DELETE',
    `${path}/members/${applicantId}`,
    owner,
    undefined,
    204
  )

  const remaining = await verify(
    'GET',
    `${path}/members`,
    owner,
    undefined,
    200
  )

  assert.equal(remaining.body.pagination.total, 1)

  const fourth = await verify(
    'POST',
    `${path}/requests`,
    applicant,
    requestInput,
    201
  )

  const fourthId = fourth.body.data.id

  assert.notEqual(fourthId, thirdId)

  // Carrera real: aceptar contra cancelar.
  const race = await Promise.all([
    http(
      base,
      'POST',
      `/requests/${fourthId}/decision`,
      owner,
      { decision: 'accepted' }
    ),
    http(
      base,
      'POST',
      `/requests/${fourthId}/cancel`,
      applicant
    )
  ])

  assert.deepEqual(
    race.map(response => response.status).sort(),
    [200, 409]
  )

  const loser = race.find(response => response.status === 409)

  assert.ok(
    ['STATE_CONFLICT', 'CONCURRENT_MODIFICATION']
      .includes(loser.body.error.code)
  )

  checks++

  console.log('PASS carrera aceptar/cancelar')

  const finalRequest = await verify(
    'GET',
    `/requests/${fourthId}`,
    applicant,
    undefined,
    200
  )

  const finalState = finalRequest.body.data.state

  assert.ok(
    ['accepted', 'cancelled'].includes(finalState)
  )

  // DELETE no puede borrar una iniciativa con historial.
  await verify(
    'DELETE',
    path,
    owner,
    undefined,
    409,
    'INITIATIVE_HAS_HISTORY'
  )

  await verify(
    'POST',
    `${path}/archive`,
    owner,
    undefined,
    200
  )

  const disposable = await verify(
    'POST',
    '/initiatives',
    owner,
    {
      ...initiativeInput,
      title: 'EF15 Iniciativa desechable'
    },
    201
  )

  await verify(
    'DELETE',
    `/initiatives/${disposable.body.data.id}`,
    owner,
    undefined,
    204
  )

  return {
    cancelled: cancelled.body.data.state,
    rejected: rejected.body.data.request.state,
    accepted: accepted.body.data.request.state,
    memberCount: detail.body.data.memberCount,
    availableSpaces: detail.body.data.availableSpaces
  }
}

try {
  console.log(
    'Se utilizara exclusivamente InnovationHub_Final_Test'
  )

  await sqlOperation(
    'reset-test',
    ['--confirm=InnovationHub_Final_Test']
  )

  await sqlOperation('migrate')
  await sqlOperation('demo')
  await sqlOperation('verify-demo')

  const sql = await startNet()
  const mongo = await startMongo()

  const sqlOwner =
    await login(sql, 'ana.owner@example.test')

  const sqlApplicant =
    await login(sql, 'luis.applicant@example.test')

  const sqlOutsider =
    await login(sql, 'carla.outsider@example.test')

  const mongoOwner =
    await login(mongo, 'ana.owner@example.test')

  const mongoApplicant =
    await login(mongo, 'luis.applicant@example.test')

  const mongoOutsider =
    await login(mongo, 'carla.outsider@example.test')

  // Comparacion exacta de datos precargados, sin reemplazar UUID
  // ni fechas estables.
  const cases = [
    '/requests?scope=mine',
    '/requests?scope=mine&state=pending',
    '/requests?scope=mine&page=100&size=5',
    `/requests/${fixtureRequest}`
  ]

  for (const path of cases) {
    const left =
      await http(sql, 'GET', path, sqlApplicant)

    const right =
      await http(mongo, 'GET', path, mongoApplicant)

    assert.equal(left.status, 200)
    assert.equal(right.status, 200)
    assert.deepEqual(left, right)

    checks++

    console.log(`PASS paridad exacta GET ${path}`)
  }

  const sqlResult = await scenario(
    sql, sqlOwner, sqlApplicant, sqlOutsider
  )

  const mongoResult = await scenario(
    mongo, mongoOwner, mongoApplicant, mongoOutsider
  )

  assert.deepEqual(sqlResult, mongoResult)

  console.log(
    `OK EF15: ${checks} comprobaciones ejecutadas`
  )

  console.log(
    'SQL Test conserva los datos sinteticos para auditoria.'
  )
} catch (error) {
  // No imprimir objetos HTTP ni configuraciones que puedan
  // contener tokens o credenciales.
  console.error(
    'FAIL EF15:',
    error.name,
    error.message
  )

  process.exitCode = 1
} finally {
  if (expressServer) {
    await new Promise(resolve =>
      expressServer.close(resolve))
  }

  if (mongoConnection) {
    await mongoConnection.close()
  }

  if (mongoContainer) {
    await run(
      'docker',
      ['stop', mongoContainer],
      { timeout: 30000 }
    )
  }

  if (
    netProcess &&
    netProcess.exitCode === null &&
    netProcess.signalCode === null
  ) {
    const closed = once(netProcess, 'close')

    const timeout = setTimeout(
      () => netProcess.kill('SIGKILL'),
      5000
    )

    netProcess.kill('SIGINT')

    await closed

    clearTimeout(timeout)
  }
}

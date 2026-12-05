import assert from 'node:assert/strict'
import {execFileSync} from 'node:child_process'
import { fileURLToPath } from 'node:url'
import { normalizeInitiativeSearch } from '../../servidor-js/src/services/initiative-search.js'
const root=fileURLToPath(new URL('../../',import.meta.url)).replace(/\/$/,'')
const corpus=['MENTORÍAS','Árbol','Æ AE ø o ß ss','ΟΔΟΣ','ΟΣΑ','Σ','a-b','%_ .*','😀','\uE000',' Hangul 한글 ','\u0301','^^','Interés ÑANDÚ','İSTANBUL']
for(let cp=0x20;cp<=0x3ff;cp++){const ch=String.fromCodePoint(cp);corpus.push(ch,'A'+ch+'Σ',ch+'A',ch.normalize('NFD'))}
const actual=JSON.parse(execFileSync('dotnet',[root+'/pruebas/servidor-net-iniciativas/bin/Debug/net10.0/InnovationHub.VerificacionIniciativas.dll','--normalize-lines'],{cwd:root+'/servidor-net',input:JSON.stringify(corpus),encoding:'utf8',maxBuffer:2*1024*1024}))
assert.deepEqual(actual,corpus.map(normalizeInitiativeSearch))
console.log('PASS normalización: '+corpus.length+' cadenas comparadas con la función real de Express; Latin/Greek, Final_Sigma, NFD, signos, emoji y Hangul.')

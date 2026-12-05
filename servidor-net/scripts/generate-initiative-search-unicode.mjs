import { writeFile } from 'node:fs/promises'
// Datos Unicode del runtime fijado; equivalentes a las propiedades usadas por ECMAScript.
const properties = ['Diacritic', 'Cased', 'Case_Ignorable']
let source = `// Generado por scripts/generate-initiative-search-unicode.mjs; Unicode ${process.versions.unicode}.\nnamespace InnovationHub.ServidorNet.Servicios;\n\npublic static partial class InitiativeSearch\n{\n`
for (const property of properties) {
  const pattern = new RegExp(`\\p{${property}}`, 'u')
  const ranges = []
  let start = -1
  for (let code = 0; code <= 0x110000; code++) {
    const matches = code < 0x110000 && pattern.test(String.fromCodePoint(code))
    if (matches && start < 0) start = code
    if (!matches && start >= 0) { ranges.push(start, code - 1); start = -1 }
  }
  const name = property.replaceAll('_', '')
  source += `    private static readonly int[] ${name} =\n    [\n`
  for (let i = 0; i < ranges.length; i += 16) source += '        ' + ranges.slice(i, i + 16).map(n => '0x' + n.toString(16).toUpperCase()).join(',') + ',\n'
  source += '    ];\n'
}
source += '}\n'
await writeFile(new URL('../Servicios/InitiativeSearch.Unicode.cs', import.meta.url), source)

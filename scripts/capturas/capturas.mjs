// Pone el marco a las capturas de la documentación y compone la portada. Las hacen las pruebas, con lotes inventados:
//
//   CAPTURAS=carpeta dotnet test --solution BrewScada.slnx
//   node scripts/capturas/capturas.mjs carpeta
//
// En docs/desarrollo.md está cómo conseguirlas sin tener Windows.
import { readFileSync } from 'node:fs'
import { join } from 'node:path'
import { estudio, imagen } from './estudio.mjs'

const RAIZ = join(import.meta.dirname, '../..')
const carpeta = process.argv[2]
if (!carpeta) throw new Error('Falta la carpeta con las capturas que han hecho las pruebas.')

const VENTANAS = ['inicio', 'en-marcha', 'en-pausa', 'serie-terminada', 'sin-mongodb', 'conexion-cortada']
const { pintar, cerrar } = await estudio(join(RAIZ, 'docs/capturas'))
const icono = imagen(join(RAIZ, 'arte/brewscada.svg'))
const captura = (nombre) => imagen(join(carpeta, `${nombre}.png`))
const version = readFileSync(join(RAIZ, 'Directory.Build.props'), 'utf8').match(/<Version>(.+?)<\/Version>/)[1]

/** La captura dentro de una ventana. La barra es un dibujo: la de verdad la pone Windows. */
const ventana = (nombre, ancho) => {
  const u = ancho / 1264
  return `<div style="width:${ancho}px;overflow:hidden;border:1px solid #3d4854;border-radius:${10 * u}px;background:#13171b">
    <div style="display:flex;align-items:center;gap:${9 * u}px;height:${33 * u}px;padding:0 ${17 * u}px 0 ${11 * u}px;background:#1c2024;color:#eef2f6;font:400 ${13 * u}px Outfit">
      <img src="${icono}" width="${18 * u}" height="${18 * u}">BrewScada ${version}
      <svg style="margin-left:auto" width="${112 * u}" height="${11 * u}" viewBox="0 0 112 11" fill="none" stroke="#eef2f6"><path d="M1 5.5h10M51.5 1.5h8v8h-8zM101 1l9 9m0-9-9 9"/></svg>
    </div>
    <img src="${captura(nombre)}" style="display:block;width:100%">
  </div>`
}

/** Una hoja del informe, con su borde para que se vea también sobre blanco. */
const hoja = (ancho) => `<div style="width:${ancho}px;overflow:hidden;border:1px solid #cbd2d9;border-radius:6px;background:#fff"><img src="${captura('informe')}" style="display:block;width:100%"></div>`

for (const nombre of VENTANAS) await pintar(nombre, ventana(nombre, 1264), { ancho: 1284, alto: 760, calidad: 0.92 })
await pintar('informe', hoja(860), { ancho: 880, alto: 1240 })

for (const [tema, tinta, fondo, sombra] of [
  ['light', '#2a1c08', 'radial-gradient(1000px 760px at 96% 100%, #ffc56b 0%, #fff0 70%), linear-gradient(120deg, #fdf9f1, #f6e6c8)', '#6b430f66'],
  ['dark', '#fff6e6', 'radial-gradient(1050px 800px at 98% 104%, #9a5a12 0%, #0000 70%), linear-gradient(120deg, #101316, #1d232a)', '#000c'],
]) {
  const puesta = (html, x, y) => `<div style="position:absolute;left:${x}px;top:${y}px;filter:drop-shadow(0 26px 34px ${sombra})">${html}</div>`
  await pintar(
    `portada-${tema}`,
    `<div style="position:relative;width:1600px;height:900px;border-radius:36px;overflow:hidden;color:${tinta};background:${fondo}">
      <div style="position:absolute;left:90px;top:204px">
        <img src="${icono}" width="150" height="150" style="display:block;margin-left:-6px">
        <h1 style="margin:30px 0 20px;font-size:100px;font-weight:700;line-height:1;letter-spacing:-.02em">BrewScada</h1>
        <p style="font-size:38px;line-height:1.32;opacity:.88">Una planta cervecera<br>en la pantalla, del grano<br>a la botella</p>
      </div>
      ${puesta(ventana('en-marcha', 930), 612, 118)}${puesta(hoja(262), 690, 452)}
    </div>`,
  )
}
await cerrar()

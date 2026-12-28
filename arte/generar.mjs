// Pasa los dibujos de esta carpeta a los formatos que usa el programa: PNG y el icono de Windows.
//
//   node arte/generar.mjs
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'
import { estudio } from '../scripts/capturas/estudio.mjs'

const DIBUJOS = import.meta.dirname
const DESTINO = join(DIBUJOS, '../src/BrewScada.Escritorio/Recursos')
const EQUIPOS = ['molienda', 'coccion', 'fermentacion', 'embotellado']
const MATERIALES = ['malta', 'agua', 'lupulo', 'levadura', 'botellas']
const ICONO = [16, 20, 24, 32, 40, 48, 64, 256]

mkdirSync(DESTINO, { recursive: true })
const { navegador, cerrar } = await estudio(DESTINO)
const leer = (nombre) => readFileSync(join(DIBUJOS, `${nombre}.svg`), 'utf8')

async function png(svg, ancho, alto) {
  const pagina = await navegador.newPage({ viewport: { width: ancho, height: alto } })
  await pagina.setContent(`<style>* { margin: 0 } svg { display: block; width: ${ancho}px; height: ${alto}px }</style>${svg}`)
  const imagen = await pagina.screenshot({ omitBackground: true })
  await pagina.close()
  return imagen
}

const guardar = (nombre, datos) => {
  writeFileSync(join(DESTINO, nombre), datos)
  console.log(`${nombre} · ${Math.round(datos.length / 1024)} KB`)
}

/** Cada equipo sale dos veces, vacío y lleno. El programa enseña el lleno solo hasta donde llega el nivel. */
for (const nombre of EQUIPOS) {
  const svg = leer(nombre)
  if (!svg.includes('class="lleno"')) throw new Error(`En ${nombre}.svg falta el grupo «lleno».`)
  guardar(`${nombre}-lleno.png`, await png(svg, 800, 600))
  guardar(`${nombre}-vacio.png`, await png(svg.replace('class="lleno"', 'display="none"'), 800, 600))
}
for (const nombre of MATERIALES) guardar(`${nombre}.png`, await png(leer(nombre), 96, 96))

/** En los tamaños más pequeños sobran las marcas de nivel, y la jarra ocupa algo más. */
const icono = (medida) => (medida > 24 ? leer('brewscada') : leer('brewscada').replace('class="detalle"', 'display="none"').replace('viewBox="0 0 256 256"', 'viewBox="16 14 228 228"'))
const imagenes = []
for (const medida of ICONO) imagenes.push(await png(icono(medida), medida, medida))

// Un .ico es una lista de imágenes: cabecera, una ficha de 16 bytes por cada una y las imágenes detrás. Windows admite PNG dentro.
const cabecera = Buffer.alloc(6 + 16 * ICONO.length)
cabecera.writeUInt16LE(1, 2)
cabecera.writeUInt16LE(ICONO.length, 4)
let posicion = cabecera.length
imagenes.forEach((imagen, i) => {
  const ficha = 6 + 16 * i
  cabecera.writeUInt8(ICONO[i] % 256, ficha)
  cabecera.writeUInt8(ICONO[i] % 256, ficha + 1)
  cabecera.writeUInt16LE(1, ficha + 4)
  cabecera.writeUInt16LE(32, ficha + 6)
  cabecera.writeUInt32LE(imagen.length, ficha + 8)
  cabecera.writeUInt32LE(posicion, ficha + 12)
  posicion += imagen.length
})
guardar('brewscada.ico', Buffer.concat([cabecera, ...imagenes]))
await cerrar()

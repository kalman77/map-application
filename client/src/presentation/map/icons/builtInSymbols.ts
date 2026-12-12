import markerIconUrl from 'leaflet/dist/images/marker-icon.png'
import type { SymbolOption } from './SymbolOption'
import jeepSvg from './jeep.svg?raw'

/** The raw Jeep SVG markup, used for its map icon. */
export const JEEP_SVG = jeepSvg

/** Built-in symbols, available without loading any icon library. */
export const BUILT_IN_OPTIONS: SymbolOption[] = [
  { key: 'marker', label: 'Marker', imageUrl: markerIconUrl },
  { key: 'jeep', label: 'Jeep', imageUrl: `data:image/svg+xml;utf8,${encodeURIComponent(jeepSvg)}` },
]

import { divIcon, icon, type DivIcon, type Icon } from 'leaflet'
import markerIcon2xUrl from 'leaflet/dist/images/marker-icon-2x.png'
import markerIconUrl from 'leaflet/dist/images/marker-icon.png'
import markerShadowUrl from 'leaflet/dist/images/marker-shadow.png'
import { JEEP_SVG } from './builtInSymbols'
import type { IconState } from './IconState'
import type { SymbolOption } from './SymbolOption'

/**
 * Built-in symbols each have their own factory.
 * Marker images are imported explicitly because Leaflet's default icon paths break under Vite.
 */
const builtInFactories: Record<string, (className: string) => Icon | DivIcon> = {
  marker: (className) =>
    icon({
      iconUrl: markerIconUrl,
      iconRetinaUrl: markerIcon2xUrl,
      shadowUrl: markerShadowUrl,
      iconSize: [25, 41],
      iconAnchor: [12, 41],
      tooltipAnchor: [12, -28],
      className,
    }),
  jeep: (className) =>
    divIcon({
      html: JEEP_SVG,
      className: `jeep-icon ${className}`,
      iconSize: [44, 30],
      iconAnchor: [22, 15],
      tooltipAnchor: [22, 0],
    }),
}

/** A library icon drawn inside a teardrop pin whose tip marks the exact location. */
function libraryPin(svgPath: string, className: string): DivIcon {
  return divIcon({
    html: `<div class="icon-pin"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="${svgPath}"/></svg></div>`,
    className: `icon-pin-wrapper ${className}`,
    iconSize: [34, 34],
    iconAnchor: [17, 41],
    tooltipAnchor: [17, -24],
  })
}

const cache = new Map<string, Icon | DivIcon>()

/**
 * Returns the (cached) Leaflet icon for a symbol in a given state.
 * `option` is undefined while the icon library is loading, or for a key this client does not know:
 * both are drawn as the standard marker.
 */
export function getSymbolIcon(option: SymbolOption | undefined, state: IconState): Icon | DivIcon {
  const key = option?.svgPath ? `${option.key}:${state}` : `${option?.key ?? 'marker'}:${state}`
  let cached = cache.get(key)
  if (!cached) {
    const className = `map-icon map-icon--${state}`
    cached = option?.svgPath
      ? libraryPin(option.svgPath, className)
      : (builtInFactories[option?.key ?? 'marker'] ?? builtInFactories.marker)(className)
    cache.set(key, cached)
  }
  return cached
}

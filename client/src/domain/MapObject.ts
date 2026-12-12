import type { LatLng } from './LatLng'
import type { SymbolKey } from './SymbolKey'

/** A map object (marker or symbol) saved on the server. */
export interface MapObject {
  id: string
  name: string
  symbol: SymbolKey
  location: LatLng
  createdAtUtc: string
}

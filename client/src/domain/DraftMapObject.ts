import type { LatLng } from './LatLng'
import type { SymbolKey } from './SymbolKey'

/** A map object placed on the map but not saved yet. */
export interface DraftMapObject {
  /** Client-side id, used until the server assigns a real one. */
  draftId: string
  name: string
  symbol: SymbolKey
  location: LatLng
}

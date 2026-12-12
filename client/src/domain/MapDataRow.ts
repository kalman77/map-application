import type { ItemKind } from './ItemKind'
import type { LatLng } from './LatLng'
import type { SymbolKey } from './SymbolKey'

/**
 * One row of the Map Data table.
 * Objects show their location. Polygons show their centroid and can expand to list their vertices.
 */
export interface MapDataRow {
  kind: ItemKind
  id: string
  name: string
  position: LatLng
  /** Set for objects only. */
  symbol?: SymbolKey
  /** Set for polygons only. */
  vertices?: LatLng[]
  createdAtUtc: string
}

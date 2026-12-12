import type { LatLng } from './LatLng'

/** A polygon drawn on the map but not saved yet. */
export interface DraftPolygon {
  /** Client-side id, used until the server assigns a real one. */
  draftId: string
  name: string
  /** Vertices as an open ring (at least 3). */
  vertices: LatLng[]
}

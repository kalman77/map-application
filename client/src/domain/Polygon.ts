import type { LatLng } from './LatLng'

/** A polygon saved on the server. */
export interface Polygon {
  id: string
  name: string
  /** Vertices as an open ring: the first vertex is not repeated at the end. */
  vertices: LatLng[]
  /** Area centroid computed by the server; shown in the Map Data table. */
  centroid: LatLng
  createdAtUtc: string
}

import type { GeoJsonPointDto } from './GeoJsonPointDto'

/** One item of the `POST /api/objects` body. Mirrors the server's `CreateMapObjectRequest`. */
export interface CreateMapObjectRequest {
  name: string
  symbol: string
  geometry: GeoJsonPointDto
}

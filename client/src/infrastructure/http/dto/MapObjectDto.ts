import type { GeoJsonPointDto } from './GeoJsonPointDto'

/** Response body for a map object. Mirrors the server's `MapObjectDto`. */
export interface MapObjectDto {
  id: string
  name: string
  symbol: string
  geometry: GeoJsonPointDto
  createdAtUtc: string
}

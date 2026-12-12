import type { GeoJsonPointDto } from './GeoJsonPointDto'
import type { GeoJsonPolygonDto } from './GeoJsonPolygonDto'

/** Response body for a polygon. Mirrors the server's `PolygonDto`. */
export interface PolygonDto {
  id: string
  name: string
  geometry: GeoJsonPolygonDto
  centroid: GeoJsonPointDto
  createdAtUtc: string
}

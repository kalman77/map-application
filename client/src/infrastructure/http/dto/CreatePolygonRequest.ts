import type { GeoJsonPolygonDto } from './GeoJsonPolygonDto'

/** Body of `POST /api/polygons`. Mirrors the server's `CreatePolygonRequest`. */
export interface CreatePolygonRequest {
  name: string
  geometry: GeoJsonPolygonDto
}

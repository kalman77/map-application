import type { Position } from './Position'

/** GeoJSON Polygon with one closed exterior ring, as sent and received by the API. */
export interface GeoJsonPolygonDto {
  type: 'Polygon'
  coordinates: Position[][]
}

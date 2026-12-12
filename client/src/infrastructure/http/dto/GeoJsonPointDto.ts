import type { Position } from './Position'

/** GeoJSON Point, as sent and received by the API. */
export interface GeoJsonPointDto {
  type: 'Point'
  coordinates: Position
}

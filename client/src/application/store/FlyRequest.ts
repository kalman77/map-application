import type { LatLng } from '../../domain/LatLng'

/** A request to move the map to a position. `requestId` changes on every request, so repeating the same position still flies. */
export interface FlyRequest {
  position: LatLng
  requestId: number
}

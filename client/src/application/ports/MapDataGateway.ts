import type { DraftMapObject } from '../../domain/DraftMapObject'
import type { DraftPolygon } from '../../domain/DraftPolygon'
import type { MapObject } from '../../domain/MapObject'
import type { Polygon } from '../../domain/Polygon'

/**
 * Everything the app needs from the server.
 * The UI depends only on this interface; `infrastructure/http` provides the real implementation,
 * and tests can pass an in-memory one.
 */
export interface MapDataGateway {
  getPolygons(): Promise<Polygon[]>
  createPolygon(draft: DraftPolygon): Promise<Polygon>
  deletePolygon(id: string): Promise<void>
  deleteAllPolygons(): Promise<void>

  getObjects(): Promise<MapObject[]>
  /** Saves all drafts in one request. Returns them as stored, in the same order. */
  createObjects(drafts: DraftMapObject[]): Promise<MapObject[]>
  deleteObject(id: string): Promise<void>
}

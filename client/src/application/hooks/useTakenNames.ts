import { useMapStore } from '../store/mapStore'
import { useMapObjects } from './useMapObjects'
import { usePolygons } from './usePolygons'

/** Every name in use (saved and drafts), so new items get a unique default name. */
export function useTakenNames(): string[] {
  const polygons = usePolygons().data ?? []
  const objects = useMapObjects().data ?? []
  const draftPolygons = useMapStore((s) => s.draftPolygons)
  const draftObjects = useMapStore((s) => s.draftObjects)

  return [...polygons, ...objects, ...draftPolygons, ...draftObjects].map((item) => item.name)
}

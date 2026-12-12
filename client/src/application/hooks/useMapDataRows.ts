import { useMemo } from 'react'
import { buildMapDataRows } from '../mapData/buildMapDataRows'
import { useMapObjects } from './useMapObjects'
import { usePolygons } from './usePolygons'

/** Rows for the Map Data table, plus the loading and error state of both queries. */
export function useMapDataRows() {
  const polygons = usePolygons()
  const objects = useMapObjects()

  const rows = useMemo(
    () => buildMapDataRows(polygons.data ?? [], objects.data ?? []),
    [polygons.data, objects.data],
  )

  return {
    rows,
    isLoading: polygons.isLoading || objects.isLoading,
    error: polygons.error ?? objects.error,
  }
}

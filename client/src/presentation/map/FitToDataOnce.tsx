import { latLngBounds } from 'leaflet'
import { useEffect, useRef } from 'react'
import { useMap } from 'react-leaflet'
import { useMapObjects } from '../../application/hooks/useMapObjects'
import { usePolygons } from '../../application/hooks/usePolygons'

/** On first load, zooms the map to show every saved item. Does nothing if there is no data. */
export function FitToDataOnce() {
  const map = useMap()
  const polygons = usePolygons()
  const objects = useMapObjects()
  const done = useRef(false)

  useEffect(() => {
    if (done.current || !polygons.isSuccess || !objects.isSuccess) return
    done.current = true

    const points = [...polygons.data.flatMap((p) => p.vertices), ...objects.data.map((o) => o.location)]
    if (points.length > 0) map.fitBounds(latLngBounds(points), { padding: [40, 40], maxZoom: 16 })
  }, [map, polygons.isSuccess, polygons.data, objects.isSuccess, objects.data])

  return null
}

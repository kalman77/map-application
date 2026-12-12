import { useEffect } from 'react'
import { useMap } from 'react-leaflet'
import { useMapStore } from '../../application/store/mapStore'

/** Zoom level used when flying to an item, unless the map is already closer. */
const FLY_ZOOM = 15

/** Moves the map when something (a Map Data table row) asks to fly to a position. */
export function FlyToController() {
  const map = useMap()
  const flyRequest = useMapStore((s) => s.flyRequest)

  useEffect(() => {
    if (flyRequest) map.flyTo(flyRequest.position, Math.max(map.getZoom(), FLY_ZOOM), { duration: 0.6 })
  }, [flyRequest, map])

  return null
}

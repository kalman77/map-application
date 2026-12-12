import { useEffect } from 'react'
import { useMap } from 'react-leaflet'

/**
 * Leaflet measures its container only on window resize. When the splitter between the map and the
 * panels is dragged, the container changes size without a window resize, so this tells Leaflet to re-measure.
 */
export function MapResizeObserver() {
  const map = useMap()

  useEffect(() => {
    const observer = new ResizeObserver(() => map.invalidateSize({ pan: false }))
    observer.observe(map.getContainer())
    return () => observer.disconnect()
  }, [map])

  return null
}

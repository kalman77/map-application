import { useMapEvents } from 'react-leaflet'
import { useTakenNames } from '../../application/hooks/useTakenNames'
import { useMapStore } from '../../application/store/mapStore'
import { canClosePolygon, isWithinPixels } from '../../domain/geo'
import { nextName } from '../../domain/naming'
import { symbolLabel } from '../../domain/symbols'

/** How close (in screen pixels) a click must be to the first vertex to close the polygon. */
export const CLOSE_TOLERANCE_PX = 12

/**
 * Routes map clicks by mode (see the interaction state machine in PLAN.md):
 * - drawing: add a vertex, or close the polygon when the first vertex is clicked
 * - placing: drop the chosen symbol
 * - idle: clear the selection (clicks on items are handled by the items themselves)
 */
export function MapClickHandler() {
  const takenNames = useTakenNames()

  const map = useMapEvents({
    click: (e) => {
      const store = useMapStore.getState()
      // wrap() keeps longitude in [-180, 180] even after panning across the date line.
      const { lat, lng } = e.latlng.wrap()

      switch (store.mode) {
        case 'drawingPolygon': {
          const vertices = store.drawingVertices
          const clickedFirstVertex =
            canClosePolygon(vertices) &&
            isWithinPixels(map.latLngToContainerPoint(vertices[0]), e.containerPoint, CLOSE_TOLERANCE_PX)

          if (clickedFirstVertex) store.closePolygon(nextName('Polygon', takenNames))
          else store.addVertex({ lat, lng })
          break
        }
        case 'placingObject':
          store.placeObject({ lat, lng }, nextName(symbolLabel(store.activeSymbol), takenNames))
          break
        case 'idle':
          store.select(null)
          break
      }
    },
  })

  return null
}

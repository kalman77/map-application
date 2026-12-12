import { MapContainer, TileLayer } from 'react-leaflet'
import { useMapStore } from '../../application/store/mapStore'
import type { LatLng } from '../../domain/LatLng'
import { DrawingLayer } from './DrawingLayer'
import { FitToDataOnce } from './FitToDataOnce'
import { FlyToController } from './FlyToController'
import { KeyboardShortcuts } from './KeyboardShortcuts'
import { MapClickHandler } from './MapClickHandler'
import { MapResizeObserver } from './MapResizeObserver'
import { ModeHint } from './ModeHint'
import { ObjectLayer } from './ObjectLayer'
import { PolygonLayer } from './PolygonLayer'

/** Where the map starts when there is no saved data (Tel Aviv). */
const DEFAULT_CENTER: LatLng = { lat: 32.0853, lng: 34.7818 }
const DEFAULT_ZOOM = 13

/** The interactive map panel. */
export function MapView() {
  const mode = useMapStore((s) => s.mode)

  return (
    <div className={`map-view map-view--${mode}`}>
      <MapContainer
        center={DEFAULT_CENTER}
        zoom={DEFAULT_ZOOM}
        // Quick clicks while drawing would otherwise zoom the map.
        doubleClickZoom={false}
        className="map-view__map"
      >
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
          url="https://tile.openstreetmap.org/{z}/{x}/{y}.png"
          maxZoom={19}
        />
        <PolygonLayer />
        <ObjectLayer />
        <DrawingLayer />
        <MapClickHandler />
        <FlyToController />
        <FitToDataOnce />
        <MapResizeObserver />
      </MapContainer>
      <KeyboardShortcuts />
      <ModeHint />
    </div>
  )
}

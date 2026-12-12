import { useState } from 'react'
import { CircleMarker, Polyline, useMapEvents } from 'react-leaflet'
import { useMapStore } from '../../application/store/mapStore'
import { canClosePolygon } from '../../domain/geo'
import type { LatLng } from '../../domain/LatLng'
import { polygonStyles } from './polygonStyles'

/**
 * Shows the polygon being drawn: its vertices, its edges, and a dashed "rubber band" from the
 * last vertex to the cursor. Once the polygon can be closed, the first vertex is drawn larger.
 * Nothing here is interactive, so every click reaches the map's click handler.
 */
export function DrawingLayer() {
  const mode = useMapStore((s) => s.mode)
  const vertices = useMapStore((s) => s.drawingVertices)
  const [cursor, setCursor] = useState<LatLng | null>(null)

  useMapEvents({
    mousemove: (e) => {
      if (useMapStore.getState().mode === 'drawingPolygon') setCursor(e.latlng)
    },
    mouseout: () => setCursor(null),
  })

  if (mode !== 'drawingPolygon' || vertices.length === 0) return null

  const closable = canClosePolygon(vertices)
  const last = vertices[vertices.length - 1]

  return (
    <>
      <Polyline positions={vertices} pathOptions={polygonStyles.drawing} interactive={false} />
      {cursor && <Polyline positions={[last, cursor]} pathOptions={polygonStyles.rubberBand} interactive={false} />}
      {vertices.map((v, i) => (
        <CircleMarker
          key={i}
          center={v}
          radius={i === 0 && closable ? 8 : 4}
          pathOptions={{ color: '#b45309', fillColor: i === 0 ? '#fde68a' : '#f59e0b', fillOpacity: 1, weight: 2 }}
          interactive={false}
        />
      ))}
    </>
  )
}

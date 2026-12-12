import { useMapStore } from '../../application/store/mapStore'
import { canClosePolygon } from '../../domain/geo'
import { symbolLabel } from '../../domain/symbols'

/** A banner over the map that explains what the next click will do. */
export function ModeHint() {
  const mode = useMapStore((s) => s.mode)
  const vertices = useMapStore((s) => s.drawingVertices)
  const activeSymbol = useMapStore((s) => s.activeSymbol)

  if (mode === 'idle') return null

  const text =
    mode === 'drawingPolygon'
      ? canClosePolygon(vertices)
        ? `${vertices.length} vertices. Click the first vertex to close the polygon.`
        : 'Click on the map to add vertices.'
      : `Click on the map to place: ${symbolLabel(activeSymbol)}.`

  return (
    <div className="mode-hint" role="status">
      {text} <kbd>Esc</kbd> cancels{mode === 'drawingPolygon' && <>, <kbd>Backspace</kbd> undoes</>}.
    </div>
  )
}

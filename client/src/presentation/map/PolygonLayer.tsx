import type { LeafletMouseEvent } from 'leaflet'
import { Polygon as LeafletPolygon, Tooltip } from 'react-leaflet'
import { usePolygons } from '../../application/hooks/usePolygons'
import { useMapStore } from '../../application/store/mapStore'
import type { LatLng } from '../../domain/LatLng'
import type { Selection } from '../../domain/Selection'
import { polygonStyles } from './polygonStyles'
import { stopMapClick } from './stopMapClick'

/** Draws saved polygons (solid) and drafts (dashed). Clicking one in idle mode selects it. */
export function PolygonLayer() {
  const polygons = usePolygons().data ?? []
  const drafts = useMapStore((s) => s.draftPolygons)
  const selected = useMapStore((s) => s.selected)

  return (
    <>
      {polygons.map((p) => (
        <SelectablePolygon
          key={p.id}
          name={p.name}
          vertices={p.vertices}
          selection={{ kind: 'polygon', id: p.id, isDraft: false }}
          isSelected={selected?.id === p.id}
        />
      ))}
      {drafts.map((d) => (
        <SelectablePolygon
          key={d.draftId}
          name={`${d.name} (unsaved)`}
          vertices={d.vertices}
          selection={{ kind: 'polygon', id: d.draftId, isDraft: true }}
          isSelected={selected?.id === d.draftId}
        />
      ))}
    </>
  )
}

interface SelectablePolygonProps {
  name: string
  vertices: LatLng[]
  selection: Selection
  isSelected: boolean
}

function SelectablePolygon({ name, vertices, selection, isSelected }: SelectablePolygonProps) {
  const style = isSelected ? polygonStyles.selected : selection.isDraft ? polygonStyles.draft : polygonStyles.saved

  const onClick = (event: LeafletMouseEvent) => {
    const store = useMapStore.getState()
    // While drawing or placing, let the click through to the map so it adds a vertex or places an object.
    if (store.mode !== 'idle') return
    stopMapClick(event)
    store.select(selection)
  }

  return (
    <LeafletPolygon positions={vertices} pathOptions={style} eventHandlers={{ click: onClick }}>
      <Tooltip sticky>{name}</Tooltip>
    </LeafletPolygon>
  )
}

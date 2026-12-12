import type { LeafletMouseEvent } from 'leaflet'
import { Marker, Tooltip } from 'react-leaflet'
import { useMapObjects } from '../../application/hooks/useMapObjects'
import { useMapStore } from '../../application/store/mapStore'
import type { LatLng } from '../../domain/LatLng'
import type { Selection } from '../../domain/Selection'
import { getSymbolIcon } from './icons/iconRegistry'
import type { SymbolOption } from './icons/SymbolOption'
import { useSymbolCatalog } from './icons/useSymbolCatalog'
import { stopMapClick } from './stopMapClick'

/** Draws saved objects and drafts with their symbol. Clicking one in idle mode selects it. */
export function ObjectLayer() {
  const objects = useMapObjects().data ?? []
  const drafts = useMapStore((s) => s.draftObjects)
  const selected = useMapStore((s) => s.selected)
  const { byKey } = useSymbolCatalog()

  return (
    <>
      {objects.map((o) => (
        <SelectableMarker
          key={o.id}
          name={o.name}
          symbol={byKey.get(o.symbol)}
          location={o.location}
          selection={{ kind: 'object', id: o.id, isDraft: false }}
          isSelected={selected?.id === o.id}
        />
      ))}
      {drafts.map((d) => (
        <SelectableMarker
          key={d.draftId}
          name={`${d.name} (unsaved)`}
          symbol={byKey.get(d.symbol)}
          location={d.location}
          selection={{ kind: 'object', id: d.draftId, isDraft: true }}
          isSelected={selected?.id === d.draftId}
        />
      ))}
    </>
  )
}

interface SelectableMarkerProps {
  name: string
  /** Undefined while the icon library loads, or for an unknown key: drawn as a marker. */
  symbol: SymbolOption | undefined
  location: LatLng
  selection: Selection
  isSelected: boolean
}

function SelectableMarker({ name, symbol, location, selection, isSelected }: SelectableMarkerProps) {
  const state = isSelected ? 'selected' : selection.isDraft ? 'draft' : 'saved'

  const onClick = (event: LeafletMouseEvent) => {
    const store = useMapStore.getState()
    if (store.mode !== 'idle') return
    stopMapClick(event)
    store.select(selection)
  }

  return (
    <Marker
      position={location}
      icon={getSymbolIcon(symbol, state)}
      // Let clicks reach the map while drawing, so a vertex can be placed on top of a marker.
      bubblingMouseEvents
      zIndexOffset={isSelected ? 1000 : 0}
      eventHandlers={{ click: onClick }}
    >
      <Tooltip>{name}</Tooltip>
    </Marker>
  )
}

import { Message } from 'primereact/message'
import { Panel } from 'primereact/panel'
import { ProgressSpinner } from 'primereact/progressspinner'
import { errorMessage } from '../../application/errorMessage'
import { useMapDataRows } from '../../application/hooks/useMapDataRows'
import { useMapStore } from '../../application/store/mapStore'
import type { MapDataRow } from '../../domain/MapDataRow'
import { MapDataTable } from './MapDataTable'

/**
 * Lists saved items only, so it changes exactly when a Save (or Delete) reaches the server.
 * Selecting a row selects the item on the map and flies there.
 */
export function MapDataPanel() {
  const { rows, isLoading, error } = useMapDataRows()
  const selected = useMapStore((s) => s.selected)
  const draftCount = useMapStore((s) => s.draftPolygons.length + s.draftObjects.length)

  const onRowSelect = (row: MapDataRow) => {
    const store = useMapStore.getState()
    if (store.mode !== 'idle') store.cancel()
    store.select({ kind: row.kind, id: row.id, isDraft: false })
    store.flyTo(row.position)
  }

  return (
    <section aria-label="Map Data" className="panel-grow">
      <Panel header="Map Data">
        {isLoading && <ProgressSpinner style={{ width: 32, height: 32 }} />}
        {error && <Message severity="error" text={`Could not load data: ${errorMessage(error)}`} />}
        {!isLoading && !error && rows.length === 0 && (
          <p className="panel-status">Nothing saved yet. Add polygons or objects and click Save.</p>
        )}
        {rows.length > 0 && <MapDataTable rows={rows} selected={selected} onRowSelect={onRowSelect} />}
        {draftCount > 0 && <p className="panel-status">{draftCount} unsaved item(s) will appear here after Save.</p>}
      </Panel>
    </section>
  )
}

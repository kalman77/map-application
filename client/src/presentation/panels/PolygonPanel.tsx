import { Button } from 'primereact/button'
import { confirmDialog } from 'primereact/confirmdialog'
import { Panel } from 'primereact/panel'
import { useDeleteAllPolygons } from '../../application/hooks/useDeleteAllPolygons'
import { useDeletePolygon } from '../../application/hooks/useDeletePolygon'
import { usePolygons } from '../../application/hooks/usePolygons'
import { useSavePolygons } from '../../application/hooks/useSavePolygons'
import { useMapStore } from '../../application/store/mapStore'

/** Polygon management: Add (draw), Save, Delete selected, Delete all. */
export function PolygonPanel() {
  const mode = useMapStore((s) => s.mode)
  const drafts = useMapStore((s) => s.draftPolygons)
  const selected = useMapStore((s) => s.selected)
  const { startDrawingPolygon, cancel, removeDraftPolygons } = useMapStore.getState()

  const savedCount = usePolygons().data?.length ?? 0
  const save = useSavePolygons()
  const deleteOne = useDeletePolygon()
  const deleteAll = useDeleteAllPolygons()

  const isDrawing = mode === 'drawingPolygon'
  const selectedPolygon = selected?.kind === 'polygon' ? selected : null
  const totalCount = savedCount + drafts.length

  const onDelete = () => {
    if (!selectedPolygon) return
    if (selectedPolygon.isDraft) removeDraftPolygons([selectedPolygon.id])
    else deleteOne.mutate(selectedPolygon.id)
  }

  const onDeleteAll = () =>
    confirmDialog({
      header: 'Delete all polygons',
      message: `Delete all ${totalCount} polygon(s) from the map and the database?`,
      icon: 'pi pi-exclamation-triangle',
      acceptClassName: 'p-button-danger',
      acceptLabel: 'Delete all',
      rejectLabel: 'Cancel',
      accept: () => deleteAll.mutate(),
    })

  return (
    <section aria-label="Polygon">
      <Panel header="Polygon">
        <div className="toolbar">
          <Button
            size="small"
            label={isDrawing ? 'Cancel' : 'Add'}
            icon={isDrawing ? 'pi pi-times' : 'pi pi-pencil'}
            severity={isDrawing ? 'warning' : undefined}
            outlined={!isDrawing}
            onClick={isDrawing ? cancel : startDrawingPolygon}
          />
          <Button
            size="small"
            label="Save"
            icon="pi pi-save"
            badge={drafts.length ? String(drafts.length) : undefined}
            loading={save.isPending}
            disabled={drafts.length === 0}
            onClick={() => save.mutate(drafts)}
          />
          <Button
            size="small"
            label="Delete"
            icon="pi pi-trash"
            severity="danger"
            outlined
            disabled={!selectedPolygon || deleteOne.isPending}
            onClick={onDelete}
          />
          <Button
            size="small"
            label="Delete all"
            icon="pi pi-times-circle"
            severity="danger"
            text
            disabled={totalCount === 0 || deleteAll.isPending}
            onClick={onDeleteAll}
          />
        </div>
        <p className="panel-status">
          {savedCount} saved · {drafts.length} unsaved
          {selectedPolygon && ' · 1 selected'}
        </p>
      </Panel>
    </section>
  )
}

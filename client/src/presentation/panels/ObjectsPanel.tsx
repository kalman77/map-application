import { Button } from 'primereact/button'
import { Panel } from 'primereact/panel'
import { useDeleteObject } from '../../application/hooks/useDeleteObject'
import { useMapObjects } from '../../application/hooks/useMapObjects'
import { useSaveObjects } from '../../application/hooks/useSaveObjects'
import { useMapStore } from '../../application/store/mapStore'
import { SymbolPalette } from './SymbolPalette'
import { SymbolPalettePicker } from './SymbolPalettePicker'

/** Object management: pick icons (multiselect), choose one from the palette, Add, Save (batch), Delete. */
export function ObjectsPanel() {
  const mode = useMapStore((s) => s.mode)
  const drafts = useMapStore((s) => s.draftObjects)
  const selected = useMapStore((s) => s.selected)
  const { startPlacingObject, cancel, removeDraftObjects } = useMapStore.getState()

  const savedCount = useMapObjects().data?.length ?? 0
  const save = useSaveObjects()
  const deleteOne = useDeleteObject()

  const isPlacing = mode === 'placingObject'
  const selectedObject = selected?.kind === 'object' ? selected : null

  const onDelete = () => {
    if (!selectedObject) return
    if (selectedObject.isDraft) removeDraftObjects([selectedObject.id])
    else deleteOne.mutate(selectedObject.id)
  }

  return (
    <section aria-label="Objects">
      <Panel header="Objects">
        <div className="objects-panel__symbols">
          <SymbolPalettePicker />
          <SymbolPalette />
        </div>
        <div className="toolbar">
          <Button
            size="small"
            label={isPlacing ? 'Cancel' : 'Add'}
            icon={isPlacing ? 'pi pi-times' : 'pi pi-map-marker'}
            severity={isPlacing ? 'warning' : undefined}
            outlined={!isPlacing}
            onClick={isPlacing ? cancel : startPlacingObject}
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
            disabled={!selectedObject || deleteOne.isPending}
            onClick={onDelete}
          />
        </div>
        <p className="panel-status">
          {savedCount} saved · {drafts.length} unsaved
          {selectedObject && ' · 1 selected'}
        </p>
      </Panel>
    </section>
  )
}

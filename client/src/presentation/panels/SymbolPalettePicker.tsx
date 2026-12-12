import { MultiSelect } from 'primereact/multiselect'
import { useMapStore } from '../../application/store/mapStore'
import { SymbolIcon } from '../map/icons/SymbolIcon'
import type { SymbolOption } from '../map/icons/SymbolOption'
import { useSymbolCatalog } from '../map/icons/useSymbolCatalog'

/** Most icons the palette can hold, so it stays usable as a row of buttons. */
const MAX_PALETTE_SIZE = 20

/**
 * Multiselect with search over the whole icon catalog (~7,400 icons).
 * The chosen icons become the palette below it. The list is virtualised, so only visible rows render.
 */
export function SymbolPalettePicker() {
  const { options, isComplete } = useSymbolCatalog()
  const palette = useMapStore((s) => s.palette)
  const setPalette = useMapStore((s) => s.setPalette)

  return (
    <MultiSelect
      inputId="symbol-palette"
      aria-label="Choose icons for the palette"
      value={palette}
      options={options}
      optionLabel="label"
      optionValue="key"
      onChange={(e) => setPalette(e.value as string[])}
      filter
      filterBy="label,key"
      filterPlaceholder={isComplete ? `Search ${options.length.toLocaleString()} icons…` : 'Loading icons…'}
      emptyFilterMessage="No icon matches"
      resetFilterOnHide
      itemTemplate={(option: SymbolOption) => (
        <span className="symbol-option">
          <SymbolIcon option={option} />
          <span>{option.label}</span>
        </span>
      )}
      display="chip"
      maxSelectedLabels={4}
      selectedItemsLabel="{0} icons in palette"
      selectionLimit={MAX_PALETTE_SIZE}
      showSelectAll={false}
      virtualScrollerOptions={{ itemSize: 40 }}
      placeholder="Choose icons…"
      className="symbol-palette-picker"
      panelClassName="symbol-palette-picker__panel"
    />
  )
}

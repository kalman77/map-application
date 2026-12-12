import { SelectButton } from 'primereact/selectbutton'
import { useMapStore } from '../../application/store/mapStore'
import { symbolLabel } from '../../domain/symbols'
import { SymbolIcon } from '../map/icons/SymbolIcon'
import type { SymbolOption } from '../map/icons/SymbolOption'
import { useSymbolCatalog } from '../map/icons/useSymbolCatalog'

/** The chosen icons as one-click buttons. The pressed one is what "Add" places next. */
export function SymbolPalette() {
  const { byKey } = useSymbolCatalog()
  const palette = useMapStore((s) => s.palette)
  const activeSymbol = useMapStore((s) => s.activeSymbol)
  const setActiveSymbol = useMapStore((s) => s.setActiveSymbol)

  const options: SymbolOption[] = palette.map((key) => byKey.get(key) ?? { key, label: symbolLabel(key) })

  return (
    <SelectButton
      aria-label="Symbol to place"
      className="symbol-palette"
      value={activeSymbol}
      options={options}
      optionLabel="label"
      optionValue="key"
      allowEmpty={false}
      onChange={(e) => e.value && setActiveSymbol(e.value as string)}
      itemTemplate={(option: SymbolOption) => (
        <span className="symbol-palette__item" title={option.label}>
          <SymbolIcon option={option} size={18} />
          <span>{option.label}</span>
        </span>
      )}
    />
  )
}

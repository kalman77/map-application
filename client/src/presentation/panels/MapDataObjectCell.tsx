import { Tag } from 'primereact/tag'
import type { MapDataRow } from '../../domain/MapDataRow'
import { SymbolIcon } from '../map/icons/SymbolIcon'
import { useSymbolCatalog } from '../map/icons/useSymbolCatalog'

/** The "Object" cell: the item's icon (or a Polygon tag) and its name. */
export function MapDataObjectCell({ row }: { row: MapDataRow }) {
  const { byKey } = useSymbolCatalog()

  return (
    <span className="object-cell">
      {row.kind === 'polygon' ? (
        <Tag value="Polygon" severity="info" className="object-cell__tag" />
      ) : (
        <SymbolIcon option={row.symbol ? byKey.get(row.symbol) : undefined} size={18} />
      )}
      <span>{row.name}</span>
    </span>
  )
}

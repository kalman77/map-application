import { Column } from 'primereact/column'
import { DataTable, type DataTableExpandedRows, type DataTableValueArray } from 'primereact/datatable'
import { useEffect, useRef, useState } from 'react'
import { formatCoordinate } from '../../domain/geo'
import type { MapDataRow } from '../../domain/MapDataRow'
import type { Selection } from '../../domain/Selection'
import { MapDataObjectCell } from './MapDataObjectCell'

interface MapDataTableProps {
  rows: MapDataRow[]
  selected: Selection | null
  onRowSelect(row: MapDataRow): void
}

/**
 * The Object / Lat / Lon table. Polygon rows show the centroid and expand to list every vertex.
 * Selection is shared with the map: the selected row is highlighted and scrolled into view.
 */
export function MapDataTable({ rows, selected, onRowSelect }: MapDataTableProps) {
  const [expandedRows, setExpandedRows] = useState<DataTableExpandedRows | DataTableValueArray>()
  const wrapperRef = useRef<HTMLDivElement>(null)
  const selectedRow = rows.find((r) => r.id === selected?.id) ?? null

  useEffect(() => {
    if (selectedRow) wrapperRef.current?.querySelector('.p-highlight')?.scrollIntoView({ block: 'nearest' })
  }, [selectedRow])

  return (
    <div ref={wrapperRef} className="map-data-table">
      <DataTable
        value={rows}
        dataKey="id"
        size="small"
        scrollable
        scrollHeight="flex"
        selectionMode="single"
        metaKeySelection={false}
        selection={selectedRow}
        onSelectionChange={(e) => e.value && onRowSelect(e.value as MapDataRow)}
        expandedRows={expandedRows}
        onRowToggle={(e) => setExpandedRows(e.data)}
        rowExpansionTemplate={(row: MapDataRow) => (
          <table className="vertex-table">
            <tbody>
              {row.vertices?.map((v, i) => (
                <tr key={i}>
                  <td>Vertex {i + 1}</td>
                  <td className="num">{formatCoordinate(v.lat)}</td>
                  <td className="num">{formatCoordinate(v.lng)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      >
        <Column expander={(row: MapDataRow) => row.kind === 'polygon'} style={{ width: '2.5rem' }} />
        <Column header="Object" body={(row: MapDataRow) => <MapDataObjectCell row={row} />} />
        <Column header="Lat" align="right" body={(row: MapDataRow) => formatCoordinate(row.position.lat)} />
        <Column header="Lon" align="right" body={(row: MapDataRow) => formatCoordinate(row.position.lng)} />
      </DataTable>
    </div>
  )
}

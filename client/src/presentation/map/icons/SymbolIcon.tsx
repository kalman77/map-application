import type { SymbolOption } from './SymbolOption'

interface SymbolIconProps {
  option: SymbolOption | undefined
  /** Height in pixels. */
  size?: number
}

/** A small preview of a symbol, for the picker, the palette and the table. */
export function SymbolIcon({ option, size = 20 }: SymbolIconProps) {
  if (option?.svgPath) {
    return (
      <svg className="symbol-icon" viewBox="0 0 24 24" width={size} height={size} aria-hidden="true">
        <path d={option.svgPath} />
      </svg>
    )
  }
  if (option?.imageUrl) {
    return <img className="symbol-icon" src={option.imageUrl} alt="" style={{ height: size }} />
  }
  return <i className="pi pi-map-marker symbol-icon" style={{ fontSize: size * 0.8 }} aria-hidden="true" />
}

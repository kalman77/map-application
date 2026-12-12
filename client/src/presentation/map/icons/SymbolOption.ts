import type { SymbolKey } from '../../../domain/SymbolKey'

/** One entry of the icon catalog: a built-in image, or an SVG path from an icon library. */
export interface SymbolOption {
  key: SymbolKey
  label: string
  /** Built-in symbols: URL of the image. */
  imageUrl?: string
  /** Library icons: SVG path data for a 24×24 view box. */
  svgPath?: string
}

import type { SymbolOption } from './SymbolOption'

/** Key prefix for Material Design Icons, as stored on the server (`mdi:truck`). */
export const MDI_PREFIX = 'mdi:'

/** `mdiTruckDelivery` → `mdi:truck-delivery`. */
export function mdiExportToKey(exportName: string): string {
  const kebab = exportName
    .slice(3)
    .replace(/([a-z0-9])([A-Z])/g, '$1-$2')
    .replace(/([A-Z])([A-Z][a-z])/g, '$1-$2')
    .replace(/([a-z])([0-9])/g, '$1-$2')
    .toLowerCase()
  return MDI_PREFIX + kebab
}

/** `mdiTruckDelivery` → "Truck delivery". */
function mdiExportToLabel(exportName: string): string {
  const words = mdiExportToKey(exportName).slice(MDI_PREFIX.length).replaceAll('-', ' ')
  return words.charAt(0).toUpperCase() + words.slice(1)
}

let catalogPromise: Promise<SymbolOption[]> | null = null

/**
 * Loads all ~7,400 Material Design Icons (Apache-2.0) as options.
 * `@mdi/js` is imported dynamically, so Vite puts it in its own chunk, loaded after the app starts.
 * The result is cached: every caller shares one load.
 */
export function loadMdiCatalog(): Promise<SymbolOption[]> {
  catalogPromise ??= import('@mdi/js').then((icons) =>
    Object.entries(icons as Record<string, unknown>)
      .filter((entry): entry is [string, string] => entry[0].startsWith('mdi') && typeof entry[1] === 'string')
      .map(([name, path]) => ({ key: mdiExportToKey(name), label: mdiExportToLabel(name), svgPath: path }))
      .sort((a, b) => a.label.localeCompare(b.label)),
  )
  return catalogPromise
}

import { useEffect, useState } from 'react'
import { BUILT_IN_OPTIONS } from './builtInSymbols'
import { loadMdiCatalog } from './mdiCatalog'
import type { SymbolCatalog } from './SymbolCatalog'
import type { SymbolOption } from './SymbolOption'

function buildCatalog(library: SymbolOption[] | null): SymbolCatalog {
  const options = [...BUILT_IN_OPTIONS, ...(library ?? [])]
  return { options, byKey: new Map(options.map((o) => [o.key, o])), isComplete: library !== null }
}

/** Shared across components, so the catalog is built once per page load. */
let loaded: SymbolCatalog | null = null

/** The symbol catalog. Built-ins are available at once; library icons appear when their chunk loads. */
export function useSymbolCatalog(): SymbolCatalog {
  const [catalog, setCatalog] = useState<SymbolCatalog>(() => loaded ?? buildCatalog(null))

  useEffect(() => {
    if (catalog.isComplete) return
    let active = true
    loadMdiCatalog().then((library) => {
      loaded ??= buildCatalog(library)
      if (active) setCatalog(loaded)
    })
    return () => {
      active = false
    }
  }, [catalog.isComplete])

  return catalog
}

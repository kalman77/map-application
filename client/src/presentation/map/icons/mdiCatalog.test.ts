import { describe, expect, it } from 'vitest'
import { isValidSymbolKey } from '../../../domain/symbols'
import { loadMdiCatalog, mdiExportToKey } from './mdiCatalog'

describe('mdiCatalog', () => {
  it.each([
    ['mdiTruck', 'mdi:truck'],
    ['mdiTruckDelivery', 'mdi:truck-delivery'],
    ['mdiNumeric1Box', 'mdi:numeric-1-box'],
    ['mdiRotate3d', 'mdi:rotate-3d'],
    ['mdiAlphaABox', 'mdi:alpha-a-box'],
  ])('%s → %s', (exportName, key) => {
    expect(mdiExportToKey(exportName)).toBe(key)
  })

  it('loads thousands of icons whose keys the server accepts', async () => {
    const catalog = await loadMdiCatalog()

    expect(catalog.length).toBeGreaterThan(7000)
    expect(catalog.find((o) => o.key === 'mdi:tank')?.svgPath).toMatch(/^M/)
    expect(catalog.filter((o) => !isValidSymbolKey(o.key))).toEqual([])
    expect(new Set(catalog.map((o) => o.key)).size).toBe(catalog.length)
  })
})

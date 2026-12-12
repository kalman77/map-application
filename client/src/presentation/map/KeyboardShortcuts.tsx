import { useEffect } from 'react'
import { useMapStore } from '../../application/store/mapStore'

/** Esc leaves drawing/placing mode; Backspace removes the last vertex while drawing. */
export function KeyboardShortcuts() {
  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      const target = e.target as HTMLElement | null
      if (target?.closest('input, textarea, select, [contenteditable="true"]')) return

      const store = useMapStore.getState()
      if (e.key === 'Escape' && store.mode !== 'idle') {
        store.cancel()
      } else if (e.key === 'Backspace' && store.mode === 'drawingPolygon') {
        e.preventDefault()
        store.undoVertex()
      }
    }

    window.addEventListener('keydown', onKeyDown)
    return () => window.removeEventListener('keydown', onKeyDown)
  }, [])

  return null
}

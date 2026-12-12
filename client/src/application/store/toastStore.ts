import { create } from 'zustand'
import type { ToastStoreState } from './ToastStoreState'

let nextId = 1

/**
 * A queue of messages to show. `presentation/components/Toasts` takes each one, displays it,
 * and removes it from the queue. Keeping the queue here lets non-React code (mutation callbacks) notify.
 */
export const useToastStore = create<ToastStoreState>()((set) => ({
  toasts: [],
  show: (kind, message) => set((s) => ({ toasts: [...s.toasts, { id: nextId++, kind, message }] })),
  dismiss: (id) => set((s) => ({ toasts: s.toasts.filter((t) => t.id !== id) })),
}))

/** Shows a toast from outside React (for example in a mutation callback). */
export const notify = {
  success: (message: string) => useToastStore.getState().show('success', message),
  error: (message: string) => useToastStore.getState().show('error', message),
}

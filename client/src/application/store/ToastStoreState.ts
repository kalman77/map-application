import type { Toast } from './Toast'

/** State and actions of the toast queue. */
export interface ToastStoreState {
  toasts: Toast[]
  show(kind: Toast['kind'], message: string): void
  dismiss(id: number): void
}

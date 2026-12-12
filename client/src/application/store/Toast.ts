/** A short message shown in the corner of the screen. */
export interface Toast {
  id: number
  kind: 'success' | 'error'
  message: string
}

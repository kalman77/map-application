import { Toast } from 'primereact/toast'
import { useEffect, useRef } from 'react'
import { useToastStore } from '../../application/store/toastStore'

/** Shows queued messages from the toast store with PrimeReact's Toast, in the bottom-left corner. */
export function Toasts() {
  const toast = useRef<Toast>(null)
  const toasts = useToastStore((s) => s.toasts)
  const dismiss = useToastStore((s) => s.dismiss)

  useEffect(() => {
    for (const t of toasts) {
      toast.current?.show({
        severity: t.kind,
        summary: t.kind === 'success' ? 'Done' : 'Error',
        detail: t.message,
        life: t.kind === 'success' ? 3000 : 6000,
      })
      dismiss(t.id)
    }
  }, [toasts, dismiss])

  return <Toast ref={toast} position="bottom-left" />
}

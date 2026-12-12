import 'leaflet/dist/leaflet.css'
import 'primereact/resources/themes/lara-light-blue/theme.css'
import 'primeicons/primeicons.css'
import './layout.css'
import { PrimeReactProvider } from 'primereact/api'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { App } from './App'
import { AppProviders } from './AppProviders'

const root = document.getElementById('root')
if (!root) throw new Error('#root element not found')

createRoot(root).render(
  <StrictMode>
    <PrimeReactProvider>
      <AppProviders>
        <App />
      </AppProviders>
    </PrimeReactProvider>
  </StrictMode>,
)

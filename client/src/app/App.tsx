import { ConfirmDialog } from 'primereact/confirmdialog'
import { Splitter, SplitterPanel } from 'primereact/splitter'
import { Toasts } from '../presentation/components/Toasts'
import { MapView } from '../presentation/map/MapView'
import { MapDataPanel } from '../presentation/panels/MapDataPanel'
import { ObjectsPanel } from '../presentation/panels/ObjectsPanel'
import { PolygonPanel } from '../presentation/panels/PolygonPanel'

/**
 * The four-panel layout: the map on the left, and Polygon, Objects and Map Data stacked on the right.
 * Drag the bar between the two sides to resize them. The sizes are saved in localStorage.
 */
export function App() {
  return (
    <>
      <Splitter className="app" stateKey="map-app:layout" stateStorage="local" gutterSize={8}>
        <SplitterPanel size={64} minSize={30} className="app__map">
          <MapView />
        </SplitterPanel>
        <SplitterPanel size={36} minSize={22} className="app__sidebar">
          <PolygonPanel />
          <ObjectsPanel />
          <MapDataPanel />
        </SplitterPanel>
      </Splitter>
      <Toasts />
      <ConfirmDialog />
    </>
  )
}

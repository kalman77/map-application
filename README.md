# Map Application

A client/server app for managing **polygons** and **objects** (a standard marker, a custom Jeep, or any of ~7,400 Material Design Icons) on an interactive map.

- **Client:** React 19 + TypeScript 6 + Leaflet (`react-leaflet`), PrimeReact 10 (Lara theme), Material Design Icons, TanStack Query, Zustand, Vite
- **Server:** ASP.NET Core 8 REST API, organised as Clean Architecture
- **Database:** MongoDB, with geometry stored as **GeoJSON** and 2dsphere indexes

The full design is in [PLAN.md](PLAN.md): architecture, API, data model, and 16 UML diagrams.
(Diagrams are Mermaid. GitHub renders them. In VS Code, install the *Markdown Preview Mermaid Support* extension.)

![Two saved polygons and six objects; the Map Data table with a polygon expanded to its vertices and the selected Jeep highlighted](docs/screenshots/overview.jpg)

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/drawing.jpg" alt="Drawing mode: three vertices placed, a rubber-band line follows the cursor, and an unsaved truck is waiting for Save"></td>
    <td width="50%"><img src="docs/screenshots/icon-search.jpg" alt="The icon multiselect searching the Material Design Icons catalog for 'airplane'"></td>
  </tr>
  <tr>
    <td><b>Drawing a polygon.</b> Click to add vertices, then click the first one to close. Unsaved items are drawn faded and wait for Save.</td>
    <td><b>Choosing icons.</b> Search about 7,400 Material Design Icons and add the ones you need to the palette.</td>
  </tr>
</table>

---

## Run it

### Everything in Docker (one command)

```bash
docker compose up --build
```

| What | URL |
|---|---|
| App | http://localhost:3000 |
| API docs (Swagger) | http://localhost:8080/swagger |
| Health check | http://localhost:8080/health |

### Development (hot reload)

```bash
docker compose up -d mongo                         # MongoDB only
dotnet run --project server/src/MapApp.Api         # API on http://localhost:5076
cd client && npm install && npm run dev            # UI on http://localhost:5173 (proxies /api to the API)
```

### Tests

```bash
cd server && dotnet test          # unit + architecture + integration tests (integration needs Docker: Testcontainers)
cd client && npm test             # Vitest
cd client && npm run lint         # ESLint, including the layer-boundary rules
```

---

## Using the app

| Panel | Action | What happens |
|---|---|---|
| **Polygon** | Add | Drawing mode: each map click adds a vertex. Clicking the first vertex again (3+ vertices) closes the polygon. `Esc` cancels, `Backspace` undoes. |
| | Save | Sends each unsaved polygon to the server (`POST /api/polygons`). |
| | Delete | Deletes the selected polygon (`DELETE /api/polygons/{id}`). |
| | Delete all | Deletes every polygon (`DELETE /api/polygons`), after a confirmation. |
| **Objects** | Icon multiselect | Search all ~7,400 icons (plus Marker and Jeep) and pick up to 20 for your palette. The palette is remembered across reloads. |
| | Palette | One click chooses which palette icon the next Add places. |
| | Add | The next map click places the active icon. |
| | Save | Sends all unsaved objects in **one** request (`POST /api/objects`). |
| | Delete | Deletes the selected object (`DELETE /api/objects/{id}`). |
| **Map Data** | – | *Object / Lat / Lon* for **saved** items. Polygons show their centroid; ▸ expands the vertices. Clicking a row selects the item and flies the map to it. |

Drag the bar between the map and the panels to give either side more room. The split is remembered across reloads.

Unsaved items are drawn dashed (polygons) or translucent (objects). They appear in the Map Data table only after Save, so the table always reflects what is in the database.

---

## Project structure

```
server/                         Clean Architecture: dependencies point inward only
  src/MapApp.Domain             entities (Polygon, MapObject), GeoPoint, rules. No dependencies.
  src/MapApp.Application        use-case services, repository ports, DTOs, validation, mapping
  src/MapApp.Infrastructure     MongoDB documents (GeoJSON), repositories, indexes, health check
  src/MapApp.Api                controllers, ProblemDetails error handling, composition root
  tests/                        Domain + Application unit tests, architecture tests, integration tests

client/src/                     the same layering on the front end
  domain/                       plain TS types and pure functions (no React, no Leaflet)
  application/                  gateway port, stores (Zustand), query/mutation hooks
  infrastructure/http/          fetch client, DTOs, mappers (the only lat/lng swap), gateway
  presentation/                 map layers, panels, shared components
  app/                          composition root: providers, layout
```

Every type, interface and class has its own file.

---

## Design decisions

- **Clean Architecture is enforced, not just documented.** On the server, `MapApp.ArchitectureTests` (NetArchTest) fails the build if, for example, the Domain references MongoDB. On the client, ESLint `no-restricted-imports` rules fail the lint if, for example, a component imports the HTTP layer.
- **GeoJSON end to end.** The API speaks GeoJSON and MongoDB stores GeoJSON with `2dsphere` indexes. GeoJSON is `[lon, lat]` while Leaflet is `{lat, lng}`, and the conversion happens only in mappers.
- **Server state vs. UI state.** Saved data lives in the TanStack Query cache. Drafts, the current mode and the selection live in a small Zustand store. The table reads only saved data.
- **Validation in two places.** FluentValidation checks the request shape and returns 400 with per-field errors (for example `items[1].Symbol`). Domain factories enforce invariants (at least 3 distinct vertices, coordinate ranges). A self-intersecting polygon rejected by MongoDB also becomes a 400.
- **PrimeReact 10.9 (the `v10-stable` line)** provides the components: `Splitter` (resizable layout), `MultiSelect` (searchable, virtualised icon list), `SelectButton` (palette), `DataTable` (expandable rows), `Toast` and `ConfirmDialog`. Version 11 is a recent rewrite, so the stable line was chosen. `layout.css` holds only the layout and map-specific styles.
- **Icons are an open key, not a fixed list.** A symbol is `marker`, `jeep` or `library:icon` (for example `mdi:tank`). The server validates the format only, because the catalog is a client concern. A client that doesn't know a key draws a plain marker. `@mdi/js` is loaded lazily as its own chunk, so the first page load stays small.
- **Batch object save is all or nothing.** The whole list is validated before anything is written.
- **IDs are GUIDs created by the domain**, so an entity is always complete and valid, even before it is stored.
- **Pragmatic scope.** There is one service per aggregate instead of CQRS/MediatR (there are 7 operations). Editing and moving items is out of scope, because the task asks for Create/Read/Delete.

## Possible extensions

- Edit polygons and drag markers (`PUT` endpoints)
- Geo queries, now possible thanks to the 2dsphere indexes: "objects inside this polygon"
- More icon libraries: a new `library:` prefix and a loader next to `mdiCatalog.ts`; the server needs no change

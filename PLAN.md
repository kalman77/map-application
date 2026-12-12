# Map Application: Architecture & Plan

Interview task: a client/server app for managing **Polygons** and **Objects** (markers or custom symbols such as a Jeep) on an interactive map.
Stack set by the task: **React** + Leaflet · **ASP.NET Core REST API** · **MongoDB (GeoJSON)**.

Contents
1. Requirements digest
2. Repository strategy
3. Clean Architecture: server
4. Clean Architecture: client
5. Data model (MongoDB, GeoJSON)
6. REST API
7. UML diagrams
8. Decisions to confirm
9. Milestones
10. Pitfalls checklist

---

## 1. Requirements digest

| # | Acceptance criterion | Where it's satisfied |
|---|---|---|
| 1 | Map shows and polygons can be drawn | `MapClickHandler` + `DrawingLayer` + `mapStore` |
| 2 | Polygon Add / Save / Delete work | `PolygonPanel` → `POST/DELETE /api/polygons` |
| 3 | Objects as a Marker or a custom Symbol (Jeep) | `ObjectsPanel` + icon registry |
| 4 | Map Data table shows Object / Lat / Lon and updates after Save | `MapDataPanel` reads **server state** only |
| 5 | Data is stored in and read from MongoDB via REST | Infrastructure layer, 2dsphere-indexed GeoJSON |
| 6 | Code is clean, documented, and modular | Clean Architecture, enforced dependency rule, tests, Swagger, README |

**UI layout:** the map is a large panel on the left. A right-hand column holds three stacked panels: **Polygon**, **Objects**, and **Map Data**.

---

## 2. Repository strategy: **monorepo**

```
map_application_iai/
├── docker-compose.yml     # mongo + api + client → `docker compose up`
├── README.md              # run instructions, design decisions, screenshots
├── PLAN.md                # this file
├── server/                # self-contained .NET solution (own Dockerfile)
└── client/                # self-contained Vite app (own Dockerfile)
```

**Why a monorepo here**
- The reviewer gets **one link, one clone, one `docker compose up`**.
- The API contract and its client change **in the same commit**, so front and back never drift apart.
- One README, one plan, one place to read your design decisions.

Two repos make sense when separate teams own each side or deploy on different schedules. Neither applies to an interview task.
`server/` and `client/` share no code and each has its own Dockerfile, so you can still split them later with `git subtree split`.

---

## 3. Clean Architecture: server (.NET 8)

**Dependency rule:** source dependencies point inward only. The Domain knows nothing about Mongo, HTTP, or JSON.

```
server/
├── MapApp.sln
├── Directory.Build.props                 # Nullable, TreatWarningsAsErrors, analyzers
├── src/
│   ├── MapApp.Domain/                    # ← no dependencies at all
│   │   ├── Entities/        Polygon.cs, MapObject.cs
│   │   ├── ValueObjects/    GeoPoint.cs, SymbolKey.cs ("marker", "jeep", "mdi:truck"…)
│   │   ├── Rules/           NameRules.cs
│   │   └── Exceptions/      DomainValidationException.cs
│   │
│   ├── MapApp.Application/               # → Domain
│   │   ├── Abstractions/    IPolygonRepository.cs, IMapObjectRepository.cs   (ports)
│   │   ├── Contracts/
│   │   │   ├── GeoJson/     GeoJsonPolygonDto.cs, GeoJsonPointDto.cs
│   │   │   ├── Polygons/    PolygonDto.cs, CreatePolygonRequest.cs
│   │   │   └── MapObjects/  MapObjectDto.cs, CreateMapObjectRequest.cs
│   │   ├── Mapping/         GeoJsonMapper.cs (lat/lon flip), PolygonMapper.cs, MapObjectMapper.cs
│   │   ├── Services/        IPolygonService.cs, PolygonService.cs, IMapObjectService.cs, MapObjectService.cs
│   │   ├── Validation/      Position, GeoJsonPoint/Polygon, CreatePolygonRequest, CreateMapObjectRequest/Batch validators
│   │   ├── Exceptions/      RequestValidationException.cs
│   │   └── DependencyInjection.cs        # services.AddApplication()
│   │
│   ├── MapApp.Infrastructure/            # → Application, Domain
│   │   ├── Persistence/
│   │   │   ├── MongoOptions.cs, MongoContext.cs, MongoIndexInitializer.cs (IHostedService), MongoErrorCodes.cs
│   │   │   ├── Health/        MongoHealthCheck.cs
│   │   │   ├── Documents/     PolygonDocument.cs, MapObjectDocument.cs   (Mongo GeoJSON types)
│   │   │   ├── Mapping/       DocumentMapper.cs
│   │   │   └── Repositories/  MongoPolygonRepository.cs, MongoMapObjectRepository.cs   (adapters)
│   │   └── DependencyInjection.cs        # services.AddInfrastructure(config)
│   │
│   └── MapApp.Api/                       # → Application (+ Infrastructure only for composition)
│       ├── Controllers/     PolygonsController.cs, ObjectsController.cs
│       ├── ErrorHandling/   GlobalExceptionHandler.cs   (→ RFC 7807 ProblemDetails)
│       ├── Program.cs                    # composition root: DI, CORS, Swagger, /health
│       └── appsettings.json
├── Dockerfile                            # multi-stage build of MapApp.Api
└── tests/
    ├── MapApp.Domain.UnitTests/          # invariants (ring, ranges)
    ├── MapApp.Application.UnitTests/     # services with mocked ports, validators, mappers
    ├── MapApp.ArchitectureTests/         # NetArchTest: enforces the dependency rule
    └── MapApp.Api.IntegrationTests/      # WebApplicationFactory + Testcontainers.MongoDb
```

**Layer responsibilities**
| Layer | Owns | Must not know about |
|---|---|---|
| Domain | Entities, value objects, invariants (≥ 3 distinct vertices, lat/lon ranges, known symbol) | anything else |
| Application | Use cases (services), ports (repository interfaces), API contracts (DTOs), validation, DTO↔Domain mapping | Mongo, ASP.NET |
| Infrastructure | Mongo documents, repositories implementing the ports, indexes, Domain↔Document mapping | HTTP |
| Api | HTTP: routing, status codes, ProblemDetails, Swagger, DI wiring | Mongo types |

**Pragmatic choices**
- **IDs are `Guid`s generated by the Domain** (`Polygon.Create` assigns one). Entities are therefore always complete and valid, with no "ID assigned later by the database" state. Mongo stores them as `_id` (standard GUID representation).
- **One service per aggregate** (`PolygonService`, `MapObjectService`) instead of CQRS/MediatR. The task has 7 operations, so one handler class per operation would be ceremony. Say so in the README.
- **Two validation levels:** FluentValidation checks the request *shape* (400 with field errors). Domain factories enforce *invariants*, so the domain stays correct even without the API.

---

## 4. Clean Architecture: client (React + TS + Leaflet)

The same idea, scaled to a frontend: **domain ← application ← infrastructure / presentation**, wired together in `app/`.

```
client/
├── Dockerfile                    # build → nginx (also reverse-proxies /api → api)
├── nginx.conf
├── eslint.config.js              # ESLint flat config, including the layer boundaries
├── vite.config.ts                # dev proxy /api → localhost:5076 (no CORS pain) + Vitest config
└── src/                          # one type / interface / class per file
    ├── domain/                   # pure TS: no React, no Leaflet, no fetch
    │   ├── LatLng, ScreenPoint, SymbolKey, ItemKind, InteractionMode, Selection
    │   ├── Polygon, MapObject, DraftPolygon, DraftMapObject, MapDataRow
    │   ├── geo.ts                # formatCoordinate, isWithinPixels, canClosePolygon
    │   ├── symbols.ts            # built-in symbols, default palette, key format, symbolLabel
    │   └── naming.ts             # nextName("Polygon", taken) → "Polygon 3"
    │
    ├── application/              # use cases + state (→ domain)
    │   ├── ports/                # MapDataGateway (interface), GatewayContext, NotFoundError
    │   ├── store/                # mapStore + MapStoreState, FlyRequest; toastStore + Toast, ToastStoreState
    │   ├── mapData/              # buildMapDataRows (saved data → table rows)
    │   ├── hooks/                # usePolygons, useMapObjects, useSavePolygons, useSaveObjects,
    │   │                         # useDeletePolygon, useDeleteAllPolygons, useDeleteObject,
    │   │                         # useMapDataRows, useTakenNames, useGateway, queryKeys
    │   └── errorMessage.ts
    │
    ├── infrastructure/           # adapters (→ application, domain)
    │   └── http/
    │       ├── HttpClient.ts, HttpError.ts   # fetch wrapper, ProblemDetails → Error, 404 → NotFoundError
    │       ├── dto/                          # Position, GeoJson*Dto, PolygonDto, MapObjectDto, Create*Request, ProblemDetails
    │       ├── mappers.ts                    # GeoJSON [lon,lat] ↔ domain {lat,lng}: the only flip
    │       └── HttpMapDataGateway.ts         # implements MapDataGateway
    │
    ├── presentation/             # React components (→ application, domain)
    │   ├── map/          MapView, PolygonLayer, ObjectLayer, DrawingLayer, MapClickHandler,
    │   │                 KeyboardShortcuts, FlyToController, FitToDataOnce, ModeHint, polygonStyles
    │   ├── map/icons/    iconRegistry, mdiCatalog (lazy @mdi/js), useSymbolCatalog, SymbolIcon,
    │   │                 SymbolOption, SymbolCatalog, builtInSymbols, IconState, jeep.svg
    │   ├── panels/       PolygonPanel, ObjectsPanel, SymbolPalettePicker (MultiSelect + search),
    │   │                 SymbolPalette (SelectButton), MapDataPanel, MapDataTable (DataTable), MapDataObjectCell
    │   └── components/   Toasts (PrimeReact Toast)
    │
    └── app/                      # composition root
        ├── main.tsx
        ├── AppProviders.tsx      # QueryClientProvider + GatewayContext(HttpMapDataGateway)
        ├── App.tsx               # PrimeReact Splitter: draggable map | panels
        └── layout.css            # layout + map pieces; components use the PrimeReact Lara theme
```

- **Dependency rule enforced** with ESLint `no-restricted-imports` rules per folder (`eslint.config.js`). For example, `domain/` cannot import `react`, and `presentation/` cannot import `infrastructure/`.
- **The gateway is injected through React context**, so tests can pass in an in-memory gateway.
- **State split** (the core decision on the client):
  | Kind | Tool | Contents |
  |---|---|---|
  | Server state | TanStack Query | saved polygons and objects (the source of truth for the table) |
  | UI state | Zustand | `mode`, in-progress vertices, **drafts** (unsaved), `selected {kind, id}` |
- The map renders saved and draft items, with drafts dashed or translucent. The **Map Data table renders saved items only**, so it visibly updates after each Save.
- **Drawing is custom** (not leaflet-draw or geoman) because the task specifies the exact interaction. `Esc` cancels and `Backspace` undoes the last vertex.

---

## 5. Data model (MongoDB, GeoJSON)

GeoJSON order is **[lon, lat]**. Leaflet and the domain models use **lat/lng**. Conversion happens only in mappers: `client/src/infrastructure/http/mappers.ts`, `Application/Mapping/GeoJsonMapper.cs`, and `Infrastructure/Persistence/Mapping/DocumentMapper.cs`.

**`polygons`**
```json
{
  "_id": UUID("…"),
  "name": "Polygon 1",
  "geometry": { "type": "Polygon",
                "coordinates": [[[34.78,32.08],[34.79,32.08],[34.79,32.09],[34.78,32.08]]] },
  "createdAt": ISODate("…")
}
```
**`objects`**
```json
{
  "_id": UUID("…"),
  "name": "Jeep 1",
  "symbol": "mdi:tank",            // "marker" | "jeep" | "<library>:<icon>"
  "geometry": { "type": "Point", "coordinates": [34.78, 32.08] },
  "createdAt": ISODate("…")
}
```
- **`2dsphere` index on `geometry`** in both collections. Mongo rejects invalid geometry, which enables future queries such as "objects inside polygon".
- If Mongo rejects a self-intersecting polygon (`WriteException` code 16755), the server returns a **400** instead of a 500.

---

## 6. REST API

| Method | Route | Body | Returns | Triggered by |
|---|---|---|---|---|
| GET | `/api/polygons` | – | `200 PolygonDto[]` | app load |
| POST | `/api/polygons` | `CreatePolygonRequest` | `201 PolygonDto` | Polygon **Save** |
| DELETE | `/api/polygons/{id}` | – | `204` / `404` | Polygon **Delete** |
| DELETE | `/api/polygons` | – | `204` | Polygon **Delete all** |
| GET | `/api/objects` | – | `200 MapObjectDto[]` | app load |
| POST | `/api/objects` | `CreateMapObjectRequest[]` | `201 MapObjectDto[]` | Objects **Save** (batch) |
| DELETE | `/api/objects/{id}` | – | `204` / `404` | Objects **Delete** |

Every POST returns the persisted entities ("return updated data"). The client writes them into the query cache, so the table updates without another GET. Errors are ProblemDetails, and Swagger is at `/swagger`.

---

## 7. UML diagrams

All diagrams are Mermaid and render on GitHub, GitLab, and in VS Code.

### 7.1 Use case diagram
```mermaid
flowchart LR
    user((User))
    subgraph System["Map Application"]
        direction TB
        uc1([View map and saved data])
        uc2([Draw polygon])
        uc3([Save polygons])
        uc4([Delete selected polygon])
        uc5([Delete all polygons])
        uc6([Add object with an icon from the palette])
        uc10([Choose palette icons: multiselect with search])
        uc11([Resize map and panels: drag splitter])
        uc7([Save objects])
        uc8([Delete selected object])
        uc9([Select item from map or table])
    end
    user --- uc1
    user --- uc2
    user --- uc3
    user --- uc4
    user --- uc5
    user --- uc6
    user --- uc7
    user --- uc8
    user --- uc9
    user --- uc10
    user --- uc11
    uc4 -. includes .-> uc9
    uc8 -. includes .-> uc9
```

### 7.2 Deployment diagram
```mermaid
flowchart LR
    subgraph Browser
        SPA["React SPA + Leaflet"]
    end
    OSM[("OpenStreetMap tile server")]
    subgraph Compose["docker compose"]
        WEB["client container<br/>nginx: static files + /api proxy<br/>:3000"]
        API["api container<br/>ASP.NET Core 8<br/>:8080"]
        DB[("mongo container<br/>mongo:7<br/>:27017, volume mongo-data")]
    end
    SPA -- "HTTP: index.html, JS" --> WEB
    SPA -- "REST JSON /api/*" --> WEB
    WEB -- "proxy /api/*" --> API
    SPA -- "map tiles" --> OSM
    API -- "MongoDB wire protocol" --> DB
```

### 7.3 Component diagram: server layers (dependency rule)
```mermaid
flowchart TB
    Api["<b>MapApp.Api</b><br/>Controllers · GlobalExceptionHandler · Program.cs"]
    App["<b>MapApp.Application</b><br/>Services · Ports · DTOs · Validators · Mappers"]
    Dom["<b>MapApp.Domain</b><br/>Polygon · MapObject · GeoPoint · SymbolKey"]
    Inf["<b>MapApp.Infrastructure</b><br/>Mongo repositories · Documents · Index initializer"]
    Mongo[("MongoDB")]

    Api --> App
    Api -. "composition root only<br/>AddInfrastructure()" .-> Inf
    Inf --> App
    App --> Dom
    Inf --> Dom
    Inf --> Mongo
```

### 7.4 Component diagram: client layers
```mermaid
flowchart TB
    AppRoot["<b>app/</b><br/>main · AppProviders · App grid"]
    Pres["<b>presentation/</b><br/>MapView, layers · Panels · Table"]
    AppL["<b>application/</b><br/>MapDataGateway port · mapStore · query and mutation hooks"]
    Dom["<b>domain/</b><br/>models · geo utils"]
    Infra["<b>infrastructure/</b><br/>HttpMapDataGateway · DTOs · mappers"]
    Server["REST API"]

    AppRoot --> Pres
    AppRoot --> Infra
    Pres --> AppL
    Pres --> Dom
    AppL --> Dom
    Infra --> AppL
    Infra --> Dom
    Infra -- HTTP --> Server
```

### 7.5 Class diagram: server Domain
```mermaid
classDiagram
    class Polygon {
        +Guid Id
        +string Name
        +IReadOnlyList~GeoPoint~ Vertices
        +DateTime CreatedAt
        +Create(name, vertices)$ Polygon
        +Rehydrate(id, name, vertices, createdAt)$ Polygon
        +Centroid() GeoPoint
    }
    class MapObject {
        +Guid Id
        +string Name
        +SymbolKey Symbol
        +GeoPoint Location
        +DateTime CreatedAt
        +Create(name, symbol, location)$ MapObject
        +Rehydrate(id, name, symbol, location, createdAt)$ MapObject
    }
    class GeoPoint {
        <<value object>>
        +double Latitude
        +double Longitude
        +GeoPoint(latitude, longitude)
    }
    class SymbolKey {
        <<value object>>
        +string Value
        +IsValid(value)$ bool
        +DisplayName() string
    }
    class DomainValidationException {
        +string Message
    }
    Polygon "1" *-- "3..*" GeoPoint : vertices
    MapObject "1" *-- "1" GeoPoint : location
    MapObject --> SymbolKey
    SymbolKey ..> DomainValidationException : throws
    Polygon ..> DomainValidationException : throws
    MapObject ..> DomainValidationException : throws
    GeoPoint ..> DomainValidationException : throws
```

### 7.6 Class diagram: server Application, Infrastructure, Api
```mermaid
classDiagram
    direction LR
    class PolygonsController {
        +GetAll() Task~ActionResult~
        +Create(CreatePolygonRequest) Task~ActionResult~
        +Delete(Guid id) Task~ActionResult~
        +DeleteAll() Task~ActionResult~
    }
    class ObjectsController {
        +GetAll() Task~ActionResult~
        +CreateMany(List~CreateMapObjectRequest~) Task~ActionResult~
        +Delete(Guid id) Task~ActionResult~
    }
    class IPolygonService {
        <<interface>>
        +GetAllAsync() Task~IReadOnlyList~PolygonDto~~
        +CreateAsync(CreatePolygonRequest) Task~PolygonDto~
        +DeleteAsync(Guid) Task~bool~
        +DeleteAllAsync() Task
    }
    class IMapObjectService {
        <<interface>>
        +GetAllAsync() Task~IReadOnlyList~MapObjectDto~~
        +CreateManyAsync(IReadOnlyList~CreateMapObjectRequest~) Task~IReadOnlyList~MapObjectDto~~
        +DeleteAsync(Guid) Task~bool~
    }
    class PolygonService
    class MapObjectService
    class IPolygonRepository {
        <<interface>>
        +GetAllAsync() Task~IReadOnlyList~Polygon~~
        +AddAsync(Polygon) Task
        +DeleteAsync(Guid) Task~bool~
        +DeleteAllAsync() Task
    }
    class IMapObjectRepository {
        <<interface>>
        +GetAllAsync() Task~IReadOnlyList~MapObject~~
        +AddManyAsync(IReadOnlyList~MapObject~) Task
        +DeleteAsync(Guid) Task~bool~
    }
    class MongoPolygonRepository {
        -IMongoCollection~PolygonDocument~ collection
    }
    class MongoMapObjectRepository {
        -IMongoCollection~MapObjectDocument~ collection
    }
    class PolygonDocument {
        +Guid Id
        +string Name
        +GeoJsonPolygon Geometry
        +DateTime CreatedAt
    }
    class MapObjectDocument {
        +Guid Id
        +string Name
        +string Symbol
        +GeoJsonPoint Geometry
        +DateTime CreatedAt
    }
    class MongoContext {
        +Polygons IMongoCollection~PolygonDocument~
        +Objects IMongoCollection~MapObjectDocument~
    }

    PolygonsController --> IPolygonService
    ObjectsController --> IMapObjectService
    PolygonService ..|> IPolygonService
    MapObjectService ..|> IMapObjectService
    PolygonService --> IPolygonRepository
    MapObjectService --> IMapObjectRepository
    MongoPolygonRepository ..|> IPolygonRepository
    MongoMapObjectRepository ..|> IMapObjectRepository
    MongoPolygonRepository --> MongoContext
    MongoMapObjectRepository --> MongoContext
    MongoPolygonRepository ..> PolygonDocument
    MongoMapObjectRepository ..> MapObjectDocument
```

### 7.7 Class diagram: API contracts (DTOs)
```mermaid
classDiagram
    class GeoJsonPolygonDto {
        +string type = "Polygon"
        +double[][][] coordinates
    }
    class GeoJsonPointDto {
        +string type = "Point"
        +double[] coordinates
    }
    class CreatePolygonRequest {
        +string? Name
        +GeoJsonPolygonDto Geometry
    }
    class PolygonDto {
        +Guid Id
        +string Name
        +GeoJsonPolygonDto Geometry
        +GeoJsonPointDto Centroid
        +DateTime CreatedAt
    }
    class CreateMapObjectRequest {
        +string? Name
        +string Symbol
        +GeoJsonPointDto Geometry
    }
    class MapObjectDto {
        +Guid Id
        +string Name
        +string Symbol
        +GeoJsonPointDto Geometry
        +DateTime CreatedAt
    }
    CreatePolygonRequest --> GeoJsonPolygonDto
    PolygonDto --> GeoJsonPolygonDto
    PolygonDto --> GeoJsonPointDto
    CreateMapObjectRequest --> GeoJsonPointDto
    MapObjectDto --> GeoJsonPointDto
```

### 7.8 Class diagram: client
```mermaid
classDiagram
    class LatLng {
        <<type>>
        +number lat
        +number lng
    }
    class Polygon {
        <<type>>
        +string id
        +string name
        +LatLng[] vertices
        +LatLng centroid
    }
    class MapObject {
        <<type>>
        +string id
        +string name
        +SymbolKey symbol
        +LatLng location
    }
    class SymbolKey {
        <<type>>
        string: marker, jeep, mdi:truck …
    }
    class MapDataGateway {
        <<interface>>
        +getPolygons() Promise~Polygon[]~
        +createPolygon(draft) Promise~Polygon~
        +deletePolygon(id) Promise~void~
        +deleteAllPolygons() Promise~void~
        +getObjects() Promise~MapObject[]~
        +createObjects(drafts) Promise~MapObject[]~
        +deleteObject(id) Promise~void~
    }
    class HttpMapDataGateway {
        -HttpClient http
    }
    class MapStore {
        <<zustand>>
        +Mode mode
        +LatLng[] drawingVertices
        +DraftPolygon[] draftPolygons
        +DraftMapObject[] draftObjects
        +SymbolKey[] palette  (persisted)
        +SymbolKey activeSymbol  (persisted)
        +Selection? selected
        +startDrawingPolygon()
        +addVertex(LatLng)
        +undoVertex()
        +closePolygon()
        +cancel()
        +setPalette(SymbolKey[])
        +setActiveSymbol(SymbolKey)
        +startPlacingObject()
        +placeObject(LatLng, name)
        +removeDraft(kind, id)
        +select(Selection)
        +clearSelection()
    }
    class Mode {
        <<union>>
        idle
        drawingPolygon
        placingObject
    }
    class Selection {
        <<type>>
        +kind: polygon | object
        +string id
        +boolean isDraft
    }
    HttpMapDataGateway ..|> MapDataGateway
    MapDataGateway ..> Polygon
    MapDataGateway ..> MapObject
    Polygon *-- LatLng
    MapObject *-- LatLng
    MapObject --> SymbolKey
    MapStore --> Mode
    MapStore --> Selection
```

### 7.9 Component tree: client UI
```mermaid
flowchart TD
    main["main.tsx"] --> Providers["AppProviders<br/>QueryClient · GatewayContext"]
    Providers --> App["App: PrimeReact Splitter<br/>drag the gutter to resize"]
    App --> MapView["MapView: left, large"]
    App --> Sidebar["Sidebar: right column"]
    MapView --> Tile["TileLayer (OSM)"]
    MapView --> PL["PolygonLayer<br/>saved + drafts"]
    MapView --> OL["ObjectLayer<br/>saved + drafts, iconRegistry"]
    MapView --> DL["DrawingLayer<br/>vertices + rubber band"]
    MapView --> MCH["MapClickHandler<br/>routes clicks by mode"]
    Sidebar --> PP["PolygonPanel<br/>Add · Save · Delete · Delete all"]
    Sidebar --> OP["ObjectsPanel<br/>SymbolPalettePicker · SymbolPalette<br/>Add · Save · Delete"]
    Sidebar --> MDP["MapDataPanel"]
    MDP --> MDT["MapDataTable (DataTable)<br/>Object · Lat · Lon, expandable rows"]
```

### 7.10 State machine: client interaction mode
```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> DrawingPolygon: Polygon Add
    DrawingPolygon --> DrawingPolygon: map click adds vertex
    DrawingPolygon --> DrawingPolygon: Backspace removes last vertex
    DrawingPolygon --> Idle: click first vertex with 3+ vertices, draft created
    DrawingPolygon --> Idle: Esc cancels
    Idle --> PlacingObject: Objects Add with chosen symbol
    PlacingObject --> Idle: map click, draft object created
    PlacingObject --> Idle: Esc cancels
    Idle --> Idle: click item selects it
```

### 7.11 State machine: item lifecycle (polygon or object)
```mermaid
stateDiagram-v2
    [*] --> Draft: created on map
    Draft --> Saving: Save clicked
    Saving --> Saved: 201 Created
    Saving --> Draft: error, kept for retry
    Draft --> [*]: Delete, local only
    Saved --> Deleting: Delete clicked
    Deleting --> [*]: 204 No Content
    Deleting --> Saved: error, toast shown
```

### 7.12 Activity diagram: polygon drawing click handling
```mermaid
flowchart TD
    Start([Map click while mode = DrawingPolygon]) --> Q1{"3+ vertices and click<br/>within 10px of first vertex?"}
    Q1 -- Yes --> Close["closeRing(): append first vertex"]
    Close --> Draft["Add DraftPolygon to store"]
    Draft --> Idle(["mode = Idle"])
    Q1 -- No --> Add["addVertex(latlng)"]
    Add --> Render["DrawingLayer re-renders<br/>vertices + polyline"]
    Render --> Wait([Wait for next click / Esc / Backspace])
```

### 7.13 Sequence: app load
```mermaid
sequenceDiagram
    participant App
    participant Q as TanStack Query
    participant G as HttpMapDataGateway
    participant API as REST API
    participant DB as MongoDB
    App->>Q: usePolygons(), useMapObjects()
    par polygons
        Q->>G: getPolygons()
        G->>API: GET /api/polygons
        API->>DB: find({})
        DB-->>API: documents
        API-->>G: 200 PolygonDto[]
        G-->>Q: Polygon[] (lon,lat → lat,lng)
    and objects
        Q->>G: getObjects()
        G->>API: GET /api/objects
        API->>DB: find({})
        DB-->>API: documents
        API-->>G: 200 MapObjectDto[]
        G-->>Q: MapObject[]
    end
    Q-->>App: data → map layers + MapDataTable
```

### 7.14 Sequence: draw and save a polygon
```mermaid
sequenceDiagram
    actor U as User
    participant PP as PolygonPanel
    participant S as mapStore
    participant M as MapClickHandler
    participant H as usePolygons
    participant G as HttpMapDataGateway
    participant C as PolygonsController
    participant PS as PolygonService
    participant R as MongoPolygonRepository
    participant DB as MongoDB

    U->>PP: click Add
    PP->>S: startDrawingPolygon()
    loop each vertex
        U->>M: click map
        M->>S: addVertex(latlng)
    end
    U->>M: click first vertex
    M->>S: closePolygon()
    Note over S: DraftPolygon rendered dashed

    U->>PP: click Save
    PP->>H: savePolygons(drafts)
    H->>G: createPolygon(draft)
    G->>C: POST /api/polygons (GeoJSON)
    C->>PS: CreateAsync(request)
    PS->>PS: validate shape, Polygon.Create()
    PS->>R: AddAsync(polygon)
    R->>DB: insertOne(PolygonDocument)
    DB-->>R: ack
    R-->>PS: done
    PS-->>C: PolygonDto
    C-->>G: 201 Created + PolygonDto
    G-->>H: Polygon
    H->>H: add to query cache
    H->>S: removeDraft(polygon, draftId)
    Note over PP,H: MapDataTable re-renders with new rows
```

### 7.15 Sequence: add and save objects (batch)
```mermaid
sequenceDiagram
    actor U as User
    participant OP as ObjectsPanel
    participant S as mapStore
    participant M as MapClickHandler
    participant H as useMapObjects
    participant API as ObjectsController
    participant MS as MapObjectService
    participant R as MongoMapObjectRepository
    participant DB as MongoDB

    U->>OP: choose Jeep, click Add
    OP->>S: startPlacingObject(jeep)
    U->>M: click map
    M->>S: placeObject(latlng)
    Note over S: repeat Add for more objects
    U->>OP: click Save
    OP->>H: saveObjects(draftObjects)
    H->>API: POST /api/objects [ ... ]
    API->>MS: CreateManyAsync(requests)
    MS->>MS: validate all, MapObject.Create() each
    alt any item invalid
        MS-->>API: ValidationException
        API-->>H: 400 ProblemDetails (per-item errors)
        H-->>OP: toast, drafts kept
    else all valid
        MS->>R: AddManyAsync(objects)
        R->>DB: insertMany
        DB-->>R: ack
        MS-->>API: MapObjectDto[]
        API-->>H: 201 Created + MapObjectDto[]
        H->>H: append to cache
        H->>S: clear draftObjects
    end
```

### 7.16 Sequence: delete selected item / delete all
```mermaid
sequenceDiagram
    actor U as User
    participant PP as PolygonPanel
    participant S as mapStore
    participant H as usePolygons
    participant API as REST API
    participant DB as MongoDB

    U->>PP: click Delete
    PP->>S: read selected
    alt selected is a draft
        PP->>S: removeDraft(polygon, id)
    else selected is saved
        PP->>H: deletePolygon(id)
        H->>API: DELETE /api/polygons/{id}
        API->>DB: deleteOne({_id: id})
        DB-->>API: deletedCount
        alt deletedCount = 1
            API-->>H: 204 No Content
            H->>H: remove from cache
            H->>S: clearSelection()
        else not found
            API-->>H: 404 ProblemDetails
            H->>H: invalidate + refetch, toast
        end
    end

    U->>PP: click Delete all (confirm dialog)
    PP->>H: deleteAllPolygons()
    H->>API: DELETE /api/polygons
    API->>DB: deleteMany({})
    API-->>H: 204 No Content
    H->>H: clear cache
    H->>S: clear draftPolygons
```

---

## 8. Decisions to confirm (task is ambiguous)

1. **How polygons appear in the Map Data table.** **Recommended:** one row per polygon showing its centroid, expandable to list its vertices.
2. **When polygons are saved.** **Recommended:** keep drafts until **Save** is clicked, rather than saving each polygon as soon as it's closed.
3. **Edit and move are out of scope** (the task asks only for Create/Read/Delete). List them in the README as an extension.

---

## 9. Milestones

| # | Milestone | Done when |
|---|---|---|
| M0 | Scaffold: solution with 4 src + 4 test projects and their references; Vite react-ts with the layer folders and ESLint boundary rules; `docker-compose` with Mongo | both apps boot; `/health` reaches Mongo; architecture test passes |
| M1 | Domain: entities, `GeoPoint`, invariants, plus unit tests | `dotnet test` green |
| M2 | Application: ports, DTOs, mappers, validators, services, plus unit tests with mocked ports | green |
| M3 | Infrastructure + Api: Mongo repositories, indexes, controllers, ProblemDetails, Swagger, plus integration tests (Testcontainers) | all 7 endpoints work in Swagger |
| M4 | Client foundation: domain models, gateway port + HTTP adapter, store, query hooks, 4-panel layout, map rendering saved data | data loads on the map |
| M5 | Polygon flow: drawing hook, drafts, Save, Delete, Delete all | criteria 1–2 |
| M6 | Objects flow: symbol picker, placement, Jeep icon, batch Save, Delete | criterion 3 |
| M7 | Map Data table, map↔table selection sync, fly-to | criterion 4 |
| M8 | Polish: toasts, empty states, disabled buttons, Vitest for `domain/geo.ts`, the store, and the drawing hook | |
| M9 | Dockerfiles (api, client with nginx), `docker compose up` end to end, README with screenshots and design decisions | criterion 6 |

---

## 10. Pitfalls checklist

- [ ] [lat, lng] vs [lon, lat]: flip only in the mappers
- [ ] GeoJSON polygon ring must be **closed** and have at least 4 positions
- [ ] The click that closes the polygon must not also add a vertex
- [ ] Map clicks in `drawingPolygon` / `placingObject` mode must not trigger selection
- [ ] Leaflet default marker icons break under Vite bundling: import the PNG assets explicitly
- [ ] Use the Vite dev proxy and the nginx proxy for `/api`. CORS is then only a fallback.
- [ ] Register Mongo `GuidSerializer(GuidRepresentation.Standard)` at startup
- [ ] Batch POST with an invalid item: reject the whole batch with per-item errors
- [ ] Self-intersecting polygon error from the 2dsphere index → 400, not 500

# System Architecture & Infrastructure Design

## 1. System Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────┐
│                        CLIENT (Flutter)                             │
│                                                                     │
│  ┌──────────┐ ┌──────────┐ ┌───────────┐ ┌──────────┐ ┌─────────┐ │
│  │ Map View │ │ GPS/Loc  │ │ Offline   │ │ Fog-of-  │ │ Social  │ │
│  │ (Mapbox) │ │ Service  │ │ Store     │ │ War      │ │ & UGC   │ │
│  │          │ │          │ │ (SQLite)  │ │ Renderer │ │ Screens │ │
│  └──────────┘ └──────────┘ └───────────┘ └──────────┘ └─────────┘ │
│              ┌──────────────────────┐                               │
│              │  Sync Engine         │                               │
│              │  (Queue + CRDT)      │                               │
│              └─────────┬────────────┘                               │
└────────────────────────┼────────────────────────────────────────────┘
                         │ HTTPS / WebSocket
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│                      API GATEWAY                                    │
│                 Rate limiting, Auth (JWT)                           │
└────────────┬──────────────┬──────────────┬──────────────┬───────────┘
             ▼              ▼              ▼              ▼
    ┌────────────┐ ┌────────────┐ ┌────────────┐ ┌────────────────┐
    │ Core API   │ │ Geo/Map    │ │ Social     │ │ AI Service     │
    │ Auth,Users │ │ Map Match, │ │ Friends,   │ │ Route Suggest, │
    │ Profiles,  │ │ Fog State, │ │ Leaderboard│ │ NL Guide,      │
    │ Achievemts │ │ Routes     │ │ Teams      │ │ Smart Achieve  │
    └─────┬──────┘ └─────┬──────┘ └─────┬──────┘ └───────┬────────┘
          ▼              ▼              ▼                 ▼
    ┌─────────────────────────────────────────────────────────────┐
    │                     DATA LAYER                              │
    │  ┌───────────┐ ┌───────────┐ ┌──────────┐ ┌─────────────┐ │
    │  │ PostgreSQL│ │ PostGIS   │ │ Redis    │ │ S3/Object   │ │
    │  │ (Users,   │ │ (Geo data,│ │ (Cache,  │ │ Store       │ │
    │  │  Social,  │ │  Streets, │ │  Leader- │ │ (Tiles,     │ │
    │  │  Achieve) │ │  Traces)  │ │  boards) │ │  Media)     │ │
    │  └───────────┘ └───────────┘ └──────────┘ └─────────────┘ │
    └─────────────────────────────────────────────────────────────┘
```

**Key architectural decision:** These are logical modules within a single deployable monolith, not separate microservices. Split only when a clear scaling boundary emerges. For solo dev, monolith-first is correct.

---

## 2. Data Model

### Raw GPS Traces (write-heavy, append-only)
```sql
tracking_sessions (
  id              UUID PK,
  user_id         UUID FK,
  started_at      TIMESTAMPTZ,
  ended_at        TIMESTAMPTZ,
  mode            ENUM('walk', 'run', 'bike', 'drive'),
  device_info     JSONB
)

tracking_points (
  id              BIGSERIAL PK,
  session_id      UUID FK,
  lat             DOUBLE,
  lng             DOUBLE,
  altitude        DOUBLE,
  accuracy        FLOAT,
  speed           FLOAT,
  recorded_at     TIMESTAMPTZ
  -- Partitioned by user_id hash + time range
)
```

### Street Segments (the exploration state)
```sql
street_segments (
  id              BIGINT PK,  -- stable geometry hash
  geometry        GEOMETRY(LineString, 4326),
  name            TEXT,
  highway_type    TEXT,
  city            TEXT,
  length_meters   FLOAT
  -- Spatial index: GIST on geometry
)

user_explored_segments (
  user_id         UUID,
  segment_id      BIGINT,
  first_explored  TIMESTAMPTZ,
  explore_mode    ENUM('walk', 'run', 'bike', 'drive'),
  PRIMARY KEY (user_id, segment_id)
)
```

**Key insight:** You store the fog-of-war as a **set of segment IDs per user**, NOT as a raster bitmap. The client renders fog by checking which segments the user has explored. Explored = bright, unexplored = fogged.

### Social & Gamification
```sql
users (id, email, display_name, avatar_url, subscription, stats JSONB)
achievements (id, name, description, criteria JSONB, tier)
user_achievements (user_id, achievement_id, earned_at, progress)
friendships (user_a, user_b, status, created_at)
teams (id, name, created_by)
```

### User-Generated Content
```sql
landmarks (id, user_id, location GEOMETRY(Point, 4326), name, description, category, photos[], is_public)
reviews (id, user_id, landmark_id, rating, body)
viewpoints (id, user_id, location, bearing, pitch, description, photo_url)
routes (id, created_by, name, geometry, segment_ids[], distance_m, type)
```

---

## 3. Fog-of-War Rendering

### Solution: Vector Tile Approach with Runtime Styling

1. **Serve street segments as vector tiles** (Martin, pg_tileserv, or Tippecanoe)
2. **On client**, maintain a local Set of explored segment IDs (synced from server, ~400KB for 50K segments)
3. **Use Mapbox GL's `feature-state` API** — set `explored: true/false` on features as tiles load, style references `feature-state.explored`
4. **Fog effect:** Dark semi-transparent rectangle over viewport, explored streets drawn as bright wide lines that "punch through"

**Performance:** Mapbox GL Native is GPU-accelerated. A viewport at zoom 14 contains 200-500 segments — well within real-time budgets.

---

## 4. Map Matching Pipeline

```
GPS points arrive (batch or near-real-time)
  → Filter: remove points with accuracy > 30m
  → Filter: remove stationary clusters
  → Send to Valhalla trace_attributes (HMM map matching)
  → Receive matched edge/segment IDs
  → Upsert into user_explored_segments
  → Update user stats
  → Check achievement triggers
```

**When to run:** NOT real-time. Process traces in a background job after session ends or after offline sync.

---

## 5. Offline-First Architecture

### Sync Engine Design
```sql
-- Local Write Queue (SQLite)
sync_queue (
  id              INTEGER PK AUTOINCREMENT,
  entity_type     TEXT,
  entity_id       UUID,
  operation       TEXT,
  payload         JSON,
  created_at      INTEGER,
  synced_at       INTEGER  -- NULL = pending
)
```

**Conflict resolution:** Most data is append-only or monotonically growing. Explored segments only get added. Tracking points are immutable. Achievements only get earned. For user profile edits: last-writer-wins is acceptable.

### GPS Data Storage Tiers
1. **Hot (0-30 days):** Raw points in PostgreSQL
2. **Warm (30-365 days):** Compressed to S3 as Parquet files
3. **Cold (>365 days):** Delete raw points, keep only explored segments

---

## 6. Scale Considerations

### user_explored_segments stays small
Even a power user with 100K explored segments = 100K rows — trivially small. Index on `user_id` makes lookups instant.

### Leaderboard Denormalization
```
Redis sorted sets:
  leaderboard:global:total_km
  leaderboard:city:{city_id}:km
  leaderboard:weekly:{week}:km (TTL: 2 weeks)
```

---

## 7. AI Integration Architecture

| Feature | Trigger | Model | Caching |
|---|---|---|---|
| Route narrative | User requests | Claude API | Cache per route, indefinitely |
| Neighborhood guide | "Tell me about this area" | Claude API | Cache per area, 30 days |
| Smart achievements | After sync | Rules engine + Claude for descriptions | Cache text at creation |
| Exploration insights | Weekly digest | Claude API | Generate once per week |
| NL search | "Find a quiet park near me" | Claude with function calling | No cache (personalized) |

### Cost Estimates (10K DAU)
- With caching: **$1,500-2,500/month**
- Must be covered by subscription revenue

---

## 8. Technical Landmines

### 1. OSM Data Quality (HIGH)
Coverage varies wildly by region. Some "streets" are private driveways. Segment IDs must be stable across OSM updates.

### 2. iOS Background Location (HIGH)
Apple aggressively restricts and reviews. Expect 2-3 review cycles. Make background optional.

### 3. Map Matching at Walking Speed (MEDIUM-HIGH)
Works poorly in dense urban grids with parallel streets 20m apart. Tune HMM conservatively.

### 4. Vector Tile Serving Costs (MEDIUM)
Cache aggressively at CDN layer — tiles are same for all users.

### 5. The "99% Problem" (MEDIUM)
Users obsess over 100% completion. Some segments are unreachable (private driveways, highway ramps). Filter non-walkable highways, allow community curation.

### 6. Revenue vs. Infrastructure Costs (HIGH)
Cost per active user: $0.23-0.78/month. With $4.99 subscription and 5% conversion, free users must cost near-zero.

### 7. Coordinate Edge Cases (LOW)
PostGIS geometry on SRID 4326 breaks near antimeridian and poles. Use `geography` type for distance calculations.

### 8. Map Performance on Low-End Android (MEDIUM)
Rendering 10K+ segments with data-driven styling can hit walls on mid-range Android. Profile early.

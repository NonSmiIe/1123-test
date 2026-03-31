# Map Data & OpenStreetMap Geospatial Engineering

## 1. OpenStreetMap Data Structure

### Primitives
- **Nodes:** Point features with lat/lon. Every road vertex is a node.
- **Ways:** Ordered lists of node references. A street = a way. One named street may be dozens of ways (split at intersections).
- **Relations:** Groups of ways/nodes (bus routes, turn restrictions).
- **Tags:** Key-value pairs. Critical: `highway=*` for streets.

### Highway Classification
| Tag | Meaning | Track? |
|---|---|---|
| `highway=motorway` | Freeway | Maybe (not walkable) |
| `highway=primary` | Primary road | Yes |
| `highway=secondary` | Secondary road | Yes |
| `highway=tertiary` | Tertiary road | Yes |
| `highway=residential` | Residential street | Yes |
| `highway=service` | Parking lots, driveways | Probably not |
| `highway=footway` | Foot path | Yes (walkers) |
| `highway=cycleway` | Bike path | Yes (cyclists) |
| `highway=path` | Generic path | Yes |

### Extraction Tools
- **osmium-tool** — C++ CLI, extremely fast, production choice for bulk extraction
- **osm2pgsql** — Imports into PostgreSQL/PostGIS (the standard)
- **Overpass API** — Query language for on-the-fly extraction (rate-limited)
- **Planet file** — Entire OSM = ~70GB PBF. Regional extracts from Geofabrik.

### Data Quality by Region
- **Excellent:** Germany, Netherlands, Japan, UK, France, US major cities
- **Good:** Eastern Europe, Brazil, India (urban), Australia
- **Moderate:** Southeast Asia, Middle East urban
- **Poor:** Rural Sub-Saharan Africa, Central Asia, parts of China

**Key insight:** Data quality matters less than expected — if a street is missing from OSM, the user simply doesn't get credit. App still functions, just with lower resolution.

### Licensing (ODbL)
- Attribution required: "Data (c) OpenStreetMap contributors, ODbL"
- Share-alike for derivative databases if distributed
- Using OSM server-side for matching is fine; distributing processed database triggers share-alike
- Update frequency: monthly or quarterly is sufficient for this app

---

## 2. Map Matching (GPS -> Streets)

### Hidden Markov Model (HMM) Approach
The standard algorithm (Newson & Krumm, 2009):

1. For each GPS point, find candidate road segments within ~50-200m
2. **Emission probability:** Gaussian based on distance from point to candidate
3. **Transition probability:** Based on great-circle vs. network distance ratio
4. **Viterbi algorithm:** Find most probable sequence of road segments

### Open Source Engines
- **Valhalla Meili** — HMM-based, well-maintained, self-hostable. **Strongest candidate.**
- **OSRM** — Very fast, simplified HMM, `/match` endpoint. Memory-hungry.
- **GraphHopper** — Java-based, flexible.
- **FMM** — C++, optimized for batch processing.

### On-Device vs Server-Side
| | On-Device | Server-Side |
|---|---|---|
| Accuracy | 80-90% | 95-99% |
| Latency | Immediate | 50-200ms |
| Offline | Yes | Needs network |
| Data needed | Local area only | Full city graph |

**Recommended hybrid:** On-device simple snap for instant feedback, server-side HMM for authoritative matching on sync.

### Accuracy Expectations
- Open sky, good GPS: 97-99%
- Urban canyon (downtown): 85-95%
- Parallel roads: 90-95% (where HMM shines)
- Indoor/underground: GPS fails entirely (hard limit)
- Sparse GPS (30s+ intervals): 80-90%

---

## 3. Street Segment Representation

### Options
**A. OSM Way IDs directly** — Natural but unstable (IDs change when mappers edit).
**B. Fixed-length segments (~50-100m)** — Uniform but arbitrary boundaries.
**C. Intersection-to-intersection with stable IDs (Recommended)** — Split at intersections, ID = geometry hash. Matches human intuition ("the block between 5th and 6th"). Max length cap at 500m.

### Segment Data Structure
```
segment {
  id: uint64 (stable hash of geometry)
  geometry: [lat/lng pairs]
  osm_way_ids: [uint64]  // reference, not primary key
  name: string?
  highway_class: enum
  length_meters: float
  city_id: uint32
}
```

### "Percentage Explored" Calculation
- Denominator: total length of all trackable segments within city boundary
- Numerator: total length of segments user has matched to
- Segment counts as explored if user has GPS matched to ≥80% of its length

### Storage Per User
| City Size | Segments | Explored Bitset |
|---|---|---|
| Small town (10K pop) | 500-2,000 | ~250 bytes |
| Medium city (200K) | 5K-15K | ~2 KB |
| Large city (1M) | 20K-80K | ~10 KB |
| Megacity (10M) | 100K-500K | ~60 KB |

Trivially small.

---

## 4. Fog-of-War Rendering Approaches

### Option A: Raster Tile Overlay
Pre-render PNG tiles at each zoom level. Explored = transparent, unexplored = fog. Cache per tile.
- **Pros:** Smooth visual, standard infrastructure
- **Cons:** Must re-render on exploration changes, storage-heavy, impractical for solo dev

### Option B: Vector Line Overlay (Recommended)
Render explored streets as thick colored lines on transparent overlay. Dim base map, brighten explored areas.
- **Pros:** No tile pre-rendering, instant updates, compact data, works with vector base maps
- **Cons:** "Fog" masking effect is harder (need framebuffer or polygon subtraction)

### Option C: Polygon Buffer
Buffer each segment by ~30m, union all, subtract from viewport. Render remaining as fog.
- **Pros:** Most accurate fog effect
- **Cons:** Computationally expensive, not viable for real-time on phone

### Recommended: Hybrid Vector + Fog Mask
1. Base map styled normally
2. Dark semi-transparent rectangle over viewport (fog)
3. Explored streets as thick bright lines with `composite` blend mode punching through fog
4. MapLibre/Mapbox `feature-state` API for per-segment explored/unexplored styling

---

## 5. Offline Map Support

### Vector Tiles (Recommended)
| Area | Zoom 0-14 | Zoom 0-16 | Zoom 0-18 |
|---|---|---|---|
| Single city | ~30MB | ~80MB | ~300MB |
| Metro area | ~80MB | ~200MB | ~800MB |
| Small country | ~200MB | ~500MB | ~2GB |

Zoom 0-16 is the sweet spot for this app.

### MapLibre Offline
- Download regions as offline packs
- Ambient caching (auto-cache viewed tiles, default 50MB)
- Multiple offline regions supported

### Sync Strategy
- Record GPS traces locally to SQLite
- Upload raw traces on connectivity
- Server runs HMM matching, returns corrected segments
- Client merges (union, no conflicts)
- Day's traces = ~100KB compressed

---

## 6. Global Scale Considerations

### China
OSM has basic coverage but is offset due to GCJ-02 coordinate requirements. GPS must be converted. Legal requirement.

### South Korea
Good OSM coverage but government restricts map data export.

### Unnamed Streets
~30-50% of OSM ways lack names. In Japan, blocks have addresses, not streets. Display as "Unnamed Road" or highway classification. Still track them.

### RTL Languages
MapLibre GL handles bidirectional text. Store names in UTF-8. Test with Arabic/Hebrew.

---

## 7. Performance Optimization

### Spatial Indexing

**R-tree:** Classic. Used by PostGIS (GIST index), SQLite R*tree. O(log n) queries.

**H3 (Uber's Hexagonal Index):** Resolution 9 (~175m) or 10 (~65m). O(1) hash lookups. Great for viewport queries and offline data partitioning. **Recommended for this app.**

**S2 Geometry (Google):** Similar cell-based approach. More general but less intuitive.

### Efficient Viewport Queries
```sql
SELECT s.id, s.geometry
FROM segments s
JOIN segment_h3 sh ON s.id = sh.segment_id
JOIN explored e ON s.id = e.segment_id
WHERE sh.h3_cell IN (?, ?, ...)  -- viewport cells
```
Must complete in <50ms on-device for smooth scrolling.

### Level of Detail
- Zoom <12: only major roads (primary/secondary)
- Zoom 12-14: add tertiary/residential
- Zoom >14: show all including footways/paths

### Memory Budget
- Segment geometries in viewport: 0.2-1MB
- Explored bitset for city: 10-60KB
- H3 index: ~500KB
- **Total per-city working memory: <5MB**

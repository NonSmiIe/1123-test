# Battery & Performance Optimization

## 1. GPS Battery Impact by Mode

| Mode | Drain/Hour | Acceptable? |
|---|---|---|
| Continuous GPS (1s interval) | 8-15% | Only active sessions |
| GPS every 5s | 5-8% | Active session default |
| GPS every 30s | 2-4% | Walking exploration |
| Significant location change | 0.5-1% | Background passive |
| Screen-on map + GPS | 15-25% | Expected |

**Target:** Active session <6-8%/hr screen off. Screen on <12-15%/hr.

### Optimal Polling by Activity
| Activity | Speed | Interval | Accuracy |
|---|---|---|---|
| Walking | 3-6 km/h | 5-10s | 10m |
| Running | 8-15 km/h | 3-5s | 10m |
| Cycling | 15-30 km/h | 2-4s | 10m |
| Driving | 30-120 km/h | 1-3s | Best |
| Stationary | 0 km/h | Pause | N/A |

### Activity Recognition
- **iOS:** `CMMotionActivityManager` (uses M-series coprocessor, very low drain)
- **Android:** `ActivityRecognitionClient` (30s detection intervals)

State machine:
```
STATIONARY -> significant-location-change only
WALKING -> 5s interval, balanced accuracy
RUNNING -> 3s interval, balanced
CYCLING -> 2s, high accuracy
DRIVING -> 1s, high accuracy
```

---

## 2. Background Tracking Challenges

### iOS Background Location
- Continuous: `allowsBackgroundLocationUpdates = true`, blue indicator bar
- iOS terminates app if continuous GPS without movement detected
- **Significant Location Change:** ~500m cell tower granularity, very low battery, wakes from terminated state
- **Recommended:** Active session = continuous background. Passive mode = significant location change + 5-min GPS burst on movement.
- Budget: ~80 seconds CPU per 15-minute window for background apps

### Android Background Location
- Android 8+: Limited to few times/hour without foreground service
- Android 10+: `ACCESS_BACKGROUND_LOCATION` separate permission
- Android 12+: `foregroundServiceType="location"` mandatory
- **Only reliable approach:** Foreground service with persistent notification

### OEM-Specific Killing ("Don't Kill My App")
| OEM | Severity | Issue | Mitigation |
|---|---|---|---|
| Samsung | High | Adaptive Battery kills aggressively | Add to "Unmonitored apps" |
| Xiaomi/MIUI | Critical | AutoStart + battery saver kills foreground services | Enable AutoStart, disable battery optimization |
| Huawei/EMUI | Critical | PowerGenie kills all background | Add to "Protected Apps" |
| OnePlus | High | Aggressive RAM management | Disable "Deep optimization" |
| Stock Android | Low | Doze delays but foreground services work | Standard foreground service |

**30-40% of Xiaomi/Huawei users** will have tracking silently killed without setup instructions.

**Solution:** In-app setup wizard detecting `Build.MANUFACTURER`, showing OEM-specific instructions with intent to exact settings page.

### User Communication
Pre-permission "warm prompt" increases "Always" grant rate from ~40% to ~70%.

---

## 3. Map Rendering Performance

### Fog-of-War Rendering Options

**Tile-based fog (recommended):**
- ~15m x 15m grid cells. Each cell = explored or not.
- Render as tile overlay (explored = transparent, unexplored = fog).
- At zoom 16: ~650 cells per tile = ~82 bytes per tile.
- Extremely compact, integrates with map SDK tile overlay API.

**Vector-based with path buffering:**
- GPS traces as polylines, buffer by ~20m, union = "explored" polygon.
- Subtract from viewport = "fog" polygon.
- More complex but visually flexible.

**GPU shader-based:**
- Fragment shader computes distance to nearest explored segment.
- Very fast but platform-dependent, complex to implement.

### Performance Targets
| Metric | Target |
|---|---|
| Map frame rate | 60fps during pan/zoom |
| Fog overlay render | <8ms per frame |
| Tile generation | <50ms per tile |
| Fog data memory | <50MB city-scale |
| Initial map load | <500ms |

### Map SDK Recommendation
**MapLibre GL** (open-source Mapbox fork) with free tile sources. Zero marginal cost, full rendering control. Flutter: `maplibre_gl` package.

### Level of Detail
| Zoom | Show | Cell Size |
|---|---|---|
| 1-10 | Heatmap of explored regions | 10km+ |
| 11-13 | Explored neighborhoods | 500m-2km |
| 14-15 | Explored blocks | 50-200m |
| 16-18 | Individual streets | 10-30m |

---

## 4. Data Storage & Sync

### GPS Trace Storage
- 16 bytes/point raw (timestamp + lat + lon + accuracy + speed)
- At 5s intervals: 11.5 KB/hour raw
- With delta encoding + LZ4: ~4-6 KB/hour
- One month (2hr/day sessions): ~300-400 KB

### Storage Budget
| Component | Per Month | After 1 Year |
|---|---|---|
| GPS traces | 400 KB | 5 MB |
| Exploration grid | 20 KB | 200 KB |
| Map tile cache | 50-200 MB | 200 MB (LRU bounded) |
| **Total** | **50-200 MB** | **~200 MB** |

Map tile cache dominates. GPS and exploration data is negligible.

### Database Choice (Flutter)
- **drift** (SQLite wrapper) — type-safe queries, migrations, reactive streams. Best overall.
- **hive** — fast key-value, good for exploration grid bitfields.
- Recommendation: drift for GPS/metadata, hive for bitfield grid.

### Sync Strategy
**Exploration grid is a CRDT (Grow-Only Set):**
- Once explored, never unexplored. Merge = union. **No conflicts possible.**
- Delta sync: send newly explored cell IDs since last sync (~2-4 KB/day)
- GPS traces: batch upload completed sessions (compressed binary blob)
- Protocol Buffers or FlatBuffers as wire format

---

## 5. Network Efficiency

### Map Tile Caching
- Aggressive LRU cache (200MB default, configurable)
- Predictive pre-fetch: 2km radius at session start
- Offline packs for neighborhoods/cities
- Vector tiles (20-50KB each) vs raster (20-100KB). Vector wins.
- Cache for 30 days, refresh opportunistically.

### API Minimization
- Batch exploration updates every 5 minutes or on session end
- Conditional requests (ETag/If-None-Match)
- WebSocket for live features (single connection vs polling)

### Poor Connectivity
- Offline-first: full functionality without network
- SQLite-backed outbound queue
- Exponential backoff for failed syncs
- Don't attempt sync when no connectivity detected

---

## 6. Flutter vs React Native for This App

| Factor | Flutter | React Native |
|---|---|---|
| Background location | Good | Good |
| Map rendering | `maplibre_gl` (some rough edges) | `@maplibre/maplibre-react-native` (mature) |
| GPU access | Limited (Impeller handles it) | Native modules |
| Offline storage | drift + hive (excellent) | WatermelonDB (excellent) |
| Background execution | Platform channels | Native modules |
| Platform-specific code | 15-25% | 15-25% |

**Recommendation: Flutter** — Impeller rendering gives predictable frame rates, `CustomPainter` suits fog overlay, drift+hive combo is mature, Dart isolates handle GPS off main thread cleanly.

### The Background Geolocation Library
**flutter_background_geolocation** (Transistor Software, ~$300/app):
- Handles ALL platform-specific complexity
- Automatic activity recognition and interval adjustment
- Built-in Doze mode, OEM killing handling
- SQLite-backed location queue with batch upload
- **Saves 2-3 months of development**

Free alternative: `geolocator` + `flutter_background_service` (works but requires deep platform knowledge).

---

## 7. Testing Location Features

### GPS Simulation
- iOS Simulator: GPX file support
- Android Emulator: Extended controls + `adb emu geo fix`
- Create `LocationService` interface, swap `MockLocationService` for testing

### Automated Testing
| Layer | Tool | What |
|---|---|---|
| Unit | Standard | GPS compression, grid updates, distance calc |
| Widget | Flutter widget tests | Map overlay with mock data |
| Integration | Patrol | Full session with mock location |
| Performance | DevTools/Instruments | Frame rate, memory |
| Battery | Physical device only | Real drain measurement |
| Background | Physical device only | OEM killing not reproducible in emulator |

**Critical:** Test on physical Samsung, Xiaomi, Huawei devices. Emulators don't replicate OEM background killing.

### Standard Test Routes (GPX)
1. Urban grid walk (30 min, many turns)
2. Highway drive (high speed, interval adjustment)
3. Stationary (30 min, tracking should pause)
4. Tunnel/urban canyon (GPS dropout)
5. Activity transitions (walk -> bus -> walk)

---

## Key Performance Budgets

| Resource | Budget |
|---|---|
| Battery (active, screen off) | <8%/hr |
| Battery (background passive) | <1%/hr |
| Memory | <150MB |
| Frame rate | >55fps |
| Local storage | <250MB total |
| Network per sync | <50KB |
| App launch to map | <2s |

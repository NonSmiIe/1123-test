# Tech Stack Research: Cross-Platform Mobile Exploration App

## 1. Cross-Platform Frameworks

### React Native

**Pros for this use case:**
- Largest ecosystem of third-party packages. `react-native-maps` wraps native Google Maps / Apple Maps. Mapbox has an official `@rnmapbox/maps` library.
- Background location tracking is well-supported via `expo-location` or `react-native-background-geolocation` (mature, battle-tested library by Transistor Software — arguably the single best background location library across any framework).
- Hot reload makes iteration fast for UI work.
- Huge hiring pool and community if you ever expand the team.
- Expo has matured enormously — Expo SDK 52+ with EAS Build means you rarely need to touch native code for common use cases.

**Cons for this use case:**
- Custom map overlays (fog-of-war) require bridging into native map SDK layers. The JS bridge introduces latency for real-time rendering of complex custom layers. The new architecture (Fabric + TurboModules + JSI) improves this but does not eliminate it.
- Drawing thousands of polygons (explored vs. unexplored street segments) on a map in real-time will stress the bridge. You will likely need to drop into native code for the fog-of-war rendering.
- `react-native-maps` is community-maintained and historically has periods of stagnation.
- Debugging map-related native issues from the JS side can be painful.

**Map SDK availability:** Google Maps (good), Mapbox (official SDK, good), MapLibre (community bindings, less mature).

**Solo dev productivity:** HIGH. Fast iteration, huge Stack Overflow / community resource base, Expo smooths rough edges.

---

### Flutter

**Pros for this use case:**
- Skia/Impeller rendering engine means custom drawing is a first-class citizen. You can paint arbitrary graphics (fog-of-war overlays) using `CustomPainter` directly on the canvas with high performance.
- `flutter_map` (Leaflet-based, uses any tile source including MapLibre/OSM) gives you full control over tile rendering and custom layers without bridging to native.
- Alternatively, Mapbox has `mapbox_maps_flutter` (official plugin).
- The `CustomPainter` + tile-layer architecture is arguably the best fit for a fog-of-war effect of any framework, because you control pixel-level rendering without crossing a bridge.
- Dart is easy to learn. Single language for everything.
- Strong typing catches bugs early. Excellent tooling (DevTools, widget inspector).

**Cons for this use case:**
- Background location tracking: `flutter_background_geolocation` by Transistor Software exists (same vendor as RN) and works, but Flutter plugins for background services are slightly less mature than RN equivalents.
- `flutter_map` is powerful but community-maintained. The Mapbox plugin has historically lagged behind the native Mapbox SDKs.
- Platform channels for native features (background tracking edge cases, notification integration) require writing Swift/Kotlin — but this is true for all cross-platform frameworks.
- Smaller pool of Flutter developers compared to React/JS developers, though this matters less for a solo dev.

**Map SDK availability:** Google Maps (official plugin, decent), Mapbox (official plugin, good), `flutter_map` with any tile source (excellent flexibility), MapLibre (community plugin, maturing).

**Solo dev productivity:** HIGH. Arguably higher than RN for this specific use case because of the rendering control.

---

### Kotlin Multiplatform (KMP)

**Pros for this use case:**
- Shared business logic in Kotlin with native UI (Jetpack Compose on Android, SwiftUI on iOS). Best native performance possible.
- Full access to native map SDKs (Google Maps on Android, MapKit on iOS) without any bridging layer — ideal for performance-intensive custom overlays.
- Compose Multiplatform is maturing and could allow shared UI, but the iOS target is still in beta/alpha quality for production apps.

**Cons for this use case:**
- You are essentially maintaining two UI codebases (Compose + SwiftUI) unless you go all-in on Compose Multiplatform, which is risky for production.
- Significantly slower velocity for a solo developer — you must be proficient in both Kotlin and Swift ecosystems.
- Smaller ecosystem for multiplatform-specific packages.
- Map integration must be done per-platform (no shared map widget out of the box).
- The "share logic, native UI" model means the fog-of-war rendering code must be written twice.

**Solo dev productivity:** LOW to MEDIUM. Excellent for teams at companies like Netflix or Cash App. Overkill and slow for a solo dev building an MVP.

---

### .NET MAUI

**Pros:** C# is a productive language. Microsoft backing.

**Cons:** Smallest mobile community, weak map support, thin plugin ecosystem, known stability issues. Not a good fit for graphics-intensive custom map rendering.

**Solo dev productivity:** LOW for this use case.

---

### Framework Verdict

| Criterion | React Native | Flutter | KMP | MAUI |
|---|---|---|---|---|
| Custom map overlays | Medium (bridge) | **Excellent** (Canvas) | Excellent (native) | Poor |
| Background GPS | **Excellent** | Good | Excellent (native) | Poor |
| Offline map caching | Good | Good | Good | Poor |
| Solo dev velocity | High | **High** | Low | Low |
| Community/packages | **Largest** | Large | Medium | Small |
| Fog-of-war rendering | Medium | **Excellent** | Excellent (2x work) | Poor |

**Winner: Flutter** — The custom rendering engine is a decisive advantage for this specific app.

---

## 2. Map SDKs / Providers

### Mapbox (GL JS / Maps SDK)

- **Custom layers:** Excellent. Supports arbitrary GeoJSON layers, fill-extrusion, heatmaps, and custom WebGL shaders. You can create a fog-of-war by rendering a dark semi-transparent polygon and "cutting out" explored areas.
- **Street-level data:** Uses OpenStreetMap data. Individual street geometries accessible via Vector Tiles spec.
- **Offline:** Full offline map pack support (download regions). Well-documented.
- **Pricing:** Free up to 25,000 monthly active users. Then $5 per 1,000 MAU. Generous for a startup.
- **Styling:** Best-in-class. Mapbox Studio for fully custom map styles.
- **Flutter integration:** Official `mapbox_maps_flutter` plugin. Actively maintained.

### Google Maps Platform

- **Custom layers:** Moderate. Supports polygons, polylines, ground overlays. But no vector tile layer manipulation or shader-level access.
- **Street-level data:** Proprietary. Cannot easily query "give me all street geometries in this bounding box."
- **Offline:** Limited / not officially supported for custom offline caching.
- **Pricing:** $200/month free credit. $7 per 1,000 map loads after that. Gets expensive fast.
- **Assessment:** The lack of offline support and street geometry data is a **dealbreaker** for this app.

### MapLibre (GL Native / GL JS)

- **Custom layers:** Excellent — open-source fork of Mapbox GL. Same rendering capabilities.
- **Street-level data:** Uses OpenStreetMap vector tiles. Same data quality as Mapbox.
- **Offline:** Supported in MapLibre Native.
- **Pricing:** The library is **free** (BSD/MIT license). You pay only for tile hosting. Options: self-host ($5-20/month), Stadia Maps, Protomaps on Cloudflare R2 (~$0.50/month).
- **Assessment:** Best value proposition. Same capabilities as Mapbox but you control costs. More operational overhead.

### Map SDK Verdict

| Criterion | Mapbox | Google Maps | MapLibre |
|---|---|---|---|
| Fog-of-war overlay | **Excellent** | Poor | **Excellent** |
| Street geometry data | **Yes (OSM)** | No (proprietary) | **Yes (OSM)** |
| Offline caching | **Yes** | No (officially) | **Yes** |
| Pricing (startup) | Good (free to 25K MAU) | Expensive | **Best (near-free)** |
| Ease of integration | **Easiest** | Easy | Medium |

**Winner: Mapbox** for MVP. Migrate to MapLibre if costs become an issue (same API, same style spec).

---

## 3. Backend Options

### Firebase (Firestore + Cloud Functions + Auth)
- **Geospatial queries:** Poor. Firestore has no native geospatial indexing. This is a **serious limitation** for a map-based app.
- **Auth:** Excellent. Best out-of-box auth.
- **Cost:** Free tier generous. Can get expensive with high read volumes.

### Supabase (PostgreSQL + PostGIS + Auth + Realtime + Edge Functions)
- **Geospatial queries:** **Excellent.** PostGIS is the gold standard. Spatial indexes, bounding box queries, distance calculations — all native SQL.
- **Auth:** Excellent. Comparable to Firebase.
- **AI integration:** Good. `pgvector` extension built-in for embeddings.
- **Cost:** Free tier: 500MB database, 1GB storage, 50K MAU auth. Pro plan: $25/month.

### Custom Backend (Node.js / Python + PostgreSQL)
- Maximum flexibility, maximum work. Not ideal for solo dev MVP.

### Serverless (AWS Lambda / Vercel / Cloudflare Workers)
- Added complexity of piecing together services negates benefits for solo dev.

### Backend Verdict

**Winner: Supabase.** PostGIS is non-negotiable for a map-based app with geospatial queries.

---

## 4. Recommended Stack

| Layer | Choice | Justification |
|---|---|---|
| **Framework** | **Flutter** | Custom rendering engine decisive for fog-of-war overlays |
| **Map SDK** | **Mapbox** (MapLibre escape hatch) | Best styling, official Flutter plugin, generous free tier, offline support |
| **Backend** | **Supabase** | PostGIS for geospatial, built-in auth, real-time, pgvector |
| **AI** | **Supabase Edge Functions + Claude/OpenAI APIs + pgvector** | Edge Functions for AI orchestration, pgvector for embeddings |
| **State Management** | **Riverpod** | Most mature for Flutter |
| **Monetization** | **RevenueCat** | Handles both app stores, generous free tier |
| **Analytics** | **PostHog** | Free tier, Flutter SDK |
| **Push** | **Firebase Cloud Messaging** (just FCM) | Easiest cross-platform push |

### Cost to 10K MAU
Supabase Pro ($25/month) + Mapbox free tier + RevenueCat free tier = **under $50/month total**.

### Key Risks and Mitigations

| Risk | Mitigation |
|---|---|
| Mapbox Flutter plugin lags behind native SDK | Plugin is officially maintained by Mapbox. Can write platform channel if blocked. |
| Background location drains battery | Use Transistor Software's library. Offer "session only" as default. |
| Fog-of-war performance with thousands of segments | Pre-compute explored polygons server-side as simplified GeoJSON. Cache locally. |
| Supabase outage | Supabase is open-source and built on PostgreSQL. Can migrate to self-hosted. |

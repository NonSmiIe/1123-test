# Map Discovery App — Vision, Architecture & Plan

## Context

A solo developer wants to build a **gamified real-world exploration mobile app** where users discover their city/world through a fog-of-war mechanic. Streets they walk/drive/bike become revealed on a personal map. The app includes achievements, social features, community-driven landmarks, AI-powered discovery routes, and subscription monetization. This document synthesizes research from 12 parallel research agents covering every dimension of the project.

---

## 1. Core Concept & Value Proposition

**One-liner:** "Turn your city into a video game. Every street you walk reveals the map."

**What makes this different from competitors:**
- **Fog of World** — proved the concept but has zero social, zero gamification, dated UX
- **Wandrer.earth** — cycling/running only, web-first, no real-time fog, no discovery engine
- **Strava** — optimizes for fitness performance, not exploration/discovery
- **Google Maps Timeline** — passive log, zero motivation to explore new places

**This app's unique position:** The first product where *exploration is the objective function*. Everything — gamification, social, AI — answers: **"Where should I go that I've never been?"**

---

## 2. Recommended Tech Stack

| Layer | Choice | Why |
|---|---|---|
| **Framework** | **Flutter** | Custom rendering engine (Skia/Impeller) is decisive for fog-of-war overlays via `CustomPainter`. Single codebase, single language (Dart). |
| **Map SDK** | **Mapbox** (MapLibre as escape hatch) | Best styling, official Flutter plugin, managed tiles, 25K free MAU, offline support, OSM-based street data. Same API as MapLibre for future migration. |
| **Backend** | **Supabase** (PostgreSQL + PostGIS) | PostGIS is non-negotiable for geospatial queries. Built-in auth, real-time, pgvector for AI embeddings. $0-25/month. |
| **AI** | **Claude API** (Haiku for simple, Sonnet for complex) + **pgvector** | Edge Functions for orchestration. Route generation, city guide, content generation. |
| **State Mgmt** | **Riverpod** | Most mature Flutter state management. |
| **Subscriptions** | **RevenueCat** | Handles App Store + Play Store with single API. Free to $2.5K MTR. |
| **Location** | **flutter_background_geolocation** (Transistor Software, ~$300) | Battle-tested, handles all OEM background killing quirks. Worth every penny vs months of DIY. |
| **Local DB** | **drift** (SQLite) + bitfield files | Traces, sessions, metadata in SQLite. Exploration grid as compact bitfields. |
| **Analytics** | **PostHog** (free tier) | Flutter SDK, self-hostable. |
| **Push** | **Firebase Cloud Messaging** (just FCM, not full Firebase) | Easiest cross-platform push. |

**Cost to 10K MAU:** Supabase Pro ($25/mo) + Mapbox free tier + RevenueCat free tier = **under $50/month** until significant traction.

### Alternative: React Native + Expo
Valid if you prefer JS/TS. Expo's DX (cloud builds, OTA updates) is excellent for solo devs. The fog-of-war rendering is harder (JS bridge overhead) but solvable via Mapbox's `FillLayer`. Both stacks work — Flutter has the edge for this specific app's rendering needs.

---

## 3. System Architecture

```
Flutter App
├── Map Layer (Mapbox GL)
│   ├── Base map (custom dark/muted style)
│   ├── Fog-of-war layer (vector line overlay + dim mask)
│   ├── Explored streets (GeoJSON, highlighted)
│   └── User landmarks (community POIs)
├── Location Service (flutter_background_geolocation)
│   ├── Session tracking (foreground, high accuracy, 5s intervals)
│   └── Always-on (background, significant location change + burst GPS)
├── Local Storage
│   ├── drift/SQLite (traces, sessions, metadata)
│   ├── Bitfield files (exploration grid)
│   └── Mapbox offline tile packs
└── Sync Engine (offline-first, queue-based, CRDT merge)

Supabase Backend
├── PostgreSQL + PostGIS
│   ├── users, profiles, friendships
│   ├── street_segments (geometry, H3 index)
│   ├── user_explored_segments (user_id, segment_id, timestamp)
│   ├── landmarks (community POIs, reviews, photos)
│   ├── achievements, leaderboards (materialized views)
│   └── pgvector (AI embeddings)
├── Auth (email, Google, Apple Sign-In)
├── Realtime (friend activity, leaderboard updates)
├── Edge Functions
│   ├── AI routes (Claude API, orienteering algorithm)
│   ├── Map matching (Valhalla Meili integration)
│   └── Content generation
└── Storage (user photos, landmark images)
```

### Key Data Model

**Explored streets** = set of segment IDs per user (NOT raster bitmaps):
- `street_segments`: OSM-derived, intersection-to-intersection, stable geometry hash IDs
- `user_explored_segments`: (user_id, segment_id, first_explored_at, transport_mode)
- Exploration is **append-only** (a natural CRDT / G-Set — no conflicts possible)

**Fog-of-war rendering** (hybrid vector approach):
1. Dim the entire base map with semi-transparent overlay
2. Draw explored streets as bright/wide lines that "punch through" the fog
3. Use Mapbox `feature-state` API for per-segment explored/unexplored styling
4. Performance: Mapbox GL handles 50K+ line features at 60fps

---

## 4. Core Technical Challenges & Solutions

### 4.1 Map Matching (GPS traces -> street segments)
- **Solution:** Valhalla Meili (HMM-based, open source, self-hosted via Docker)
- **On-device:** Simple nearest-road snap for instant feedback
- **Server-side:** Full HMM matching on sync for accuracy (95-99%)
- **Pipeline:** GPS points -> drift rejection -> indoor filter -> Valhalla -> segment IDs -> update exploration state

### 4.2 Battery Optimization
- **Active session (screen off):** 5-8% per hour target, GPS every 5s at balanced accuracy
- **Always-on passive:** Significant location change API (~0.5-1%/hr), burst GPS on movement
- **Activity recognition:** Auto-adjust intervals (walk=5s, bike=2s, drive=1s, stationary=pause)
- **OEM killing:** In-app setup wizard detecting Samsung/Xiaomi/Huawei with specific battery optimization instructions

### 4.3 Offline-First
- GPS tracking is entirely on-device, no server dependency
- Exploration state is a G-Set CRDT — sync = union, zero conflicts
- Mapbox offline tile packs for cached map areas
- Sync queue (SQLite-backed) processes on connectivity return

### 4.4 Privacy (Critical)
- **Process GPS on-device into segment IDs, upload only segment IDs** (not raw coordinates)
- Server never sees real-time location
- Privacy zones auto-detected around home/work (200m minimum radius)
- Social sharing: friends see explored/unexplored streets but NEVER timestamps
- GDPR: right to deletion, data export, granular consent (foreground/background/social as separate)
- Age gate: 16+ (EU) / 13+ (US)

---

## 5. Gamification System

### Progression
- **XP:** 10 XP per 100m new street, bonuses for blocks/landmarks/streaks
- **Levels:** 1-50+ with rank titles (Newcomer -> Wanderer -> Pathfinder -> Legend)
- **Streak multiplier:** 1.1x per day, capped at 2.0x

### Achievements (40+ designed, 4 rarity tiers)
- **Exploration:** "First Steps" (100m), "Cartographer" (10% of city), "Terra Cognita" (50%)
- **Discovery:** "Parkgoer" (10 parks), "Bridge Builder" (10 bridges), "Top of the World" (highest point)
- **Streaks:** "Week Warrior" (7 days), "Seasonal Devotion" (90 days)
- **Social:** "Trailblazer" (first to reveal a street), "Tour Guide" (shared route used by 10 others)
- **Hidden/Secret:** "Full Circle" (2km loop), "Midnight Explorer" (exploring at midnight)
- **City-specific:** Dynamic per-city achievements based on landmarks/rivers/neighborhoods

### Specializations (unlocked at level 5)
- Urban Explorer, Nature Seeker, Night Owl, History Buff, Social Butterfly
- Each gives 1.25x XP bonus for matching activities + unique achievements + visual flair

### Challenges
- **Daily:** 3 micro-challenges refreshing at midnight (explore 500m, visit a park, etc.)
- **Weekly/Monthly:** Larger goals with bigger rewards
- **Seasonal events:** 4 per year (Spring Bloom Walk, Summer Longest Day, Autumn Heritage Hunt, Winter Light the Map)
- **Community:** City-wide cooperative goals ("Collectively reveal 500km this month")

### Retention Mechanics
- **Streaks** with streak freezes (earn 1 per 7-day streak, max 3 stockpiled)
- **Neighborhood completion %** (completionist psychology)
- **NO fog regrowth** — explored areas stay revealed forever. Instead, "Freshness Glow" makes recent areas brighter
- **Zen Mode** toggle that hides all gamification — just the pure fog map

---

## 6. AI Features

### Discovery Routes (Key Differentiator)
- **Algorithm:** Modified orienteering problem on street network graph
- **How:** Weighted Dijkstra where unexplored segments have 5x lower cost, quality-scored by POI density/safety/scenery
- **Input:** User location, desired duration, explored segments, preferences
- **Output:** Optimized loop route maximizing novel street coverage
- **Tools:** OSMnx for graph, PostGIS for spatial queries, OSRM/Valhalla for turn-by-turn

### AI City Guide
- RAG architecture: OSM data + Wikipedia + community content -> pgvector embeddings
- Claude API with tool-calling (get_unexplored_streets, generate_route, search_pois)
- Query routing: Haiku for simple ($0.001/query), Sonnet for complex ($0.02/query)

### Cost at Scale
- 10K DAU, 5 requests/day = ~$6,500/month total AI infra
- With aggressive caching: ~$3,000-4,000/month
- Per-user: ~$0.35-0.65/month

---

## 7. Monetization

### Subscription Tiers

| Feature | Free | Pro ($5.99/mo) | Premium ($9.99/mo) |
|---|---|---|---|
| Fog-of-war core | Yes | Yes | Yes |
| Basic stats & achievements | Yes | Yes | Yes |
| Social & leaderboards | Yes | Yes | Yes |
| Community landmarks | Yes | Yes | Yes |
| Detailed analytics/heatmaps | No | Yes | Yes |
| Offline maps | No | Yes | Yes |
| AI routes | 1/month | 3/month | Unlimited |
| Historical playback | No | Yes | Yes |
| Data export | No | Yes | Yes |
| Custom themes | No | No | Yes |
| Family sharing (up to 4) | No | No | Yes |

**Annual:** Pro $35.99/yr (50% off), Premium $59.99/yr

### Alternative Revenue (Year 2+)
- **Local business partnerships:** "Discover This Place" promoted POIs ($30-60/month per business)
- **Tourism board partnerships:** Official city route packs ($5K-25K per pack)
- **Sponsored challenges:** Brand-sponsored exploration events ($10K-50K per event)
- **Custom map prints:** Users order framed prints of their fog-of-war map ($30-80)

### Unit Economics
- Cost per free user: ~$0.06/month
- Cost per Pro user: ~$0.20/month
- Blended ARPU at 5% Pro + 2% Premium conversion: ~$0.50/MAU
- Break-even (solo dev): ~5,000-10,000 MAU

### What NEVER to Monetize
- Core fog-of-war reveal, basic stats, social features, community content
- No energy/stamina systems, no fog regrowth on downgrade, no pay-to-win leaderboards

---

## 8. Community & UGC

### Content Types
Viewpoints, hidden gems, historical markers, photo spots, street art, local tips, warnings, custom routes

### Moderation (4 layers)
1. Automated pre-publish (GPS sanity, profanity filter, NSFW photo detection, duplicate check)
2. Trust-based publishing (new users = pending review, established = auto-publish)
3. Community moderation (report/verify buttons, Trust Level 4+ can approve/reject)
4. Periodic audit (POIs with zero visits after 6 months get archived)

### Cold-Start Strategy
- Team creates 100+ high-quality POIs per launch city
- Import public domain geotagged data (Wikimedia, Wikipedia)
- "Pioneer" program: invite 50-100 local bloggers per city
- **Density over breadth:** 3 cities with 500 POIs each beats 50 cities with 10 each

---

## 9. Market & Competition

### Market Size
- Realistic penetration at maturity: 1-3M active users
- Revenue potential: $15-50M ARR
- Comparable: Strava ($1.5B valuation), AllTrails (~$150M acquisition)

### Target Audience (Primary)
1. **Urban Completionists** (25-40, tech-savvy, motivated by progress bars)
2. **Fitness Walkers** (30-55, walking for health, want motivation beyond step counts)

### Go-to-Market
- Build in public (Twitter/X, Reddit, indie hacker communities)
- Demo video of fog clearing in real-time (most important marketing asset)
- Product Hunt + Hacker News + Reddit launch
- Soft launch globally (no city-specific data needed for core features)

---

## 10. Development Roadmap

### Prototype (Week 1) — Validate Risks
- [ ] Fog-of-war rendering performance with 5K segments
- [ ] GPS accuracy test (raw vs. street-snapped)
- [ ] Battery drain measurement at different polling intervals

### v0.1 MVP (Weeks 2-5) — "Prove the Concept"
- [ ] Map with fog overlay (Mapbox + dim mask + explored lines)
- [ ] GPS tracking (foreground only)
- [ ] Real-time fog clearing as user walks
- [ ] Local persistence (drift/SQLite)
- [ ] Coverage stats ("X% of city explored")
- [ ] Minimal onboarding + location permission
- **Ship to App Store / Play Store**

### v0.2 (Weeks 6-10) — "Make It Sticky"
- [ ] Background tracking (Transistor Software library)
- [ ] Street snapping (Mapbox Map Matching API)
- [ ] Streaks + basic achievements (15 badges)
- [ ] Neighborhood boundaries with per-area %
- [ ] User accounts (Supabase Auth) + cloud sync

### v0.3 (Weeks 11-16) — "Social Layer"
- [ ] Friends system + friend leaderboards
- [ ] Community landmarks (POIs with photos)
- [ ] Shareable exploration card (Instagram-ready)
- [ ] Weekly leaderboards

### v0.5 (Weeks 17-24) — "AI-Powered"
- [ ] AI discovery routes ("Surprise Me")
- [ ] Smart suggestions ("85% done with neighborhood X")
- [ ] AI neighborhood descriptions
- [ ] Weekly AI exploration recap

### v1.0 (Weeks 25-32) — "Launch Ready"
- [ ] Onboarding polish (interactive tutorial)
- [ ] Monetization (RevenueCat, 3 tiers)
- [ ] Offline maps
- [ ] Accessibility (VoiceOver/TalkBack)
- [ ] Performance optimization + dark mode

**Total: ~8 months from start to polished v1.0. App in users' hands by week 5.**

---

## 11. Key Risks & Mitigations

| Risk | Severity | Mitigation |
|---|---|---|
| Retention cliff (users "complete" their area) | HIGH | Rotating challenges, seasonal events, social competition, travel use case |
| iOS/Android background location rejection | HIGH | Foreground-only as default, "Always" as opt-in, professional App Store justification |
| Battery drain complaints | HIGH | Transistor Software library, adaptive polling, clear battery estimates in-app |
| Map matching inaccuracy in urban canyons | MEDIUM | Conservative matching (prefer "miss" over "false positive"), manual street marking |
| OSM data quality in some regions | MEDIUM | Start in well-mapped regions, accept lower resolution elsewhere |
| Privacy breach with location data | HIGH | On-device processing, never upload raw GPS, privacy zones, GDPR-first architecture |
| Cold start for community content | MEDIUM | Team-seeded POIs, Pioneer program, density over breadth |

---

## 12. App Name Candidates

1. **Uncover** — captures the fog-of-war mechanic perfectly
2. **Drift** — evokes the psychogeographic *derive*, short & memorable
3. **Fogline** — directly references fog-of-war, unique, easy to trademark
4. **Pathless** — poetic, contrarian ("you're not following a path, you're making one")
5. **Cartigo** — "cartography" + "go", energetic

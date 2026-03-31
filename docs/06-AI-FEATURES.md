# AI Features & Route Algorithm Design

## 1. AI-Powered Discovery Routes

### Core Algorithm: Novelty-Maximizing Orienteering

The street network is a **weighted graph** where:
- **Nodes** = intersections
- **Edges** = street segments with attributes: `length_meters`, `road_type`, `safety_score`, `poi_density`, `user_explored` (boolean per user)

#### 3-Phase Pipeline

**Phase 1: Graph Preparation (precomputed per city)**
Use OSMnx to extract the walkable/drivable street network. Store in PostGIS. Each edge gets a static quality score:
```
static_score(edge) = w1 * poi_density + w2 * scenic_score + w3 * safety_score - w4 * elevation_penalty
```

**Phase 2: Per-User Edge Weighting (dynamic per request)**
```
discovery_weight(edge) = base_traversal_cost / (novelty_bonus * quality_score)
```
- `novelty_bonus` = 5.0 if unexplored, 1.0 if explored (tunable)
- This makes Dijkstra strongly prefer unexplored, high-quality edges

**Phase 3: Route Generation (Orienteering Problem heuristic)**
The user wants a loop of given duration — this is NP-hard, so use heuristics:

1. **Candidate target selection:** Find N densest clusters of unexplored edges within reachable distance
2. **Greedy expansion with modified Dijkstra:** Build tree of high-novelty paths toward best cluster
3. **Loop closure:** At ~50% budget, find return path (can use explored streets or alternate unexplored route)
4. **Local improvement:** 2-opt swaps to pick up nearby unexplored streets
5. **Turn-by-turn:** OSRM/Valhalla for final directions

### How This Differs From Strava
Strava optimizes for surface type, elevation, and popularity among athletes. Zero concept of per-user novelty. Our primary objective: `sum(novelty_bonus * quality_score)` for all edges.

### Practical Implementation
- **OSMnx** to load city graphs into NetworkX
- **PostGIS** for spatial queries
- **OSRM** (Docker) for turn-by-turn directions
- Route generation: 2-5 seconds per request, cache aggressively

### API Contract
```json
POST /api/v1/routes/discover
{
  "user_id": "uuid",
  "start_lat": 37.7749,
  "start_lng": -122.4194,
  "mode": "walk",
  "target_duration_minutes": 60,
  "preferences": {
    "loop": true,
    "safety_priority": "high",
    "poi_interest_tags": ["historic", "parks"]
  }
}
```

---

## 2. AI City Guide / Assistant

### Architecture: RAG + Tool-Calling Agent

**LLM:** Claude API (Sonnet for complex, Haiku for simple queries)

**RAG Pipeline:**
- Data sources: OSM data, Wikipedia/Wikidata, community content, public historical archives
- Vector store: **pgvector** (PostgreSQL extension, no separate vector DB needed at 10K scale)
- Embedding model: `text-embedding-3-small` ($0.02/1M tokens)
- Retrieval: Spatial filter (geographic area) -> semantic search (top-K) -> prompt with user context

**Agent Tools:**
- `get_user_exploration_stats(area)` — % explored, recent visits, streaks
- `get_unexplored_streets(area, limit)` — nearby unexplored streets
- `generate_discovery_route(params)` — triggers route algorithm
- `search_pois(query, location, radius)` — POI database search
- `get_street_history(street_name, city)` — historical RAG content
- `get_weather(location)` — context-aware suggestions

### Model Selection by Query Complexity

| Query Type | Model | Cost/Query |
|---|---|---|
| "What street am I on?" | No LLM (reverse geocode) | $0.00 |
| "What's nearby I haven't seen?" | Claude Haiku | ~$0.001 |
| "Plan a tour of [area]" | Claude Sonnet + tools | ~$0.01-0.03 |
| "History of this street" | Claude Haiku + RAG | ~$0.002 |
| Complex multi-turn chat | Claude Sonnet | ~$0.02/turn |

---

## 3. Smart Recommendations

### A. Completion Recommender
Pure algorithmic, no ML: When neighborhood crosses 70% explored, trigger "finisher route" suggestion.

### B. Collaborative Filtering
At 10K users, use item-based CF on neighborhoods. User-area matrix -> cosine similarity -> recommend unexplored areas similar to explored ones. Recompute nightly.

### C. Community Highlights
Score: `community_rating * recency_decay * proximity_bonus * tag_match_bonus`. No ML needed.

### Personalization Engine
Track which POI categories user visits/lingers at. Per-user feature vector: `{parks: 0.8, historic: 0.6, nightlife: 0.2}`. Feed into route scoring and recommendations.

---

## 4. Content Generation

### Street/Area Descriptions (batch, not real-time)
Claude Haiku with template. 500K segments x ~200 tokens = ~$25 total. Re-run quarterly.

### Auto-Generated Challenges
Template-based with AI fill-in for narrative text only. Logic is algorithmic.

### Year-in-Review Recaps
Batch job: query stats -> generate map visualizations -> Claude Sonnet for narrative. Cost for 10K users: ~$0.015 total.

### AI Moderation of UGC
- Text: Claude Haiku ($0.0005/review)
- Images: Cloud Vision SafeSearch
- Auto-approve if clean, auto-reject if clearly violating, flag for human review if uncertain

---

## 5. On-Device vs Cloud AI

### On-Device
| Feature | Technology |
|---|---|
| GPS-to-street snapping (basic) | Preloaded road graph |
| Transport mode detection | CoreML/TFLite (~2MB model) |
| "Nearby unexplored" list | Local spatial index |
| Offline fog rendering | Client-side tile rendering |
| Activity detection | OS-native APIs |

### Cloud
| Feature | Technology |
|---|---|
| Discovery route generation | Python + OSMnx + OSRM |
| AI City Guide chat | Claude API |
| Content generation | Claude API |
| Collaborative recommendations | PostgreSQL queries |
| High-accuracy map matching | Valhalla Meili |

### Cost Modeling (10K DAU, 5 AI requests/day)
```
Daily: 50,000 requests
- 60% simple (Haiku): $30/day
- 25% route gen (compute): $62.50/day
- 10% complex chat (Sonnet): $100/day
- 5% content gen: $5/day

Total: ~$197.50/day = ~$6,000/month
Server compute: ~$500/month
Total AI infra: ~$6,500/month

With 40-60% caching reduction: ~$3,000-4,000/month
Per-user: ~$0.35-0.65/month
```

---

## 6. Map Matching with ML

### Use Valhalla Meili (do NOT build from scratch)
HMM-based, production-proven, self-hostable. Input: `(lat, lng, timestamp)` array. Output: matched OSM edge IDs.

### ML Enhancement Layer

**Indoor/Outdoor Detection:** XGBoost on GPS accuracy, accelerometer variance, barometric pressure. Pause street crediting when indoors.

**Transport Mode Detection:** Random Forest/LSTM on speed distribution, acceleration, stop frequency. Walk vs bike vs drive vs transit.

**GPS Drift Rejection:** Rules-based — speed >150km/h between points = reject, stationary drift >30m = reject.

### Data Model
```sql
user_explored_edges (
  user_id UUID,
  osm_edge_id BIGINT,
  first_explored_at TIMESTAMPTZ,
  transport_mode VARCHAR(10),
  exploration_count INT DEFAULT 1,
  PRIMARY KEY (user_id, osm_edge_id)
);

city_edges (
  osm_edge_id BIGINT PRIMARY KEY,
  geometry GEOMETRY(LineString, 4326),
  length_meters FLOAT,
  road_type VARCHAR(50),
  road_name VARCHAR(255),
  neighborhood_id INT
);
CREATE INDEX idx_city_edges_geom ON city_edges USING GIST(geometry);
```

---

## 7. Future AI Features

### AR Landmark Identification (6-12 months)
Practical shortcut: GPS + compass bearing + known POI database instead of image recognition.

### Predictive Exploration (3-6 months)
Time-series analysis on exploration sessions. Push at optimal times: "Saturday 9am, perfect for Noe Valley."

### Social AI: Buddy Matching (6+ months)
Cosine similarity on user feature vectors (geographic overlap, pace, hours, transport mode).

### City Personality Profiling
K-means clustering: The Completionist, The Wanderer, The Commuter, The Tourist, The Night Owl. Claude Haiku generates personality descriptions.

---

## Implementation Sequencing

| Phase | Weeks | Features |
|---|---|---|
| Foundation | 1-4 | PostGIS + OSM graph, GPS collection, Valhalla map matching, exploration tracking |
| Core AI | 5-8 | Route algorithm, "nearby unexplored" queries, neighborhood completion, mode detection |
| AI Assistant | 9-12 | RAG pipeline, Claude integration, city guide chat, batch street descriptions |
| Polish | 13-16 | Caching (Redis), collaborative filtering, auto challenges, cost optimization |

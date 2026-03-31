# Community & User-Generated Content Platform Design

## 1. UGC Content Types

### POI Types
- **Viewpoint** — scenic spots, photo opportunities
- **HiddenGem** — places only locals know
- **HistoricalMarker** — user-contributed local history
- **Warning** — unsafe areas, construction, closures
- **PhotoSpot** — best angle for photos
- **LocalTip** — best time to visit, free parking, etc.
- **StreetArt** — murals, installations
- **CustomRoute** — shared walks/routes (ordered waypoints)

### POI Metadata
- Title (max 120 chars), Description (max 2000 chars)
- Latitude/Longitude, Altitude (optional)
- Category, Tags, Photos (S3 keys)
- Status (Pending, Active, Flagged, Removed, Archived)
- VerificationCount, SeasonalInfo, BestTimeToVisit
- AccessibilityNotes, Locale, Version

---

## 2. Content Quality & Moderation (4 Layers)

### Layer 1: Automated Pre-Publish
- GPS coordinate sanity (not in ocean, not at 0,0)
- Text profanity filter (keyword + ML classifier)
- Photo NSFW detection (Azure AI / AWS Rekognition)
- Duplicate detection (within 10m + similar title via Levenshtein distance)
- Rate limiting: max 10 POI submissions per user per day

### Layer 2: Trust-Based Publishing
- Trust Level 0-1 (new users): POIs go to Pending
- Trust Level 2+ (established): POIs publish immediately

### Layer 3: Community Moderation
- "Report" button with categories: Doesn't exist, Inappropriate, Spam, Dangerous, Duplicate
- 3 reports = Flagged status
- "Verify" button: must be within 100m GPS radius
- Trust Level 4+ (moderators) can approve/reject

### Layer 4: Periodic Audit
- Zero visits/verifications after 6 months = Archived
- Seasonal POIs resurface based on SeasonalInfo

### Trust Level System
| Level | Name | Requirements | Privileges |
|---|---|---|---|
| 0 | New Explorer | Just registered | Submit POIs (pending), comment, vote |
| 1 | Contributor | 3+ verified POIs, 7+ days | Submit POIs (pending), upload photos |
| 2 | Trusted | 10+ verified, 50+ upvotes, 0 reports | Auto-publish, edit others' POIs |
| 3 | Local Expert | 50+ verified in area, 200+ upvotes | Can verify, regional badge |
| 4 | Moderator | Invited by staff | Approve/reject, ban spammers |

---

## 3. Incentive Design

### XP Rewards
| Action | XP |
|---|---|
| Submit approved POI | 50 |
| POI gets 5 verifications | 100 bonus |
| First discoverer (no nearby duplicates) | 75 bonus |
| Upload photo | 10 |
| Write review | 20 |
| Review marked helpful by 5+ users | 30 bonus |
| Verify someone else's POI | 15 |
| Valid report | 10 |

### Anti-Gaming Measures
- XP only for approved POIs
- Diminishing returns: 5+ POIs in 100m radius = zero XP after 3rd
- Verification requires GPS proximity (100m)
- 20 verifications/day max
- Sock puppet detection (device fingerprint, IP, behavior)
- >30% rejection rate = throttled submissions

### "First Discoverer" Recognition
Permanent "Discovered by [username]" on the POI. **Single most powerful motivator.**

### Contributor Badges
"First Footprint," "Local Legend" (50 POIs in one city), "History Buff" (10 historical markers), "Trailblazer" (5 shared routes), "Eagle Eye" (10 photo spots), "Guardian" (10 valid reports)

---

## 4. Community Features

### Comments
- Threaded (single depth), max 500 chars
- "Was this helpful?" upvote only (no downvotes to avoid negativity)

### Reviews (Independent of Google)
**Structured format:**
- Overall rating (1-5 stars)
- Category ratings by POI type (Viewpoint: scenic beauty, accessibility, crowd level)
- Freeform text (200-1000 chars, minimum enforced)
- Visit date (required), photos (up to 3)
- GPS-verified (reviewer must be within 200m or recently visited)

**What makes this different from Google Reviews:**
- Structured for explorers, not consumers
- Temporal relevance (reviews tagged with visit date, stale reviews decay)
- Verified visits (GPS verification)
- No business incentive to manipulate
- Explorer context (difficulty, best time, what to bring)

### Seasonal/Temporal Data
- `SeasonalEvents` per POI (month + description)
- "Temporarily closed" / "under construction" markers
- Time-based recommendations in search results

### Language/Translation
- Store original locale
- Community translations (`PoiTranslation` table)
- Machine translation fallback (DeepL/Google), marked as "auto-translated"
- Users can "improve translation"

---

## 5. Legal Considerations

### Content Ownership
- Users retain copyright, grant platform non-exclusive license
- Users can delete content, removing it from platform
- DMCA takedown process for photos (designated agent, report flow, counter-notification)

### Liability
- Disclaimer: "User content not verified for safety. Use at own risk."
- Extra disclaimer for Warning/Advisory POIs
- Never present UGC as authoritative safety information

### Open-Sourcing Data
- Optional per-submission: "I agree this data may be contributed to OSM under ODbL"
- Photos need separate CC-BY-SA licensing
- Make it an opt-in checkbox, not blanket ToS

---

## 6. Anti-Manipulation
- No anonymous reviews (verified account required)
- GPS verification (within 200m or recently visited)
- Rate limit: 10 reviews/day
- ML anomaly detection (geographically impossible sequences)
- Review age decay: >2 years shown with "may be outdated" label

---

## 7. Data Model

```sql
PointOfInterest (
  id UUID PK, guid UUID, poi_type ENUM, title TEXT, description TEXT,
  latitude DOUBLE, longitude DOUBLE, address TEXT,
  created_by_user_id UUID, status ENUM, verification_count INT,
  seasonal_info TEXT, tags TEXT[], locale TEXT, version INT,
  created_at TIMESTAMPTZ, updated_at TIMESTAMPTZ
)

PoiPhoto (id, poi_id, user_id, image_url, thumbnail_url, caption, moderation_status)
PoiTranslation (id, poi_id, locale, title, description, translated_by_user_id)
PoiRevision (id, poi_id, user_id, fields_changed, created_at)  -- edit history
Review (id, poi_id, user_id, overall_rating, category_ratings JSON, text, visit_date, helpful_count)
Comment (id, poi_id, user_id, parent_comment_id, text)
PoiVerification (id, poi_id, user_id, latitude, longitude, verified_at)
PoiReport (id, poi_id, reported_by, category, description, status, resolved_by)
Vote (id, target_type, target_id, user_id, value, created_at)
```

Geospatial: PostGIS `geography(Point, 4326)` with GIST spatial index.

---

## 8. Cold-Start Strategy (The Hardest Problem)

### The Flywheel
```
Users explore → discover UGC → enjoy it → add their own
→ more content attracts more users → more users = more content
```

### Bootstrapping

**Phase 0: Pre-launch (months -3 to 0)**
- Team creates 100+ POIs each in 3 launch cities
- Focus on content NOT on Google Maps (differentiation)
- Import public domain geotagged data (Wikimedia, Wikipedia)
- Partner with 2-3 local walking tour companies

**Phase 1: Closed beta (months 0-2)**
- 500 users/city, skewed toward photographers and urban explorers
- Each invite includes "Add 5 hidden gems to unlock full app"
- Personal outreach to r/urbanexploration, r/photography
- Fast manual review to maintain quality

**Phase 2: Open beta (months 2-6)**
- "City Challenge" events: "Map every mural in [City]"
- Cross-posting: POI discovery cards to Instagram Stories
- SEO: public web pages per POI (indexable by Google)

**Phase 3: Growth (months 6+)**
- API for third-party apps
- "Import from Google Maps Saved Places"
- "City Ambassador" program with featured profiles

**Critical insight:** Don't launch globally. Pick 3 cities, go deep. 500 high-quality POIs in one city beats 50 cities with 10 POIs each. **Density > breadth.**

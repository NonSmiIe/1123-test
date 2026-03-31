# MVP Scope & Development Roadmap

## 1. MVP Definition (v0.1 — "Prove the Concept")

### The One "Wow Moment"
Open the app, walk 15 minutes, come back and see the fog cleared along every street. See "I revealed 3% of my city." That single moment is the hook.

### Absolute Minimum Feature Set
| Feature | Effort |
|---|---|
| Map with fog overlay | 1 week |
| GPS tracking (foreground) | 3-4 days |
| Fog clearing in real time | 1 week |
| Local persistence (SQLite) | 2-3 days |
| Coverage stats ("X% explored") | 2 days |
| Minimal onboarding | 1-2 days |
| **Total** | **4-5 weeks** |

### What to Cut from v0.1
- Background tracking (foreground-only is fine)
- Street snapping (use raw GPS with buffer)
- User accounts (local-only data)
- Achievements, social, AI, leaderboards, monetization, offline maps — ALL zero

### v0.1 Fog Rendering Approach
Do NOT attempt per-pixel fog. Instead: divide into ~50m tile grid, mark as explored when GPS passes through, render unexplored as dark filled polygons. Alternative: inverted polygon with explored paths as holes.

---

## 2. v0.2 — "Make It Sticky" (Weeks 6-10)

| Feature | Effort | Impact |
|---|---|---|
| Background tracking | 1 week | Critical for retention |
| Street snapping (Mapbox API) | 3-4 days | Makes map look clean |
| Daily/weekly streaks | 2 days | Proven retention |
| Basic achievements (15 badges) | 3-4 days | Gives users goals |
| Neighborhood boundaries + per-area % | 3-4 days | Micro-goals |
| History view | 2 days | Review and reminisce |
| User accounts (Supabase) + cloud sync | 3-4 days | Protects data |

### Feedback to Collect
- Battery drain reports (most critical)
- GPS accuracy complaints
- "What would make you open this daily?" (open-ended)
- Session frequency and duration via PostHog/Mixpanel

---

## 3. v0.3 — "Social Layer" (Weeks 11-16)

| Feature | Effort |
|---|---|
| Friends system | 1 week |
| Friend comparison ("you vs friend") | 2-3 days |
| Weekly leaderboards | 3-4 days |
| Community landmarks (POIs + photos) | 1 week |
| Landmark voting | 2 days |
| Shareable exploration card | 3-4 days |
| Heat map view | 3-4 days |

---

## 4. v0.5 — "AI-Powered" (Weeks 17-24)

| Feature | Effort |
|---|---|
| Discovery routes ("maximize new streets") | 1.5 weeks |
| Smart suggestions ("85% done with X") | 1 week |
| POI integration (OSM/Foursquare) | 1 week |
| Route theming (scenic, quiet, parks) | 1 week |
| AI neighborhood descriptions | 3-4 days |
| Weekly AI exploration summary | 3-4 days |

### Route Generation Approach
Use Mapbox Directions API + scoring layer. Score candidate routes by % unexplored streets. Start with greedy heuristics, add ML only if needed.

---

## 5. v1.0 — "Launch Ready" (Weeks 25-32)

| Area | Requirements |
|---|---|
| Polish | Smooth animations, error handling, dark mode |
| Onboarding | Interactive tutorial (walk outside during setup) |
| Performance | <2s launch, 60fps map, <5% battery/hr |
| Reliability | >99.5% crash-free rate |
| Monetization | Free/Pro/Premium via RevenueCat |
| Offline | Core tracking works offline |
| Accessibility | VoiceOver/TalkBack, dynamic type |
| Privacy | Clear policy, encrypted data, export/delete |

---

## 6. Priority Matrix (Impact vs Effort)

### High Impact, Low Effort (DO FIRST)
1. Fog-of-war overlay (10/10 impact, medium effort)
2. Coverage percentage (9/10, low)
3. Daily streaks (8/10, low)
4. Shareable stats card (8/10, low)
5. Basic achievements (7/10, low)
6. Neighborhood boundaries (8/10, medium)

### High Impact, High Effort (PLAN CAREFULLY)
7. Background tracking (9/10, high)
8. Street snapping (7/10, medium)
9. AI discovery routes (8/10, high)
10. Community landmarks (7/10, high)

### Lower Impact (DEFER)
13-20. Heat maps, route theming, AI descriptions, dark mode, multi-language, data export, Apple Watch

---

## 7. Technical Risks to Prototype (Week 1)

### Risk 1: Fog Rendering Performance (2 days)
Generate 5K random segments, render as polygon holes on Mapbox map. Test 60fps on mid-range Android. Fallback: tile-grid approach.

### Risk 2: GPS-to-Street Accuracy (1 day)
Walk 1km recording raw GPS. Visualize raw vs. street. Test Mapbox Map Matching API. If 15-20m buffer looks good enough, skip matching for v0.1.

### Risk 3: Background Battery Drain (2 days)
Test flutter_background_geolocation with 3 configs: high/5s, balanced/15s, low/50m filter. Target <5%/hr.

### Risk 4: App Store Approval
Not a prototype — just awareness. "While Using" permission is fine for v0.1.

---

## 8. Testing Strategy

### Location Testing
- Simulated GPS (Xcode/Android Studio): basic path recording
- GPX file replay: consistent regression tests
- Real walks: true GPS accuracy, battery
- Record 5-10 real traces as GPX regression tests

### Beta Phases
1. **Alpha (just you):** Weeks 1-5, dogfood daily
2. **Friends & family (10-20):** TestFlight + Play Internal, 2 weeks, battery/crash focus
3. **Public beta (100-500):** TestFlight public + Play Open, 2-4 weeks, retention metrics

### Tools
- Crashlytics or Sentry (crash reporting)
- EAS Update (push fixes without store review)
- Google Form for feedback

---

## 9. Launch Strategy

### Launch Globally from Day One
App works anywhere with streets and GPS. No city-specific data needed. Single-city launch limits audience for no benefit.

### Pre-Launch (2-4 weeks before)
1. Landing page with email capture
2. Reddit posts: r/running, r/bicycling, r/walking, r/quantifiedself, r/sideproject
3. **30-60 second demo video** (fog clearing in real-time = most important marketing asset)
4. Twitter/X thread with screenshots

### Launch Day
1. Product Hunt (Tuesday or Wednesday)
2. Hacker News Show HN
3. Reddit: r/androidapps, r/iphone, niche subreddits
4. Indie Hackers build story

### "Ready Enough" Criteria
- Fog clears reliably
- No crashes on common devices
- Battery <8%/hr active use
- Coverage % works correctly
- Looks decent (not perfect)

**Do NOT wait for:** background tracking, achievements, social, AI, perfect animations. Ship and iterate.

---

## 10. Solo Dev Survival Guide

### Use Off-the-Shelf
| Need | Solution |
|---|---|
| Maps | Mapbox (50K free loads/month) |
| Auth | Supabase Auth |
| Database | Supabase (Postgres) |
| Background location | flutter_background_geolocation (~$300, worth it) |
| Street matching | Mapbox Map Matching API (100K free/month) |
| Routing | Mapbox Directions or OSRM |
| Push | Firebase Cloud Messaging |
| Analytics | PostHog free tier |
| Crashes | Sentry free tier |

### Where NOT to Build Custom
- Map renderer, routing engine, auth system, background location, push notifications, admin panel

### Avoiding Scope Creep
1. Write v0.1 feature list. Tape to monitor.
2. Two-week sprints. "Could I ship what I have?" If yes, consider it.
3. "Will this matter with zero users?" Most features are meaningless without a user base.

### Burnout Prevention
1. Hard ship date for v0.1: 5 weeks, non-negotiable
2. 3-4 hour focused blocks, not 12-hour grinds
3. Weekends off
4. Celebrate milestones (first fog clear, first beta tester, first stranger download)
5. Talk to users, not just code. Share progress publicly.
6. Accept "good enough."

---

## Overall Timeline

| Version | Weeks | Milestone |
|---|---|---|
| Prototype/validation | 1 | Fog + GPS + battery tested |
| v0.1 MVP | 2-5 | Ship to stores |
| v0.2 Retention | 6-10 | Background tracking, achievements, accounts |
| v0.3 Social | 11-16 | Friends, leaderboards, landmarks |
| v0.5 AI | 17-24 | Discovery routes, smart suggestions |
| v1.0 Polish | 25-32 | Monetization, offline, accessibility |

**~8 months to polished v1.0. App in users' hands by week 5.**

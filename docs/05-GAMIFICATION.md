# Gamification & UX Design System

## 1. Achievement System

### Rarity Tiers

| Tier | Color | Expected Unlock Rate | Badge Style |
|---|---|---|---|
| **Common** | Bronze / warm gray | >50% of active users | Simple circle badge |
| **Rare** | Silver / cool blue | 10-30% | Circle with subtle shimmer |
| **Epic** | Purple / gold gradient | 2-10% | Animated border, particle effect |
| **Legendary** | Prismatic / shifting hues | <2% | Full animated emblem |

### 40 Achievements by Category

#### A. Exploration (Map Coverage)
1. **First Steps** — Clear 100m of street (Common)
2. **Block Party** — Fully reveal one city block (Common)
3. **One Percent** — Reveal 1% of your city (Rare)
4. **Cartographer** — Reveal 10% of your city (Epic)
5. **Terra Cognita** — Reveal 50% of your city (Legendary)
6. **Bridge Builder** — Cross 10 distinct bridges (Rare)
7. **Dead End Detective** — Visit 25 cul-de-sacs (Rare)
8. **Alley Cat** — Reveal 15 alleys or narrow lanes (Rare)
9. **Altitude Adjustment** — 500m cumulative elevation gain (Epic)
10. **Border Hopper** — Explore in 3 different municipalities (Rare)

#### B. Discovery (POI Types)
11. **Parkgoer** — Visit 10 public parks (Common)
12. **Culture Vulture** — Visit 5 museums or galleries (Rare)
13. **Hydrophile** — Explore along 5 bodies of water (Rare)
14. **Sacred Ground** — Visit 10 places of worship (Rare)
15. **Page Turner** — Visit 5 libraries (Rare)
16. **Market Research** — Visit 10 open-air markets (Epic)
17. **Top of the World** — Visit highest accessible point in city (Epic)
18. **Graveyard Shift** — Visit 3 cemeteries (Rare)

#### C. Streak & Consistency
19. **Warm Up** — 3 consecutive days (Common)
20. **Week Warrior** — 7 consecutive days (Common)
21. **Monthly Pass** — 30 consecutive days (Epic)
22. **Seasonal Devotion** — 90 consecutive days (Legendary)
23. **Early Bird** — Explore before 7 AM on 10 days (Rare)
24. **Night Owl** — Explore after 10 PM on 10 days (Rare)

#### D. Social
25. **First Contact** — Add your first friend (Common)
26. **Squad Goals** — Explore with 3+ friends within 200m (Rare)
27. **Trailblazer** — First user to reveal a specific street (Epic)
28. **Tour Guide** — Shared route used by 10 others (Epic)
29. **Guild Founder** — Create an exploration guild (Rare)

#### E. Seasonal & Limited-Time
30. **Winter Walker** — 20km during Dec-Feb (Rare)
31. **Solstice Stroller** — Explore on both solstices in same year (Epic)
32. **New Year, New Streets** — New street on January 1st (Rare)
33. **Spooky Season** — 5 eerie landmarks during October event (Rare)

#### F. Hidden / Secret
34. **Full Circle** — Walk a closed loop of 2+ km (Rare)
35. **Palindrome Path** — Same route forward and backward same day (Rare)
36. **The Long Way Home** — 5x straight-line distance between start/end (Epic)
37. **Midnight Explorer** — Actively exploring at exactly 00:00 (Rare)
38. **Rain or Shine** — Explore during rain/snow (weather API) (Rare)
39. **Off the Beaten Path** — Reveal a street <5 other users have (Epic)
40. **Easter Egg** — Tap fog 50 times without moving (Common, hidden)

#### G. City-Specific (dynamically generated)
- **[City] Native**: Reveal 25% of city
- **Landmark Collector: [City]**: Visit all designated landmarks
- **[Neighborhood] Regular**: Reveal 80% of neighborhood
- **River Runner**: Walk full accessible river length

---

## 2. Progression System

### XP Sources
| Action | XP |
|---|---|
| Reveal 100m new street | 10 |
| Reveal full city block | 50 bonus |
| Visit landmark for first time | 30 |
| Complete daily challenge | 75 |
| Complete weekly challenge | 300 |
| Unlock achievement | 50-500 (by rarity) |
| Explore on streak day | Multiplier (1.1x/day, cap 2.0x) |
| New neighborhood first time | 100 |
| New city | 200 |

### Level Curve
Formula: `XP_for_level(n) = 100 * n^1.5`
- Level 5: ~1,500 cumulative XP
- Level 10: ~8,000
- Level 20: ~40,000
- Level 50 (soft cap): ~500,000

### Explorer Ranks
| Levels | Title |
|---|---|
| 1-4 | Newcomer |
| 5-9 | Wanderer |
| 10-14 | Scout |
| 15-19 | Pathfinder |
| 20-24 | Trailblazer |
| 25-29 | Voyager |
| 30-34 | Expedition Leader |
| 35-39 | Cartographer |
| 40-44 | World Walker |
| 45-49 | Grandmaster Explorer |
| 50+ | Legend |

### Level Unlocks
- Level 2: Custom map pin color
- Level 5: First specialization slot
- Level 8: Custom fog color
- Level 15: Animated fog reveal style
- Level 20: Profile frame (silver), create custom routes
- Level 30: Profile frame (gold), create a guild
- Level 50: Legendary frame, custom title text

---

## 3. Specializations (Skill Trees)

Unlocked at level 5. Each gives 1.25x XP bonus + unique achievements + visual flair:

- **Urban Explorer** — Bonus in dense urban areas. "Concrete Jungle," "Skyline Seeker." Sharp geometric fog clear.
- **Nature Seeker** — Bonus in parks/trails/waterfronts. "Forest Bather." Organic leaf-like fog dissolve.
- **Night Owl** — Bonus 8PM-5AM. "Moonlit Mile." Bioluminescent glow at night.
- **History Buff** — Bonus at historical sites. "Time Traveler." Sepia overlay near history.
- **Social Butterfly** — Bonus exploring with friends. "Party of Five." Sparkle on shared reveals.

---

## 4. Challenge System

### Daily Challenges (3 per day, midnight refresh, 1 free reroll)
- "Explore 500m of new streets"
- "Visit a park you haven't been to"
- "Walk a route that forms a loop"
- "Explore a street starting with letter [X]"
- All 3 = Daily Bonus Chest (100 XP + random cosmetic)

### Weekly (2 per week, Monday reset)
- "Explore 5km new streets this week"
- "Visit 3 new neighborhoods"
- Reward: 300 XP + rare cosmetic chance

### Monthly (1 per month)
- "Reveal 20km of new streets"
- Reward: 750 XP, exclusive monthly badge, profile flair

### Community Challenges (city-wide cooperative)
- "Collectively reveal 500km in [City] this month"
- All participants who contributed get City Champion badge

### Seasonal Events (4 per year)
- **Spring "Bloom Walk"** — Botanical gardens, flower-petal fog animation
- **Summer "Longest Day"** — Solstice week, golden sun profile frame
- **Autumn "Heritage Hunt"** — Historical sites, autumn-leaf fog dissolve
- **Winter "Light the Map"** — Dark theme, explored areas glow like holiday lights

---

## 5. Social Competition

### Leaderboards
- **Scopes:** Friends (default), Neighborhood, City, Global, Seasonal Event
- **Default view:** Friends, not Global (competing with friends motivates; global demoralizes)
- **Reset:** Weekly for most, never for all-time percentage

### Guilds (up to 25 users)
- Shared fog map (union of all members' exploration)
- Guild leaderboard, guild challenges
- "Home neighborhood" claim with guild banner visible to all

### Head-to-Head Challenges
- "Who can explore more new km this weekend?"
- Winner gets XP bonus + "Victory" badge
- Loser gets consolation "Good Sport" bonus (never punish losing)

### Territory Mechanics
- City divided into zones. User with highest % = their color tints the zone.
- Purely cosmetic and prestige-based.
- "Neighborhood Crown" icon on leaderboard.

---

## 6. Retention Mechanics

### Streaks
- Minimum: 200m new fog cleared per day (prevents gaming)
- Streak freezes: earn 1 per 7-day streak, max stockpile 3
- Streak multiplier: 1.1x/day, capped at 2.0x

### Fog Regrowth: NO
- **Core explored areas never re-fog.** Taking away progress creates resentment.
- Instead: **"Freshness Glow"** — recent areas (30 days) are brighter/more vibrant. Areas not revisited in 60+ days become slightly muted (NOT fogged).

### Push Notifications (respectful)
- Hard cap: 1/day, 5/week
- Never: shame messaging, night hours, false urgency
- Allowed: streak reminder at 8PM, friend achievements, challenge expiry, community milestones

---

## 7. Anti-Patterns to Avoid

### Safety
- Never place objectives in unsafe areas
- "Look up, not down" messaging — app works in background
- Only public streets/paths count
- Suppress streak reminders during severe weather, auto-activate freeze

### Psychological Manipulation to Avoid
- No harsh punishment for missed days
- No pay-to-win leaderboards
- No dark-pattern notification opt-ins
- No social shame ("your friends are ahead" framing)
- No loot box randomness for important items
- No artificial scarcity/permanent FOMO

### Zen Mode
Toggle that hides ALL gamification UI. Just the fog map and the joy of revealing it.

---

## 8. Onboarding (First 5 Minutes)

**0:00-1:00 — The Hook:**
Full-screen city covered in fog. "Your city is hidden. Go find it." Zoom to user's GPS. 50m circle clears. First "reveal."

**1:00-2:00 — First Achievement:**
"Walk to the end of this street." Fog peels back. "First Steps" achievement pops with celebration.

**2:00-3:30 — Account (Minimal):**
"Let's save your progress." Apple/Google sign-in. Optional personality quiz for starting specialization.

**3:30-5:00 — The World Opens:**
Zoom out to neighborhood. "You've revealed 0.02% of [City]." First 3 daily challenges appear. No tutorial overlays — the map IS the tutorial.

---

## 9. Visual Design

### Fog Appearance
- Soft layered mist, cool blue-gray (#3B4A5A), subtle slow drift animation
- Soft gradient at edges (30-50m), not hard lines
- Gentle 8-10 second "breathing" pulsation — felt more than seen
- Night: deeper navy. Seasonal: warm amber (autumn), soft white (winter)

### The Reveal Animation (most important animation)
- Fog particles scatter outward and fade, like morning mist burning off
- Brief "golden hour" warmth fades to normal in 2 seconds
- Soft ambient chime (almost subliminal), ascending tone for long streets
- ASMR-like feedback loop

### Map Themes
- **"Dawn" (default):** Warm white streets, sage green parks, calm blue water, gold explored path
- **"Midnight":** Dark mode, neon blue explored paths
- **"Treasure Map":** Parchment, sepia, ink-drawn style
- **"Blueprint":** White lines on blue, technical feel
- **"Satellite":** Real satellite imagery for revealed areas
- **"Neon":** Cyberpunk, bright on black, digital glitch fog

### Sound Design
Calm, not frenetic. Think Monument Valley, not Candy Crush. Gentle tones and atmospheric audio only.

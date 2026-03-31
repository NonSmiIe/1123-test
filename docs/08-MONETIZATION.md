# Monetization Deep Dive

## 1. Subscription Model Design

### What Should Be FREE Forever
- Core fog-of-war reveal mechanic (this IS the product)
- Basic exploration stats
- Achievement system (core badges)
- Social features: friends, basic leaderboards, sharing
- Community landmarks (viewing and discovering)
- GPS tracking during walks/runs

**Principle:** If removing it would make a user stop telling friends about the app, keep it free.

### Tier Structure

| Feature | Free | Pro ($5.99/mo) | Premium ($9.99/mo) |
|---|---|---|---|
| Fog-of-war core | Yes | Yes | Yes |
| Basic stats | Yes | Yes | Yes |
| Social/leaderboards | Yes | Yes | Yes |
| Core achievements (50+) | Yes | Yes | Yes |
| Community landmarks | Yes | Yes | Yes |
| Detailed analytics | No | Yes | Yes |
| Offline maps | No | Yes | Yes |
| AI routes | No | 3/month | Unlimited |
| Prestige achievements | No | Yes | Yes |
| Historical playback | No | Yes | Yes |
| Data export | No | Yes | Yes |
| Custom themes/colors | No | No | Yes |
| Family sharing (up to 4) | No | No | Yes |
| Early access | No | No | Yes |

### Price Rationale
- **$5.99/month Pro** — Between AllTrails Plus ($3/mo) and Strava ($11.99/mo)
- **$9.99/month Premium** — Below Strava, AI routes + family plan justify premium
- **Annual:** Pro $35.99/year (50% off). Premium $59.99/year.
- **Family:** Premium annual $89.99/year for up to 4 members ($22.50/person/year)
- Push annual aggressively. Target 60%+ on annual to reduce churn.

---

## 2. Alternative Revenue Streams

### Local Business Partnerships (Year 2+)
- "Discover This Place" POIs on fog-of-war map
- $30-60/month per location (aligns with Pokemon Go sponsored PokéStops)
- Triggers only on NEW street discoveries, rate-limited, opt-out-able
- **Revenue potential:** 1,000 businesses x $45/month = $540K/year

### Tourism Board Partnerships (Year 2+)
- Officially curated discovery routes
- $5K-25K per route pack + $1K-5K/month featured placement
- **Revenue potential:** 20 partners x $3K/month = $720K/year

### Sponsored Challenges/Events
- Brand-sponsored exploration events
- $10K-50K per event (geographic scope dependent)
- **Revenue potential:** 15 events/year x $25K = $375K/year

### Anonymized Data Insights (Year 3+)
- Free tier for city governments (like Strava Metro — goodwill play)
- Premium analytics to real estate developers, retail site selection firms: $2K-10K/month
- **Ethical guardrails:** 50+ user minimum per cell, explicit opt-in, annual transparency report
- **Revenue potential:** 10 clients x $5K/month = $600K/year

### Merchandise
- Physical pins matching digital achievements
- Custom fog-of-war map prints ($30-80, print-on-demand)
- More about community identity than revenue

---

## 3. In-App Purchases (Non-Subscription)

### Custom Map Themes ($1.99-4.99 each)
"Treasure Map," "Neon City," "Satellite View," seasonal themes. Bundle 3 for $7.99.

### Route Packs ($2.99-6.99 per city)
"Hidden Gems of Tokyo," "Literary London." Partner with local creators (revenue share).

### Special Achievement Badges ($1.99-3.99)
Limited-edition event badges, city-specific designed by local artists. Core achievements stay free.

### Virtual Currency: NO
Obscures real costs, adds complexity, triggers app store scrutiny, clashes with outdoor/wellness brand.

---

## 4. What NOT to Monetize

### Hard Lines
1. **Never gate fog-of-war reveal.** User walks somewhere, fog must clear. Period.
2. **Never paywall basic social.** Social = growth engine.
3. **Never sell individual location data.** Even "anonymized."
4. **Never use energy/stamina systems.**
5. **Never show interstitial ads during active tracking.**
6. **Never charge to view basic history.**

### Dark Pattern Red Lines
- No fog re-covering on subscription cancellation
- No "pay to complete" achievements
- No misleading cancellation flows
- No notification spam about premium
- No guilt messaging ("friends are ahead, upgrade to catch up")

**Trust test:** Would a 6-month user feel betrayed if we paywalled this? If yes, it stays free.

---

## 5. Unit Economics

### Cost Per MAU
| Component | Free User | Pro User | Premium User |
|---|---|---|---|
| Map tiles | $0.02-0.05 | $0.03-0.08 | $0.05-0.12 |
| Backend/compute | $0.01-0.02 | $0.02-0.04 | $0.03-0.05 |
| Storage | $0.005-0.01 | $0.01-0.02 | $0.01-0.03 |
| AI API calls | $0.00 | $0.05-0.15 | $0.15-0.40 |
| **Total/MAU/month** | **~$0.04-0.08** | **~$0.12-0.30** | **~$0.25-0.60** |

### Break-Even Analysis
- Blended ARPU: (5% x $5.99) + (2% x $9.99) = **$0.50/MAU**
- Blended cost: **$0.07/MAU**
- Net after 15% app store fee: **$0.36/MAU**
- **Break-even (solo dev ~$5K/month costs): ~14,000 MAU**
- **Break-even (full team ~$160K/month): ~444,000 MAU**

### LTV/CAC Targets
| Metric | Target |
|---|---|
| CAC (organic) | $1-3 |
| CAC (paid) | $4-8 |
| LTV (Pro subscriber) | $50-80 |
| LTV (Premium subscriber) | $100-150 |
| Blended LTV | $8-15 |
| LTV:CAC ratio | 3:1 minimum, 5:1 ideal |

---

## 6. Pricing Psychology

### Converting Free to Paid

**Analytics Cliff:** Show beautiful blurred preview of deep analytics with "Unlock with Pro."

**3-Route Taste:** 1 free AI route per month. After completion: "Loved that? Pro gets 3/month."

**Milestone Triggers:** At natural milestones (10% of city, 25 achievements): contextual upgrade prompt.

**Social Proof:** Show friend using Pro features with subtle Pro badge.

### Trial Strategy
- 7-day Pro trial (activated after 3 days of use, not at install)
- "Weekend Explorer" trial: unlock Pro for one weekend when sharing map to social media
- No trial for Premium — upgrade from Pro to Premium instead

### Loss Aversion (Ethical Only)
- GOOD: "See exactly which streets are left with Pro" (enhances existing data)
- ACCEPTABLE: "Pro members explore 40% more on average"
- DO NOT: "Upgrade or lose access to history" / "Streak resets on downgrade"

**Core principle: Enhance free with paid, never degrade free to force paid.**

---

## 7. Competitor Monetization Lessons

### Strava ($11.99/mo, ~2% conversion, ~$1.5B valuation)
- Lesson: Low conversion works at scale with strong network effects
- Mistake: Aggressive price hikes caused backlash. Start lower, raise later.

### AllTrails ($35.99/yr Plus, $79.99/yr Peak)
- Launched "Peak" tier with AI routes in 2025 — validates AI as premium differentiator
- Users will pay 2.2x more for AI-powered personalization

### Duolingo (~8.8% conversion, $1B+ revenue)
- Discovered that adding friction to free experience **hurts DAU growth**
- Now investing in free experience even at cost of short-term revenue
- **Most important lesson:** Don't strangle free tier to push conversions

### Pokemon Go ($8B+ lifetime, 29% purchase rate)
- Sponsored locations ($30-60/month) directly validate business partnership model
- Web store bypasses 30% app store commission — consider at scale
- Ticketed events ($5-15) validate sponsored events model

---

## 8. Revenue Mix by Year

| Revenue Stream | Year 1 | Year 2 | Year 3+ |
|---|---|---|---|
| Subscriptions | 90% | 65% | 50% |
| In-app purchases | 10% | 10% | 10% |
| Business partnerships | 0% | 15% | 20% |
| Sponsored events | 0% | 5% | 10% |
| Tourism/data | 0% | 5% | 10% |

**Year 1:** Nail free experience and subscription conversion.
**Year 2:** Launch business partnerships and first sponsored events.
**Year 3+:** Diversify aggressively toward multi-stream revenue.

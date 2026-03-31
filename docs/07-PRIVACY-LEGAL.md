# Privacy & Legal Considerations

## 1. GDPR Compliance (EU)

### Location Data is Personal Data
GPS traces can reveal religious beliefs, political opinions, health info, sexual orientation. The EDPB has made clear that continuous location tracking requires the **highest standard of protection**.

### Obligations
- **Lawful basis:** Consent (Art. 6(1)(a)) is the only realistic basis for GPS tracking
- **DPIA (Art. 35):** Mandatory before launch — systematic monitoring of publicly accessible areas
- **DPO (Art. 37):** Required if core activity involves regular, systematic monitoring at scale
- **Explicit consent for inferrable special categories (Art. 9)**

### Right to Deletion (Art. 17)
Must be implementable within **1 month**:
- Delete raw GPS traces from all datastores (primary DB, backups, caches)
- Delete derived personally identifiable data
- Maintain "tombstone" list for backup filtering
- Notify third-party processors

### Data Minimization (Art. 5(1)(c))
**Critical recommendation: Do NOT store raw GPS traces on servers.**
- Process on-device into street segment IDs
- Upload only segment IDs + date (not exact timestamps)
- Never store lat/lon coordinates on backend if avoidable

### Consent Mechanisms
- **Freely given:** App must be usable without background tracking
- **Specific:** Separate consents for foreground, background, social sharing, analytics
- **Withdrawable:** Single toggle in settings, as easy as granting
- **Granular:** (a) foreground location, (b) background tracking, (c) sharing with friends, (d) leaderboards

### Privacy Policy Must Include
Identity of controller, DPO contact, categories of data, purposes, lawful basis, recipients, international transfers, retention periods, all data subject rights, right to withdraw, automated decision-making info.

---

## 2. Other Regulations

### CCPA/CPRA (California)
- Precise geolocation is **"sensitive personal information"**
- "Limit the Use of My Sensitive Personal Information" link required
- Right to delete, right to know, right to opt out of sale/sharing
- **Private right of action for data breaches** — encrypt your location data

### Apple App Tracking Transparency
- Avoid IDFA entirely. Use first-party analytics only. Avoids ATT prompt (75% opt-out rate).

### Google Play Data Safety
- Must accurately declare all data types collected, sharing, encryption, deletion support
- Inconsistencies = rejection/removal risk

### Children's Privacy (COPPA)
- **Set minimum age to 16+ (EU) / 13+ (US)**
- Age gate at registration (DOB entry, not checkbox)
- If under minimum, block account creation and don't store DOB

---

## 3. App Store Requirements

### Apple Guidelines
- Clear purpose strings: "to track which streets you've explored" not "to improve your experience"
- Privacy Nutrition Label must be accurate
- Blue status bar indicator required for background location
- **Expect 2-3 review cycles** for "Always" location justification

### Google Play Background Location (HIGHEST REJECTION RISK)
- Separate background location declaration via Play Console
- **Video demonstration** required showing the feature
- Must explain why foreground-only is insufficient
- **Rejection rate is high** — many legitimate apps rejected
- Make app fully functional with foreground-only as default

### Justification Narrative
"Core value is passive exploration tracking. Without background location, users must open app every time they travel — impractical and unsafe while driving/cycling. App processes location on-device and discards raw GPS promptly."

---

## 4. Data Architecture for Privacy

### On-Device Processing (Recommended Default)
1. GPS collected on-device
2. On-device map matching -> street segment IDs
3. Upload only `{user_id, segment_id, date_visited}` tuples
4. Raw GPS discarded on-device after processing

**Benefits:** Massively reduces privacy risk, simplifies GDPR, reduces breach impact, cheaper storage.

### Encryption
- **In transit:** TLS 1.3 minimum (non-negotiable)
- **At rest:** AES-256 database encryption
- **Application-level:** Encrypt segment data with per-user keys
- **No location data in application logs. Ever.**

### Data Retention Policies
| Data Type | Retention |
|---|---|
| Raw GPS traces (if any server-side) | 72 hours max |
| Visited street segments | Duration of account + 30 days |
| Account info | Duration of account + 30 days |
| Server logs with IP | 90 days |
| Crash reports | 90 days |
| Backups | 30 days rolling |

---

## 5. Safety Considerations

### Stalking Risk (Highest-Stakes Safety Issue)
- **Never show real-time or recent location to friends.** Delay visibility 24-48 hours minimum.
- **Never show WHEN a street was explored** to friends (only which streets)
- Remove friends = immediately hide all data
- Audit trail: let users see who viewed their map

### Shared Data Granularity
| Audience | Granularity |
|---|---|
| Self | Full street-level, with timestamps |
| Close friends (explicit list) | Street-level, no timestamps |
| All friends | Neighborhood percentages only |
| Public/leaderboards | City-level percentage + total distance only |

### Privacy Zones (Mandatory Before Launch)
- **Auto-detect home/work** from repeated visits, suggest privacy zone
- **Minimum radius: 200m** (prevents precise exclusion mapping)
- **Ghost mode:** Temporarily hide all activity
- **Existence of privacy zones must NEVER be visible to others**

### Exploration Safety
- ToS: "App does not assess safety of locations. Explore at your own risk."
- No explicit "go to this street" directives
- No competitive pressure around remote/isolated areas
- Incident response plan ready

---

## 6. Terms of Service

### OpenStreetMap (ODbL)
- Attribution required: "Data (c) OpenStreetMap contributors, ODbL"
- Share-alike for derivative databases (if distributed)
- Using OSM data server-side for matching is fine; distributing processed database may trigger share-alike

### User-Generated Content
- Users retain copyright, grant limited license for display
- Clear content moderation clause
- Include DMCA takedown process for photos

### Liability Disclaimers
- Route/area safety: explore at own risk
- Map accuracy: may be inaccurate/outdated
- Health/fitness: not a medical device
- Limitation of liability: amount paid in preceding 12 months

---

## 7. Priority Action Items Before Launch

### Critical (Must Have)
1. On-device GPS-to-segment processing
2. Privacy zones with auto home/work detection
3. Granular consent flow (foreground/background/social as separate)
4. Right to deletion covering all datastores
5. Age gating (16+ EU, 13+ US)
6. DPIA completed and documented
7. Privacy policy meeting GDPR + CCPA
8. Google Play background location declaration with video
9. TLS 1.3 + encryption at rest
10. Anti-stalking social design (delayed visibility, no timestamps)

### Important (Should Have at Launch)
11. DPAs signed with all cloud sub-processors
12. Ghost mode
13. Data export functionality
14. OSM attribution displayed
15. Safety disclaimers in ToS

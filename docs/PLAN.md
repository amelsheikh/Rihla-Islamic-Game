# The plan (summary)

The full plan, approved for development by the owner on 21 November 2026, is the Claude Doc
**Road to AlQuds — Game Plan**: https://claude.ai/artifact/BxxwgHqQYX7ZtwZzqt9ABq
This page keeps the parts every session needs.

## Decisions by the owner

- **A separate game sharing a core with Rihla** (21 November 2026): this repository, with Rihla's systems in the
  `com.rihla.core` package kept in the Rihla repository.
- **The owner is the reviewer for now** (21 November 2026). A scholar, a Palestinian historian or educator and an
  Arabic editor are still to be found before any public release.
- Still open: the names (Layla, Nana or Teta), how Gaza is shown (recommended: through letters and the adult layer
  only), the youngest age to aim for (recommended: 7).

## The story in one paragraph

The player picks a name, a boy or a girl, and a home city on a real globe, and chooses *my family comes from
Palestine* or *I am a friend of AlQuds*. At their masjid's weekend school a pen-pal programme pairs them with **Layla**,
ten, who lives in the Old City near Bab Hutta and is a cousin of Rihla's Yusuf and Maryam. Her letter comes with an
olive-wood key, a copy of the one her great-grandfather kept from his home in Lifta, and a question: *"Have you ever
prayed in al-Aqsa? Come, and I will show you my city."* The player's grandmother, **Nana** (or **Teta**), sews a tatreez
satchel; the player fills it with letters and gifts from children at home, travels to Jordan by air, land or sea,
crosses at the King Hussein / Allenby Bridge, drives up from Ariha, and prays Fajr in al-Aqsa with Layla and Jiddo
Ibrahim. Layla's last line: *"You came. Now tell them what you saw."*

## Chapters

| # | Chapter | Where | Heart of it |
|---|---|---|---|
| 0 | The Letter | Home city | The globe, Layla's letter, Nana's book: why AlQuds matters |
| 1 | Where I Am | Home city | Learn and teach, the market, the bake sale, speak kindly, save for the ticket |
| 2 | The Road Out | Air, land or sea | Routes to Jordan; why travel to Palestine is hard |
| 3 | So Close | Jordan (branches to Egypt and Lebanon) | Amman, a refugee camp and Abu Sami's key, Umm Qais looking across, the Jordan Valley shrines |
| 4 | The Crossing | The bridge, Ariha, the road up | Waiting and patience; Ariha (Rihla); the road past the wall at al-Eizariya |
| 5 | AlQuds | The Old City | Layla's city on foot, then and now; the letters delivered; Fajr in al-Aqsa |
| E | The Road Continues | Home | Layla's reply; real things a family can keep doing |

## The loop at each place

Letter from Layla sets the goal → arrive (goal box and golden arrows) → explore on foot, three tatreez clue boxes →
meet someone and help → a challenge → a gift for the satchel → then and now (Time Lens) → evening: reply to Layla, save.

## Architecture

- `com.rihla.core` (in the Rihla repository, `unity/Packages/com.rihla.core`): language and interface, content
  loading, storybook, guides, clue boxes, Time Lens, people, car, sound, quality, the Cesium flyover, and the scene
  builders for the AlQuds walk, Ariha and the road.
- This repository adds: `ChapterDirector`, `Letters`, `Satchel`, `ChallengeKit`, `WorldRoute` (the globe), `TravelScenes`,
  `Profiles` (with the parent gate) and `PrayerTimes`, and the scenes `R0_Globe`, `R1_Home`, `R2_Airport`, `R2_Boat`,
  `R3_Amman`, `R3_Camp`, `R3_UmmQais`, `R4_Bridge`.

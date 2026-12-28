# The roadmap (one game)

The single page to check before each session. Every step ends with a build the owner can play, screenshots in
English and Arabic, and FPS numbers. A ◆ marks a gate the owner (and reviewers) must pass before the next phase.
The plan is `docs/PLAN.md`. *Last revised 29 November 2026.*

| Step | What | Status |
|---|---|---|
| **J0** | Join the two games in this repository: Road to AlQuds in `road-to-alquds/` with its history; joined instructions, plan, roadmap and tone rules; the last Unity states recorded (459d4b9 and 85c3937) | Done 29 November 2026 (this pull request) |
| **P0a** | Merge the two content folders into one `content/` (chapters, letters, places, religious texts, interface), with one checker | Done 29 November 2026 (`npm run check`: 20 files) |
| **P0b** | The story bible and the full script, English and Arabic with feminine forms, for chapters 0 to 5 and the ending; every new fact into `NEEDS_REVIEW.md` with a source | Story bible drafted 28 December 2026 (`docs/STORY_BIBLE.md`); the script next |
| **P0c** | The art bible: mood boards, chapter colours, character sheets (Layla, Nana, Huda, Jiddo, Teta, Zaynab, Khalil, the player), place references | |
| **P0d** | Find reviewers (scholar, Palestinian historian or educator, Arabic editor) and 10 test families; family play-test of the Unity M1 prologue for words and pacing. ◆ The owner approves the art bible and the script | |
| **U0** | On the Shadow PC: Unreal 5, Cesium for Unreal, an `unreal/` project reading `content/`, Arabic and English text (17:1 with its marks), one character walking, the Fajr scene lit. ◆ The Fajr shot approved at 60 FPS | The owner subscribes when the look test is ready to start (28 December) |
| **VS** | Vertical slice: Chapter 0 at final quality (globe, home, walking, Nana, ka'ak, the key, the satchel, Nana's book, voices, music, well-being settings). ◆ 10 families play it; reviewers check it | |
| **C1–C5, E** | Production: each chapter with its page from the past. ◆ A historian checks each page from the past before it is built; ◆ a scholar before Chapter 5 | |
| **R** | Polish and release: the "Learn more" shelf, parent area, accessibility. ◆ Every review item closed | |
| **Z** | Zaynab's open roads: free driving across the land as it was (Rihla's wider world), as a second part | |

## Waiting on the owner

- The Shadow PC (Neo plan), when Claude says U0 is ready to start.
- The final title; the budget for a character artist, voices and music; the default music setting; the reviewers.
- From the story bible: the default girl's name (Salma proposed) and renaming Ariha's fruit seller (Umm Yasir).
- From Rihla: how prayer is shown (with a scholar); which sources to use for the "then" views. Rihla's earlier
  open question on drawing checkpoints and walls is now answered by the joined story, which shows today's struggles
  at a child's level (`docs/TONE.md`).

---

# Before the join: Rihla's roadmap (history)

Kept as it was on 19 November 2026. Its steps R4b, C1a-C1c, T1, G1 and C2 onwards are replaced by the table above;
their work in Unity is the reference for chapters 1 and 4 and for Zaynab's roads.


The single page to check before each session: why we are building this, where we are, and what comes next.
Details of finished work are in `docs/PROGRESS.md`; the story is in `docs/STORY.md`.
*Last revised 19 November 2026.*

### 1. Why we are building it (the main objectives)

In the owner's words: *to teach my children, explore with them my historical home, and connect them to their roots
and Islamic history*, in a game *so beautiful and realistic that it feels like visiting*.

Every piece of work should serve at least one of these, in this order:

1. **Teach truthfully.** Real places, real history and Islamic history, with every fact and text checked
   (`NEEDS_REVIEW.md`). Teaching comes before spectacle.
2. **Then and now.** At every place the children see how it was, then how it is today (the Time Lens).
3. **Guided, so young children never wander without aim.** A story to begin, then every step says what to do
   and shows the way (the owner, 19 November 2026).
4. **Feel like visiting.** Walking real streets at true scale, with light, stone, people, sound and emotion.
5. **A journey with family.** The story of Jiddo, Teta and the child following Zaynab's pages from place to
   place, on foot, by car and from the air.
6. **Respect, always.** The religious and cultural rules of the brief (section 5) are never optional.

### 2. Where we are (19 November 2026)

| Done | What it gives |
|---|---|
| Browser prototype (`src/`, kept) | The first story and teaching content; the drive from Al-Quds to Ariha |
| E0: Unity 6 project | Terrain, road and car; flying over today's Al-Quds on Google's 3D map |
| E1: teaching systems | Arabic and English interface, banners, the first journal page, history views, saving |
| E2: walking Al-Quds | The walk from Bab al-Asbat to al-Masjid al-Aqsa at true scale, three clues, the first Time Lens reveal |
| E3: realism on the laptop, three passes | Stone, arches, doors, shops, roofs, light, sound, 55 townspeople in modest dress (1910 and today), choosing Yusuf or Maryam |

The walk is about **10 minutes of play**. Chapter 1 as written in `docs/STORY.md` needs about 45 to 60.

**The laptop's limit:** its Intel HD graphics run the walk at about 60-70 FPS. Realism on it means smart, cheap
detail (textures, objects, sky, colour), not heavy lighting. A graphics PC (rented or bought) is still the way to
the last big step in realism; nothing in the project has to change to move to one.

### 3. The plan ahead

Each step ends with a build the owner can play, screenshots and FPS numbers.

| Step | What | Why now | Status |
|---|---|---|---|
| **R4** | **"As if visiting": realism on the laptop.** A real sky with clouds, weathered and varied stone, life in the lanes (lamps, plants, awnings, arches across lanes), better trees; keep 60 FPS. A prototype the owner can test. | The owner asked for it (19 November) | Done 19 November (63-66 FPS); the owner is testing the prototype |
| **R4b** | **Realism, next steps on the laptop** (if the owner wants more before C1a): varied building heights and roof lines, the slope of the Old City, market goods in the souq, better lamps and awnings | Most visible weaknesses left after R4 | Proposed |
| **C1a** | **The prologue complete.** The opening at Jiddo's house with his storybook of places, and guidance (goal box, arrows) through the walk; then the chest and Page 1 with its riddle; the adhan and the prayer moment (waits on the owner's and a scholar's decision on how prayer is shown) | Finishes the first teaching scene end to end; the owner found the game confusing for young children without it | In progress: the opening, the storybook, the guidance and the open way into al-Aqsa done 19 November; the chest, Page 1 and its riddle, clue boxes, truer Qibli Mosque and Dome of the Rock, breeze and leaves done 19 November (second part); the adhan and prayer wait on the owner's and a scholar's decision |
| **C1b** | **The road down.** The drive from Al-Quds to Ariha in Unity on the real terrain, with the same goal box and arrows as the walk, Jiddo's remarks on the land, Khan al-Ahmar, the shepherd, the sea-level marker | The land itself is half of the teaching | In progress: the goal box done 19 November; Jiddo's remarks, Khan al-Ahmar, the shepherd and one soft guiding arrow done 19 November (100 FPS) |
| **C1c** | **Ariha, Maqam al-Nabi Musa and the Dead Sea.** Each walked on foot with clues, a keeper, a question, a page, then and now; Teta's call; the finale | Completes Chapter 1 (45-60 minutes) | In progress: Ariha done 19 November (the spring, Tell al-Sultan, Umm Khalil, Page 2), with a more realistic car, road and roadside (47.5 FPS; 73.3 with the new Fast picture setting, 20 November); Maqam al-Nabi Musa done 20 November with the menu, skipping, faces, swaying palms, stalls and car sounds (72.3 FPS); people given the game's own skeleton and movement 21 November; the Dead Sea next |
| **T1** | **Ways to travel.** Horse and carriage in "then" scenes, bicycle and car today, glider and plane over the land | The owner's vision; best added once Chapter 1 has places to travel between | |
| **G1** | **Graphics PC step.** Higher settings, baked light, detailed characters and landmarks | When a graphics PC is available | Waiting |
| **C2, C3...** | **The rest of Palestine**, then Jordan, Lebanon, Egypt and Syria (`docs/STORY.md` section 8) | | |

The browser phases 1b to 7 in `docs/PROGRESS.md` are replaced by this plan. The earlier E4 (ways to travel) is
now T1, after Chapter 1, so that teaching comes first; the owner can reorder.

### 4. Waiting on the owner

- How prayer is shown (the child prays; a scholar to advise on depicting it).
- How present-day places are shown, and whether any place is left out for now (`docs/STORY.md` section 8, item 8).
- Which sources to use for the "then" views (old photographs, drawings).
- Who reviews the religious texts, the history and the Arabic (`NEEDS_REVIEW.md`).
- Whether to rent or buy a graphics PC, and when.

### 5. Reviews needed before anyone outside the family plays

`NEEDS_REVIEW.md` lists every date, claim and text still to check: 18 historical items, the feminine Arabic (L1),
and 8 religious items. None is treated as settled.

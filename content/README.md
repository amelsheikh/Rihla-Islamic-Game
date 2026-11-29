# Content

Everything the game says or teaches lives here, in English and Arabic, so that a scholar, a historian or a parent can
read and correct it without touching code. This is the one content folder of the joined game (Rihla and Road to
AlQuds, joined 29 November 2026); the Unreal project will read it from phase U0. Run `npm run check` after every
change.

The two Unity projects are frozen references and read their own exported copies (`unity/Assets/Rihla/Content` and
`road-to-alquds/unity/Assets/AlQuds/Content`), which are not updated from here any more. The browser prototype in
`src/` still imports `history.json`, `journal.json`, `landmarks/`, `religious_texts.json` and `i18n/` directly.

| File | What it holds | From |
|---|---|---|
| `chapters.json` | The chapters in order, their scenes and the letter that opens each (to be rewritten for the joined story in P0b) | Road to AlQuds |
| `letters.json` | Layla's letters | Road to AlQuds |
| `home.json` | The home scene: Nana, the objects, the goals | Road to AlQuds |
| `nanabook.json` | Nana's book of AlQuds (ten pages and the map) | Road to AlQuds |
| `market.json` | The market challenge: fictional products and the lessons | Road to AlQuds |
| `today.json` | Current events only, each with `asOf` and `source` (`docs/TONE.md` rule 8) | Road to AlQuds |
| `places_world.json` | Home cities on the globe and today's journey places | Road to AlQuds (`places.json` there) |
| `places.json` | Places of the land about 1910, with landmarks and road waypoints | Rihla |
| `roads/`, `landmarks/` | The road from AlQuds to Ariha; AlQuds's skyline | Rihla |
| `history.json` | The history views (then and now) | Rihla |
| `journal.json` | Journal pages | Rihla |
| `storybook.json` | Jiddo's storybook of places | Rihla |
| `walk.json`, `drive.json`, `ariha.json`, `nabimusa.json` | The AlQuds walk, the drive, Ariha, Maqam al-Nabi Musa | Rihla |
| `religious_texts.json` | Every verse and hadith, in one file, for one review (`reviewed: false` until a reviewer says so) | Both (identical shared texts; Road to AlQuds added two) |
| `i18n/en.json`, `i18n/ar.json` | Interface words | Both |

## Rules

- A text is an object with `en` and `ar` (a string, or a list of paragraphs). When the Arabic speaks to the player and
  changes for a girl, add `ar_f`; in `i18n`, a key ending `.f`.
- In `i18n`, every English key has an Arabic one; Arabic may add `.f` keys that English doesn't need.
- Where the two games used the same interface key for different words, Rihla's words keep the key (the browser
  prototype uses them) and Road to AlQuds's are under `alquds.` (`alquds.title`, `alquds.subtitle`, `alquds.start`,
  `alquds.m.keys`, `alquds.journal`, `alquds.quality`). The joined game's own title comes when the owner chooses it.
- A text that teaches carries `"layer": "child"` or `"adult"` (`docs/TONE.md` rule 2).
- Every fact goes on `NEEDS_REVIEW.md` first, with its source.

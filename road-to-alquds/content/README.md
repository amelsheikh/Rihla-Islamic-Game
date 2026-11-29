# Content

Everything the game says or teaches lives here, in English and Arabic, so that a scholar, a historian or a parent can
read and correct it without touching code. Unity reads these files through `com.rihla.core`'s `ContentLibrary`.

| File | What it holds |
|---|---|
| `chapters.json` | The chapters in order, their scenes and the letter that opens each |
| `letters.json` | Layla's letters |
| `places.json` | Home cities on the globe and the places of the journey |
| `religious_texts.json` | Every verse and hadith, in one file, for one review (`reviewed: false` until a reviewer says so) |
| `today.json` | Current events only, each with `asOf` and `source` (docs/TONE.md rule 8) |
| `market.json` | The market challenge: fictional products and the lessons |
| `i18n/en.json`, `i18n/ar.json` | Interface words; both files must have the same keys |

## Rules

- A text is an object with `en` and `ar`. When the Arabic speaks to the player and changes for a girl, add `ar_f`
  (in `i18n`, a key ending `.f`).
- A text that teaches carries `"layer": "child"` or `"adult"` (docs/TONE.md rule 2).
- Every fact goes on `NEEDS_REVIEW.md` first, with its source.
- Run `npm run check` after every change.

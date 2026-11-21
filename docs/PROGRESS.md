# Progress

## M0a: the repository (21 November 2026)

Done in a cloud session, no Unity needed:

- `CLAUDE.md` (standing instructions), `docs/PLAN.md`, `docs/TONE.md`, `docs/ROADMAP.md`, this file.
- `content/`: the first content files in English and Arabic: the chapters, Layla's first letter, the religious texts
  (Rihla's two plus two on the first qibla), the home cities for the globe, a dated `today.json`, the market's
  fictional products, and the interface strings. See `content/README.md`.
- `tools/check-content.mjs` and `npm run check`: every file reads; every text has English and Arabic; the two
  interface files have the same keys; every religious text is marked unreviewed until a reviewer says so; every item in
  `today.json` has an `asOf` date and a source.
- `NEEDS_REVIEW.md`: every new claim, with what to check.

Next: M0b, on the owner's PC with Unity: move Rihla's systems into `com.rihla.core` and check Rihla still plays the same.

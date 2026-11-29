# Road to AlQuds (الطريق إلى القدس) — standing instructions

- The plan is `docs/PLAN.md` (a summary of the owner-approved plan, with a link to the full plan). The roadmap and the
  status of each step are in `docs/ROADMAP.md`; what was done is in `docs/PROGRESS.md`. Read these three, then
  `docs/TONE.md` and `NEEDS_REVIEW.md`, at the start of every session.
- The owner (AbdAllah) reviews every step. Do only the step the owner asks for. End every step with a playable build,
  screenshots in English and Arabic, and FPS numbers, then update `docs/PROGRESS.md` and the roadmap's status column.
- **This game shares its engine with Rihla** (github.com/amelsheikh/Rihla-Islamic-Game). Rihla's systems live in the
  Unity package `com.rihla.core`, kept inside the Rihla repository and pulled here by git URL at a tagged version. Fix
  shared code in Rihla's package, tag it, then bump the tag here. Never copy core scripts into this repository.
- **Tone and cause rules in `docs/TONE.md` are strict and never optional.** So are Rihla's religious guidelines: never
  depict or voice a prophet, a Companion or the family of the Prophet ﷺ; quote Quran and hadith exactly, with references,
  only from `content/religious_texts.json`.
- Never invent historical, religious, legal or current facts. Every claim the game teaches goes into `NEEDS_REVIEW.md`
  with its source before it is used. Current events live only in `content/today.json`, each with an "asOf" date.
- All teaching and story content is data in `content/`, in English and Arabic, never hard-coded. Run `npm run check`
  after any content change. New Arabic that speaks to the player needs a feminine form too (keys ending `.f`).
- Unity: 6000.6.9f1 (Unity 6.6), URP. On the owner's PC (Intel HD graphics) open the project from Unity Hub with
  `-force-d3d11`, as in Rihla's `docs/ENGINE_SETUP.md`. Keep 60 FPS on that PC at the default settings.
- Free assets from Poly Haven and ambientCG (CC0); record every asset in `ASSETS.md`. Never commit API keys or tokens
  (the Cesium ion token stays in `unity/Assets/StreamingAssets/cesium_ion_token.txt`, git-ignored).
- Commit with clear messages and push before ending a session; cloud sessions are temporary. Work on a branch and open
  a pull request for the owner's review.

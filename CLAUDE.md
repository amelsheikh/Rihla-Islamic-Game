# Rihla and the Road to AlQuds (one game) — standing instructions

Rihla (*Roads Without Borders*) and Road to AlQuds (الطريق إلى القدس) are now **one game** (the owner's decision,
29 November 2026). Working title: *Rihla: The Road to AlQuds* (the owner still chooses the final title).

- **Read first, every session:** `docs/PLAN.md` (the joined plan and the owner's decisions), `docs/ROADMAP.md` (the
  phases and their status), `docs/TONE.md` (tone and cause rules), `NEEDS_REVIEW.md` and
  `road-to-alquds/NEEDS_REVIEW.md`, then the latest entry of `docs/PROGRESS.md`. The full refined plan the owner
  approved is the Claude Doc linked from `docs/PLAN.md`.
- **The owner (AbdAllah) reviews every step.** Do only the step the owner asks for. End every step with a playable
  build, screenshots in English and Arabic, and FPS numbers; then update `docs/PROGRESS.md` and the roadmap's status.
- **Engine: Unreal Engine 5**, in `unreal/` (from phase U0), on the owner's Shadow cloud PC with a graphics card,
  driven through Remote Control. Target 60 FPS at 1080p on an RTX 4060-class card at default settings.
- **The Unity projects are the reference, not the product.** `unity/` (Rihla) and `road-to-alquds/unity/` (the M1
  prologue) are kept as they are; their last state is Rihla `main` at 459d4b9 and road-to-alquds `main` at 85c3937. Don't develop them further. The shared
  package `com.rihla.core` is no longer extended. The browser prototype (`src/`, `index.html`) also stays.
- **Rules that are never optional:**
  - The tone and cause rules in `docs/TONE.md`.
  - The religious and cultural guidelines (section 5 of `docs/GAME_BRIEF.md`). Never depict or voice a prophet, a
    Companion or the family of the Prophet ﷺ. Quote Quran and hadith exactly, with references, only from the
    religious texts in `content/`.
  - Never invent historical, religious, legal or current facts. Every claim the game teaches goes into
    `NEEDS_REVIEW.md` with its source before it is used. Current events live only in a dated `today.json`.
- **Content is data**, in English and Arabic, never hard-coded, all in the one `content/` folder (see
  `content/README.md`). New Arabic that speaks to the player needs a feminine form too. Run `npm run check` after any
  content change. The Unity projects keep frozen copies of their content and are not updated from it.
- **Well-being rules** (from the plan): no ads, purchases, streaks, timers or notifications; no chat; no personal
  data leaves the device; no flashing light; parent-set play time.
- Free assets from Poly Haven and ambientCG (CC0); check any other licence first; record every asset in `ASSETS.md`.
  Never commit API keys or tokens (the Cesium ion token file stays git-ignored).
- Reference works for history and places: `docs/SOURCES.md`.
- Commit with clear messages and push before ending a session; cloud sessions are temporary. Work on a branch and
  open a pull request for the owner's review.

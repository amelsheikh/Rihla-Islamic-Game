# Rihla: The Road to AlQuds (working title)

One game for children and their parents, joined from **Rihla: Roads Without Borders** and **Road to AlQuds**
(الطريق إلى القدس) on 29 November 2026. A child anywhere in the world answers a letter from Layla in AlQuds,
travels to her and prays Fajr with her in al-Aqsa. On the way, the pages of Layla's family book tell the story of
Palestine and its people, from the land in bloom about 1910 to today.

**State:** the two games are joined in this repository; the next phases are pre-production and the move to
Unreal Engine 5. The Unity work of both games is kept as the reference: Rihla's walk, drive, Ariha and Nabi Musa in
`unity/`, and Road to AlQuds's prologue in `road-to-alquds/`.

- The joined plan: [docs/PLAN.md](docs/PLAN.md)
- Roadmap and status: [docs/ROADMAP.md](docs/ROADMAP.md)
- Tone and cause rules: [docs/TONE.md](docs/TONE.md)
- Road to AlQuds before the join: [road-to-alquds/README.md](road-to-alquds/README.md)

## Rihla before the join

Rihla is an educational 3D driving game set in the roads of historical Palestine, Jordan, Lebanon and Egypt in the
late Ottoman era (around 1910). Its last state before the join was realism pass R1 and Chapter 1 work in Unity.

- Game brief: [docs/GAME_BRIEF.md](docs/GAME_BRIEF.md)
- Technical design: [DESIGN.md](DESIGN.md)
- Progress and open questions: [docs/PROGRESS.md](docs/PROGRESS.md)
- Story design (draft): [docs/STORY.md](docs/STORY.md)
- Facts awaiting review: [NEEDS_REVIEW.md](NEEDS_REVIEW.md)
- Assets and licences: [ASSETS.md](ASSETS.md)

## Play it

You need [Node.js](https://nodejs.org) 22 or newer.

```bash
npm install
```

```bash
npm run dev
```

Then open the address it prints (normally http://localhost:5173).

To make one self-contained file that opens by double-click, with no server:

```bash
npm run build:single
```

The file is `dist-single/index.html`.

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Accelerate, brake and reverse | Up/Down arrows or W/S | Right and left triggers |
| Steer | Left/Right arrows or A/D | Left stick |
| Handbrake | Space | A |
| Change camera | C | |
| Get out and walk / get back in | E, or the button on screen | |
| Walk, turn, run (on foot) | arrow keys or W A S D, Shift to run, drag to look around | |
| Reset the car | R, or the Reset car button | |
| Horn | H | |
| Journal (once a page is found) | J | |
| History of this place (near a site that has one) | the button on screen | |
| Move the clock an hour | [ and ] | |
| Menu | Esc | |
| Performance details | F3 | |
| Autopilot / free camera / place names (for review) | P / F / N | |

On a phone or tablet, on-screen buttons appear.

## Other commands

| Command | What it does |
|---|---|
| `npm test` | Drives the whole road with the autopilot, without graphics, and checks the car arrives |
| `npm run terrain` | Rebuilds the terrain and road from real elevation data (needs internet) |
| `npm run build` | Production build in `dist/` |
| `npm run shots` | Screenshots at several places and times (needs the dev server running, and Playwright) |
| `node tests/play.mjs` | Plays the single-file build: drive, menu, Arabic, performance test |

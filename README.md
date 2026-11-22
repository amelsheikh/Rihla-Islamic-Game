# Road to AlQuds — الطريق إلى القدس

A journey game for children and adults. The player starts at home, anywhere in the world, learns why AlQuds and
al-Masjid al-Aqsa matter in Islam, its history and its present, helps the cause where they live, then travels to the
lands around Palestine, finds a lawful way in, and ends with Fajr in al-Aqsa.

It is built in Unity 6 and shares its engine with
[Rihla: Roads Without Borders](https://github.com/amelsheikh/Rihla-Islamic-Game) through the `com.rihla.core` package.

**State:** M1, the prologue (The Letter), done: the globe, choosing, the home, Layla's letter, Nana's book, the satchel. See [docs/ROADMAP.md](docs/ROADMAP.md).

- The plan: [docs/PLAN.md](docs/PLAN.md)
- Tone and cause rules: [docs/TONE.md](docs/TONE.md)
- Roadmap and status: [docs/ROADMAP.md](docs/ROADMAP.md)
- Progress log: [docs/PROGRESS.md](docs/PROGRESS.md)
- Facts awaiting review: [NEEDS_REVIEW.md](NEEDS_REVIEW.md)
- Assets and licences: [ASSETS.md](ASSETS.md)
- How content is written: [content/README.md](content/README.md)

## Checking the content

You need [Node.js](https://nodejs.org) 22 or newer. No packages to install.

```bash
npm run check
```

It checks that every content file reads, that every text has English and Arabic, and that the English and Arabic
interface files have the same keys.

## The Unity project

`unity/` (added in step M0c) is a Unity 6000.6.9f1 project. Open it from Unity Hub. On a PC with Intel HD graphics add
`-force-d3d11` to the project's command line arguments in the Hub.

- The shared engine comes from the Rihla repository at a tag, set in `unity/Packages/manifest.json`
  (`com.rihla.core`, `...#core-v0.2.0`). Git on this PC must be able to read that private repository.
- Content: edit `content/`, then `npm run unity:export` copies it to `unity/Assets/AlQuds/Content` (never edit the copy).
- The map: put a Cesium ion token in `unity/Assets/StreamingAssets/cesium_ion_token.txt` (git-ignored, never commit it).
- Menus: *Road to AlQuds > Build R0 Globe* and *Build R1 Home* build the scenes; *Road to AlQuds > Build for Windows* writes
  `Builds/Windows/RoadToAlQuds.exe`. `RoadToAlQuds.exe -quitafter 60` logs the frame rate and quits.

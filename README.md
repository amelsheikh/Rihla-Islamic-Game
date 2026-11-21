# Road to AlQuds — الطريق إلى القدس

A journey game for children and adults. The player starts at home, anywhere in the world, learns why AlQuds and
al-Masjid al-Aqsa matter in Islam, its history and its present, helps the cause where they live, then travels to the
lands around Palestine, finds a lawful way in, and ends with Fajr in al-Aqsa.

It is built in Unity 6 and shares its engine with
[Rihla: Roads Without Borders](https://github.com/amelsheikh/Rihla-Islamic-Game) through the `com.rihla.core` package.

**State:** M0 (setup) in progress. See [docs/ROADMAP.md](docs/ROADMAP.md).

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

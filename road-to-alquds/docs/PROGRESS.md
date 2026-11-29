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

Next (done): M0b and M0c, below.

## M0b: the shared core, in the Rihla repository (21 November 2026)

Done on the owner's PC (Intel HD graphics, Unity 6000.6.9f1), on Rihla's branch `shared-core`, tagged **`core-v0.1.0`**:

- All of Rihla's scripts moved into the embedded package `unity/Packages/com.rihla.core` (assemblies
  `Rihla.Core.Runtime` and `Rihla.Core.Editor`), each with its `.meta`, so Rihla's scenes keep their references.
- `CoreConfig` makes the paths and names that were written into Rihla's code configurable: content, interface,
  fonts, generated data, built meshes, textures, scenes, the Cesium token file, the save key; it can hide Rihla's
  chapter list in the menu and grey out Rihla's scene-builder menus. Rihla has no config asset and keeps its values.
- Rihla checked after the move: 0 compile errors, its four scenes rebuilt from the menus, the walk and the drive play,
  and its Windows build drives at **80.4 FPS** (80.6 for the build from before the move, same day, same run) and walks
  at 63.4 FPS, with no errors.
- Textures, fonts and content stay in Rihla's `Assets/Rihla/` for now; moving the shared ones into the package is a
  later step.

## M0c: the Unity project and the globe (21 November 2026)

- `unity/` is a Unity 6000.6.9f1 URP project with Rihla's render, quality and input settings (copied), its own
  product name *Road to AlQuds*, company `amelsheikh`, bundle id `com.amelsheikh.roadtoalquds` and a new product GUID.
  `Packages/manifest.json` pulls `com.rihla.core` from the Rihla repository by git URL at `#core-v0.1.0`, and Cesium
  for Unity 1.26.1 from Cesium's registry.
- `unity/Assets/AlQuds/Resources/RihlaCoreConfig.asset` points the core at `Assets/AlQuds/` (content, interface,
  fonts) with this game's own save key, and turns off Rihla's chapter list and builder menus.
- `npm run unity:export` (`tools/export-unity.mjs`, no dependencies) runs the content check, then copies `content/`
  to `unity/Assets/AlQuds/Content` with a "do not edit here" note. `npm run check` now also works on Windows (the
  checker read the content folder from a URL path, which failed there).
- The interface words the core's menu uses (menu, continue, picture, keys, quit) were added to `content/i18n` in
  both languages, with the globe's own lines ("Home cities on the globe", "Coming in M1").
- Game code in `unity/Assets/AlQuds/Scripts` (assemblies `AlQuds.Runtime` and `AlQuds.Editor`, referencing the core):
  - **R0_Globe** (menu *Road to AlQuds > Build R0 Globe*): the whole Earth on Google's photorealistic 3D tiles through
    Cesium ion, slowly turning (a full turn in 6 minutes), starting with AlQuds just west of the centre. The title in
    the current language with the other language under it, and the subtitle, from `content/i18n`. Small pins for the
    13 home cities of `content/places.json` with their names in the current language, AlQuds as a larger gold pin;
    names on the far side of the Earth, under the title or under the button are hidden. The language switches with L
    or the core's button (Amiri, right to left, Arabic shaping as in Rihla). "Begin the journey" shows the banner
    "Coming in M1" for now; the title steps aside while it shows. Google's and Cesium's credits are on screen.
  - *Road to AlQuds > Build for Windows* writes `Builds/Windows/RoadToAlQuds.exe` (160 MB). `-quitafter 60` logs the
    frame rate and quits; `-shot file.png -shotat 30` saves a screenshot from the build.
- The Cesium ion token was copied from Rihla's git-ignored file into `unity/Assets/StreamingAssets/cesium_ion_token.txt`
  (git-ignored here too, never committed).

| Check | Result |
|---|---|
| Compile, the core pulled by git | 0 errors |
| Build R0 Globe from the menu, play in the editor | No errors; 14 pins (13 home cities and AlQuds) |
| "Begin the journey" | The banner "Coming in M1 / Choosing your home city comes next." shows and the title fades for 4 s (checked in the editor's state) |
| Windows build, 1280 x 720, 65 s (`-newgame -quitafter 65`) | **306 FPS** average (296-321), no errors |
| Windows build in Arabic, 35 s | 310 FPS, no errors |
| Screenshots from the build | `docs/screenshots/m0-globe-en.png`, `docs/screenshots/m0-globe-ar.png` |

Known issues:
- The picture setting starts on *Fast* on this PC, which draws at 60% resolution, so the globe's edge is slightly
  jagged; *Best* (Q) is sharper and there is plenty of speed to spare on this scene.
- Names of close cities overlap (London and Paris; AlQuds and Cairo, Dubai and Karachi). M1a, where the player picks a
  city, should spread them or show only the nearest.
- Log lines of the core still begin with `[Rihla]`.
- Google's 3D tiles through the free Cesium ion tier are for non-commercial use ("Upgrade for commercial use" shows in
  the credits), as in Rihla.

Next (done): M1, below.

## M1: The Letter, the prologue (22 November 2026)

Done on the owner's PC (Intel HD graphics), branch `m1-letter`, with the shared core at **`core-v0.2.0`** (Rihla's branch
`core-0.2`: the home room kit made public, long storybook pages in smaller letters; Rihla unchanged). Every word is in
`content/` (`home.json`, `nanabook.json`, `letters.json`, `i18n`) in English and Arabic, with feminine forms.

**M1a, choosing** (R0_Globe). "Begin the journey" asks, one card at a time beside the globe (on the left in Arabic):
boy or girl *first*, so every later Arabic line follows it (`ar_f` and `.f`); a name (the default Adam or Amina is
kept if the player just goes on); the home city, by clicking a pin or from the list, after which the globe turns to
face it; "My family comes from Palestine" or "I am a friend of AlQuds"; and who is playing, a child (family mode) or a
teenager or adult (explorer mode). Back goes one card back. The answers are saved in a profile (`Profile.cs`, this
game's PlayerPrefs; a girl also sets the core save's hero to "maryam", which is how the core picks feminine Arabic).
AlQuds is not a choosable home. City names no longer overlap: names are placed most important first (the chosen city,
the one under the pointer, AlQuds, the rest), each below, above or beside its pin, and a name that would cover another
or the cards is left out until the pointer is over it.

**M1b, home** (R1_Home, menu *Road to AlQuds > Build R1 Home*, built with the core's room kit). A modest, cosy living
room that could be in any city: a sofa, a low table on a rug, a shelf with books and Nana's photo of the Dome, a window
onto an afternoon garden, an embroidered tatreez frame, a desk. Nana sits on the sofa in a dark thob with tatreez and a
white veil; the player stands by the table (a boy or a girl, as chosen). Birds and a breeze at the window. The story:
"Your home in London, Saturday, after weekend school"; Nana's greeting; the goal box and a golden arrow over the
envelope ("click it, or press E"); Layla's letter as a page in hand-written style ("To Adam/Amina", every line from
`letters.json`); the olive-wood key and the olive leaf on the table, turning slowly, each with its page; Nana sees the
key, then her photo of the Dome ("long ago, before you were born, I prayed in al-Aqsa").

**M1c, Nana's book** (the core's StoryBook, with the map from Rihla's book). Ten short pages for a 7-year-old: al-Masjid
al-Aqsa is the whole blessed place; the Night Journey with 17:1; the first qibla with 2:144 and the narration of
al-Bara' (Sahih al-Bukhari 40); 'Umar ibn al-Khattab, may Allah be pleased with him; the Dome of the Rock; Salah al-Din,
1187; Sultan Suleiman's walls; the keys of 1948 (Lifta); from 1967 to today; and Nana's promise, "Our quarrel is with
injustice, not with any religion", with the satchel for Layla's school. Explorer mode adds a line on three pages (1099
and the Crusaders, the Nakba, Resolution 2334). Verses and the narration come only from `religious_texts.json`, with
their references; in English the meaning follows. No prophet or Companion is shown or voiced. No violence: loss is told
through homes left and keys kept.

**M1d, the satchel and the journal.** "That evening, Nana sews": the satchel appears on her lap, in red cloth with a
tatreez flap. It becomes the player's bag: the round tatreez **Satchel** button (bottom corner) or **S** opens it, with
Layla's letter, the key and the leaf (each opens again), and "Gifts for Layla's school will go here". Then the first
journal page (the core's Journal button stays from then on): five things learned and 17:1. Then the goal "Write back
to Layla" at the desk, and the ending card: "Chapter 1, Where I Am: coming next", with "Back to the globe".

Tests: `-autoplay` plays the whole prologue by itself (it answers each card, opens everything, turns every page);
`-shotdir folder` saves a picture at each step; `-newgame`, `-arabic`, `-girl`, `-adult` set the profile.

| Check | Result |
|---|---|
| Compile with `core-v0.2.0` pulled by git | 0 errors |
| The whole prologue in the Windows build, by itself (`-newgame -autoplay`): English, boy, child mode | Every step to the ending card, 0 exceptions |
| The same in Arabic, girl, explorer mode; and Arabic, boy | Every step, 0 exceptions; feminine forms throughout for the girl |
| FPS, globe, 1280 x 720 (Fast) | **278-306** |
| FPS, home, 1280 x 720 (Fast), whole prologue (about 7 minutes) | **94.4** average (lowest 10-second stretch 73.3) in English; **88.7** (71.8) in Arabic explorer mode |
| Screenshots | `docs/screenshots/m1a-*`, `m1b-*`, `m1c-*`, `m1d-*` (`-en`, `-ar-girl`, and `-ar` for the boy where the Arabic differs) |

New review items: R7-R9, H7-H13, S4, S5, and L1 extended (`NEEDS_REVIEW.md`).

Known issues:
- The player stands by the table through the whole scene and does not walk; the camera moves between views. The
  people are the core's figures, simple shapes.
- The letter is in Amiri italic, not a real handwriting typeface.
- The core's buttons on the paper pages look grey (as in Rihla).
- Nana's photo is the evening view of the Dome drawn by Rihla's builder, not a photograph.
- Where many home cities sit close, some names show only under the pointer.
- On this PC the import worker crashed once on DirectX 12 and froze the editor; `m_DesiredImportWorkerCount` is set to
  0 in `unity/UserSettings/EditorUserSettings.asset` (not in git), as in Rihla's `docs/ENGINE_SETUP.md`.

Next: the family play-test before M2 (the roadmap's ◆), then Chapter 1, Where I Am.

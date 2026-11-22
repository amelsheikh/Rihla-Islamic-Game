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

Next: M0d (the report to the owner), then M1a: spin the globe and pick a home city.

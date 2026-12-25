# Demolition Men — Roadmap to v1.0

**Status:** in progress · written 2026-10-16 from a full pass over the code, scenes and prefabs ·
updated 2026-10-17 after the overnight build (M3, most of M6, phones + TV, ads seam) ·
re-planned 2026-10-20 around a **Google Play release in January 2027** (§4 R1–R5; marketing
in `marketing.md`)
**Supersedes:** the project-level parts of `building-destruction-design.md` §6 (its
destruction-specific phases are folded in below).

---

## 1. The game

One or two Demolition Men walk a level from left to right, from start to finish. The goal is
to **destroy as much as possible in as short a time as possible**, with fists, tools
(axe, wrecking ball) and utilities (dynamite and similar). When a player first reaches a
threshold, the camera starts scrolling right and keeps going. A player who falls behind the
left edge has **3 seconds to get back in** before they're out. When players climb, jump or
drop, the camera zooms so that **both players stay in frame**.

What makes it more than a beat-'em-up against walls is the support-graph destruction:
buildings collapse when they lose their path to the ground. **The best players read a
building and hit its weak point**, so the scoring and the level generator should both
reward that.

**Tone: "you're a badass".** Think Broforce and Duke Nukem: over-the-top, loud and swaggering,
with a grin. Music is guitar-driven hard rock and metal (not funk, jazz or cute chiptune).
Hits and blasts are big, and the UI shouts in stencil type. Music, sound, art, store text and
clips all follow this.

---

## 2. Current state (2026-10-20)

The game plays start to finish on PC and in the editor's phone simulator. M0–M4 are built,
most of M6 is built, and online co-op has its code in but hasn't been played between two
devices over the internet yet.

### 2.1 Built

| Area | State |
|---|---|
| Core loop | 3-2-1 start with the crew running in from the left (generated levels), scrolling camera with a 3 s out-of-bounds grace, finish line with last call, timer and par, scoring with collapse credit and a chain multiplier, 0–3 stars, results screen, co-op rejoin and Resurrect. |
| Destruction | Support graph, collapse on detach, stress and overload crumble, rubble that falls again when its footing goes, glass, back walls that crumble with their cells, blasts (TNT, gas tanks) that hurt and throw players. |
| Content | 3 themes (Town, Port, Neon) × 4 campaign levels, a daily seed, the tutorial. Buildings and levels are generated from JSON + seed and validated (they stand, have weak points, every jump is passable); street props and decor. |
| Players | Fists, axe, wrecking ball, dynamite, headbutt; pickups; skill-shop upgrades. |
| Meta and menus | Save file, unlocks, shop, settings, pause, title, join screen, level select, quit popup. |
| Phones | Touch controls, safe area, landscape lock, IL2CPP ARM64, a sprite atlas per theme, pixel-art import settings. |
| Ads | AdMob on Android (2026-10-22): an interstitial between runs and the rewarded 2x cash behind the `IAdService` seam with a pacing policy, UMP consent, a PRIVACY button in Settings; test ads in development builds. |
| Online | O1 done; O2 code in (NGO over a WebSocket relay, join codes in `OnlineView`, the host plays on when the client leaves); the relay runs on the VPS behind TLS (`wss://relay.oeds.space/ws`). |
| Tooling | Editor-free compile and 213 model tests, level previews, Building and Level Labs, the bot playtester, the art pipeline, the content-pipeline agents. |

### 2.2 Left before a Play release

| Area | What's missing |
|---|---|
| Android build | Player Settings done (2026-10-22): `com.ogeegames.demolitionmen`, OG Studio, 1.0.0, target API 36, category Game, internet required, R8 minify for release, managed stripping Medium, the adaptive icon from `Assets/Brand/`. Build entry point (Tools ▸ Demolition ▸ Build), profile saved when the app loses focus, unused packages out. Missing: an upload keystore (**you**, R1). Never built, installed or profiled on a phone. |
| Play account | None yet. A new personal account must run a **closed test with 12+ testers for 14 days** before it may publish to production. |
| Ads | The plugin's Android dependency resolution in the editor and a first test on a phone (`monetization.md`, What's left). The privacy policy is live and the AdMob consent message is published. |
| Online | O2 passed its first play test (2026-10-22: phone host on Wi-Fi, editor client, through the VPS relay: join code, level load, poses, hits and score both ways, the host playing on after the client left). Left: a phone-to-phone test and mobile data, the rest of O3 (a WebGL build on itch.io; phone, PC and browser joining each other), O4: a phone sent to the background mid-run is handled on both sides (tried 2026-10-22); left to try on a device: the relay down, a version mismatch, a hidden browser tab; a soak test with the bot driving both players. |
| Legal and store | Privacy policy, Data safety form, content rating, target audience, ads declaration, EU trader status, store listing text and graphics, trailer. |
| Audio | A track per theme and synthesised break and collapse sounds are in, with every source in `Credits.txt`, except `OOF Sound` (player hurt): its source is unknown. |
| Polish | Crack overlays, tuning (scroll speeds, upgrade costs and cash rate are first guesses), a phone-first first five minutes. |
| Performance | The worst collapse was never measured on a phone; composite debris (design doc Phase 2) isn't built. |
| Marketing | Nothing yet: no accounts, clips, press kit or community. Plan: `marketing.md`. |

---

## 3. What v1.0 is

**v1.0 is the Google Play release for Android phones and tablets (landscape), in January
2027** (D20).

**In scope**
- Everything in §2.1: the campaign (3 themes × 4 levels), the daily seed, the tutorial, the
  skill shop, solo and local co-op (a gamepad per player on a phone or tablet).
- **Online co-op at launch** (D4): two players on two devices through the VPS relay with a
  join code. The WebGL build on itch.io joins the same games, so a friend without the app
  can play along in a browser.
- Ads (an interstitial between runs, the rewarded 2x cash) with consent.
- The audio, polish and performance work in R2.

**Out of v1 (updates after launch, §4 After launch)**
- The remove-ads purchase, bonus objectives, the cosmetics shop, ranked dailies with
  verified scores (`ranked.md`), Theme 4 and more from the content pipeline (M5), endless mode, a level editor.
- Other stores and platforms: iOS (needs a Mac and $99 a year), an Android TV listing, PC on
  itch.io or Steam. The code already runs there; the release work for them waits.

---

## 4. Milestones

Sizes are relative: **S** ≈ a few sessions, **M** ≈ 1–3 weeks part-time, **L** ≈ 3–6 weeks.
The art-pipeline tooling in M4 is Python-only, so it can **run in parallel** with M2 and M3.

```
M0 ✅ ─▶ M1 ✅ ─▶ M2 ✅ ─▶ M3 ✅ ─▶ M6 (the rest folded into R1–R2)      M4 ✅ (in parallel)

R1 Android build ─▶ R2 Release candidate ───────────────────────▶ R5 Launch ─▶ updates (v1.x, M5)
  20 Oct–1 Nov        2 Nov–13 Dec                                  week of 11 Jan 2027
                  └▶ R3 Closed test (from 16 Nov, 14+ days) ─▶ R4 Store listing + run-up (Dec–Jan)
```

The release milestones R1–R5 follow M6 below; who does what is marked **You** (only the
account holder can) and **Agent**.

### M0 — Stabilize (S) ✅ 2026-10-16
- ✅ Commit the migration in logical commits, then merge the branch into `main`.
- ✅ Delete the stale `Demolition Men/Demolition Men/` copy; stop tracking `Logs/` and
  `UserSettings/`.
- ✅ Remove dead code (`PointsScript`, `Tutorial.cs` until it's rebuilt in M1).
- ✅ Update design doc §2/§3 (they described `SimplePlayerController`).
- ✅ MVC convention and folder layout recorded in `CLAUDE.md`.
- Moved to M4: sprite pixels-per-unit. Changing legacy sprites would rescale existing
  prefabs for art that M4 replaces; the M4 import rules enforce 32 px/unit on new art.
- **Done when:** `main` compiles from a fresh clone, EditMode tests pass, and Level 1 plays.

### M1 — Core loop complete (M/L) — ✅ built, awaiting a hands-on playtest
The described game, playable start to finish with today's content. Code lives in
`Scripts/Demolition/Run/` (see the Run loop section of `CLAUDE.md`).
- ✅ **`RunController`** + `RunState` model: `Countdown(3-2-1) → Playing → Finished | Failed`,
  timer, controls locked during the countdown; in generated levels the players run in over the
  start's run-up meanwhile and reach the spawn at GO at full speed (the Tutorial starts standing). `EndMenu`, `ScoreManager`, `GlobalVariables`
  and `Score` are gone; menu choices go through `Session`.
- ✅ **Finish line** (`FinishLine` in `levelPart_End`). The run finishes when all living
  players have crossed; a 5-second "last call" starts when the first one crosses.
- ✅ **Camera v2** (`ScrollCamera`, replaces `CameraMovement` + `cameraSpeed`)
  - Out-of-bounds from `ScrollEdge`, in world units: left of the edge, which is the left of the
    screen (or down a pit) starts a **3-second countdown**, shown as the warning sign pinned to
    the left edge at the player's height. Getting back in cancels it.
  - The front player pushes the edge at 70% of the view's 32 units (D27); the first push starts
    the auto-scroll. Fixes the speed-up stacking bug.
  - Framing keeps the authored ground at the bottom and zooms out for jumps; a player below
    the ground (sewer) lowers the bottom edge. Explicit per-segment camera rails move to M3,
    where level specs can carry them.
- ✅ **Co-op elimination (D1).** Out when the countdown runs out or health hits 0. First
  time: rejoin next to the partner after 5 s, −500 points. After that: out until the partner
  collects a Resurrect. The run fails when no player is alive. Solo: out ends the run.
- ✅ **Scoring v2** (`RunScore`, fed by `DestructionEvents`): points per material (glass 5 …
  support 40), collapsed blocks credited to whoever destroyed the support, chain multiplier
  `×(1 + n/20)` capped at ×3, speed bonus ×1.5 at ≤60% of par down to ×1.0 at par, grade
  S/A/B/C from level-wide destruction (80/60/40%).
- ✅ **HUD:** timer, par, destruction %, per-player score/health/weapon/dynamite/free-life,
  rejoin and out status, out-of-bounds warning, 3-2-1/GO!/last call, score popups.
- ✅ **Results screen:** grade, time vs par, points per player, speed bonus, total;
  Retry / Menu (Next and Hub arrive with M3/M6).
- ✅ **Pickups** (`Scripts/Demolition/Pickup/`): axe (25 hits), wrecking ball (20), dynamite
  (+2, carry max 9), Resurrect (co-op only; stays put unless the partner is out). Weapons
  lose a hit per landed swing and fall back to fists; players carry an inventory and cycle
  it with LB/RB or Q/E (1/2/3 hotkeys are debug-build only). Pickups fall when their roof
  collapses. Each level part has a `PickupSlot` rolling a weighted random pickup
  (shortcut until M3 places them from the level spec).
- ✅ **Join screen** (`Menu/Controller/JoinScreen`, `Menu/View/JoinView`): Play opens a lobby
  where any keyboard or gamepad joins with A / Space, leaves with B / Esc, and continues with
  Start / Enter. Joined devices go to `Session`; each player then reads only their own
  device (keyboard + one gamepad works). Replaces the single/co-op and keyboard/controller
  menu steps. Starting a level directly in the editor keeps the default input.
- ✅ **Tutorial** rebuilt: `TutorialPrompt` markers each start a stretch whose sign travels
  over the front player and then stays at the next marker as a boundary post (move/jump,
  smash + axe, supports, dynamite, keep up, finish), with the buttons of the devices in use. An axe and dynamite sit where the hints teach them, the camera
  scrolls slower (0.9), par is 90 s, and the results screen's NEXT goes to Level 1. **2026-12-25:**
  two steel gates teach the moves by doing them (Oeds): the first opens only for TNT, the second,
  past the tower, only once a player has fired their action. Out of sticks there, another crate
  drops, the meter stays full and the camera waits, so nobody gets stuck.
- **Done when:** a 3-minute Level 1 can be finished solo and co-op. You can lose by falling
  behind, recover inside 3 seconds, and see a grade. A weak-point collapse visibly
  outscores grinding the same blocks.

### M2 — Procedural buildings (M) — ✅ 2026-10-17
Design in §5.1. Built on **today's sprites**. Code in `Scripts/Demolition/Generation/`.
- ✅ `BuildingSpec`, `BuildingGrammar` (storeys, walls with windows and a door, slabs with
  stairwells, interior supports, setbacks, roof, chimney), `BuildingValidator`,
  `BuildingBuilder`, `GeneratedBuilding` slot, `Pcg32`.
- ✅ The validator replays each ground-level block's destruction on a fresh
  `BuildingStructure`, including overload crumble (weakest first, only crumbles that happen
  within 3 s count). Its predictions match play within a few percent.
- ✅ **5 Town archetypes** (`Assets/Content/Town/Archetypes/*.json`: shack, rowhouse,
  apartment, warehouse, tower) and the `TownTileset` (object-set sprites).
- ✅ **Building Lab** (Tools ▸ Demolition ▸ Building Lab): seed browsing with weak points
  tinted red, metrics, bake to prefab (auto-scans to the same cells), validate 1,000 seeds,
  contact sheet PNG. Static entry points for agents/batch (`BuildingLab.ValidateAllCli`).
- ✅ EditMode tests: 200 seeds per archetype stand and hit targets, same seed → same hash,
  seeds vary, validator unit cases.
- ✅ Result: 0 failures over 1,000 seeds for every archetype, 0.1–4 ms per building.
  Level 1's building slots grow a generated building half the time (shortcut in the legacy
  `BuildingGenerator`; generated buildings never grow into a standing neighbour).
- Deferred to M4: autotiled edge variants (the tileset has one sprite per kind; variants
  slot in per entry when the art pipeline makes them).

### M3 — Procedural levels (M) — ✅ built 2026-10-17, awaiting a hands-on playtest
Design in §5.2. Code in `Scripts/Demolition/Level/` (see the Levels section of `CLAUDE.md`).
- ✅ `LevelSpec` (JSON), `LevelGrammar` (pacing tokens: start, street, cluster:n,
  islands:n, tower, gap, hill, plateau, sewer, gate, breather, finish), `LevelLayout`, `TraversalValidator` (replays
  the player's jump physics; the grammar re-rolls derived seeds until it passes).
- ✅ `LevelBuilder`: ground tilemap up front, buildings/pickups/finish streamed in per
  segment ahead of the camera and despawned behind it. The **Level scene** holds only
  `LevelBootstrap`, which assembles the level from `Resources/GameConfig`. Replaces
  `TerrainGenerator` (it went with Level 1 and its level parts on 2026-10-22).
- ✅ **Bot playtester:** `BotPilot` drives a player through `ScriptedInputSource`;
  `BotRunTests` (PlayMode) plays every campaign level to the finish. Par is now derived
  from the course (time the auto-scroll takes from spawn to finish), not calibrated by hand.
- ✅ Campaign: Town levels 1–4 (`Content/Town/Levels`), level select with unlocks, and a
  **daily seed** that reuses a campaign level's pacing.
- ✅ Level Lab (Tools ▸ Demolition ▸ Level Lab): preview, validate 100 seeds, play / play with bot.
- **Still to check in the editor:** the bot finishes all levels; 60 fps through the
  biggest collapse on a mid-range phone.

### M4 — Art pipeline (L, can start alongside M2) — ✅ built 2026-10-17
Built: `tools/artpipe` (master palette, procedural tile generators, normalizer, QA with
contact sheets, `unity_theme.py` writing tiles/tileset/theme assets), the
`ContentSpriteImporter` AssetPostprocessor, and two themes made with it — **Port** and
**Neon**, 17 sprites each, 4 archetypes and 4 levels each. Since then: street props and
dressing, back walls, and one SpriteAtlas per theme written before every build
(`Editor/Atlases/ThemeAtlasPrebuild`); the legacy pixel-art textures import point-filtered and
uncompressed like the generated ones. Not yet: autotile edge variants.

Art and level review, 2026-10-17 (`content-work/levels/*.png`, drawn headless by
`tools/artpipe/level_preview.py`):
- Generated buildings showed the sky through every room, so they read as scaffolding.
  Now each theme has a back wall (`interior`, `interior_top` with the ceiling's shadow)
  that `BuildingInterior` draws behind open and see-through cells; a piece crumbles when
  the block cell it hangs from goes. Since 2026-10-24 it also shows through the windows
  (the separate room behind the glass, Town's and Neon's, read as a desert sunset).
- Town's tileset borrowed object-set sprites that didn't fit: pre-cracked rebar slabs as
  concrete, a pole as the door, a log as the beam, a brick corner as the chimney, darkened
  brick behind the glass. The pipeline now draws those (plus wood siding, floors, the room
  behind the glass and the back wall) in the object set's ramps; the red brick, brown
  trusses, glass columns and supports stay hand-drawn.
- Levels were mostly flat street with 4–9 buildings: long walks, buildings always on the
  street. New segments `islands:n` (a pit and a landing strip between buildings) and
  `plateau` (a building on high ground); weapons spawn just before a building; every
  campaign level uses them (more buildings and cells in most levels).
- Street dressing (same day): clusters are terraces (wall to wall); breakable props
  (crate piles, cars, rows of gas tanks that set each other off, Port containers) and
  cosmetic decor (lamp posts, fences that join neighbouring buildings, hedges / tyres /
  bags, bins, signs), all generated per theme.
- Art pass 2 (2026-10-22): a sky per theme (dithered gradient the clear colour continues,
  clouds / stratus / stars, a sun or moon glued to the camera), corner trim on every
  building edge (Town quoins, Port steel posts, Neon neon pilasters; `BuildingSpec.EdgeOf`
  + tileset `left`/`right` lists), pillow brick in the object set's look (Town's walls are
  now generated too, with corners; its trusses, glass columns and supports stay
  hand-drawn), precast panels (Neon), back walls with one look per storey and pictures,
  shelves, posters, pipes, clocks and boards on some room cells, window variants (blinds,
  boarded up), roof props as chimney variants (water tank, AC unit, vent, neon sign box),
  decor variants (sign faces, hydrant, cone, post box, pallets), Town pavement over soil.
  Levels: `terrace:n` (one archetype at one size, a continuous roofline) and `yard:n`
  (a lot of breakables), two archetypes per theme (shop, townhouse; silo, cannery; arcade,
  hotel), every campaign level re-paced with hills, yards and terraces and its own
  archetype subset.
- Still open: set pieces (cranes, billboards), gable roofs and awnings (riders), ground
  tile variants (manholes, drains).

Original plan (design in §6):
- Style-bible schema, procedural tile generator, normalizer, QA and contact sheets.
- Unity `AssetPostprocessor` enforcing import settings.
- Proof: **re-skin Theme 1 (Town)** from the existing art as the anchor, then make
  **Theme 2** with the pipeline.
- **Done when:** a Theme 2 tile set, props and parallax background pass QA and look like
  the same game as the demolition man sprite.

### M5 — Agentic content pipeline (L) — roles written 2026-10-17; moved after launch
Not needed for v1: the campaign's 12 levels exist. After launch it makes the content
updates, Theme 4 first (§4 After launch).

The five roles exist as Claude Code subagents in `.claude/agents/` (theme-director,
architect, artist, level-designer, integrator), each ending in validators it can't argue
with (`tools/unity-check/check.sh`, `tools/artpipe/qa.py`). Not yet run end to end on a
Theme 4 pitch, and no workflow script chains them.

Original plan (design in §7):
- Agent roles, artifacts, validators runnable from the command line, human gates.
- Run it end to end to produce **Theme 3** with almost no hand work. Then use it to fill
  the 3 × 3–4 campaign.
- **Done when:** one pitch sentence becomes a playable, reviewed theme PR.

### M6 — Meta, juice, ship (M/L) — partly built 2026-10-17; the rest folded into R1–R2
Built: JSON save in `persistentDataPath` (`Meta/`), unlocks in campaign order, the **skill
shop** (power, hard hat, boots, TNT belt, tool grip; cash = score / 25 (was / 4, then / 10, until playtests on 2026-10-27), x1.25 for a
finish), settings (volume, music, screen shake, effects, quality tier, HUD size, touch controls mode/size/opacity),
code-built pause menu, results with cash and best-result badges, screen shake by collapse
size, hit-stop, dust, pooled particles. **Decision change:** the level select is a menu
overlay (`LevelSelectView`) instead of walking the hub — it has to work with a thumb on a
phone and from a sofa with a gamepad. The unused hub scene was removed on 2026-10-22; git
history has it if a "home base" comes back.
Still open from the list below: crack-overlay damage states, material break sounds and a
music track per theme, composite debris, builds and store assets (all in R1–R2). Rebinding
and resolution settings are PC-only and wait for a PC release.

Original plan:
- Hub as level select (TV = theme/level select, door = start), unlocks by grade, JSON save in
  `persistentDataPath`.
- **Skill shop** in the hub (D6): run score is banked as cash and spent on upgrades, saved
  with progress. Start with tuning values the player scripts already expose:
  `PlayerCombat.damageMultiplier` and `DynamiteCount`, `PlayerHealth.maxHealth`,
  `PlayerMotor.maxSpeed`. Reuse the unused `Canvas_Skillshop` prefab where it fits.
- Juice: screen shake scaled to collapse size, hit-stop on heavy hits, dust clouds,
  crack-overlay damage states, material-specific break sounds, a music track per theme.
- Perf: merge large detached islands into one composite body (design doc Phase 2); profile
  the worst collapse.
- Settings (volume, rebinding, resolution, screen-shake toggle), Windows build, store page
  assets (the art pipeline can make key art).

### R1 — Android build on your phone (S) — 20 Oct – 1 Nov 2026
**You**
- Create the Play Console account (personal, $25) and finish the identity verification; it
  can take a few days.
- Choose the **package name** (e.g. `com.<you>.demolitionmen`) and the developer name (D22).
  The package name can never change after the first upload.
- Create an upload keystore and keep two backups. Play App Signing holds the real signing
  key; a lost upload key means a key-reset request before the next update.
- Install Android Build Support with SDK platform 36 through Unity Hub.

**Agent**
- Player Settings: package name, company, version 1.0.0 with a versionCode raised on every
  build, target API 36, minimum API 25 (as now), application category **Game** (Android 16
  leaves games out of its large-screen orientation override, so landscape stays locked on
  tablets), Internet Access *Require*, IL2CPP ARM64 (already set).
- Size: R8 minify for release, managed stripping *Medium*. Aim for a download under ~50 MB.
  ✅ Unused packages removed on 2026-10-22 (nothing used them): ProBuilder, AI Navigation,
  Timeline, Multiplayer Center, Version Control, and the 2D feature set's Sprite Shape, PSD
  Importer, Aseprite Importer, 2D Animation, Tilemap Extras and Pixel Perfect.
- An adaptive app icon from the art pipeline; the splash screen without the Unity logo
  (allowed on Unity Personal since Unity 6).
- A build entry point (Tools ▸ Demolition ▸ Build ▸ Android AAB, plus a batch method) that
  reads the keystore passwords from environment variables and writes the AAB.
- Save the profile on `OnApplicationPause`: Android can kill a backgrounded app without
  quitting it.

**You** first: the URP editor steps in `rendering.md` (D26), so the profiling below measures
the renderer that ships, with Settings ▸ EFFECTS on and off.

**Done when:** the AAB installs from the Play **internal testing** track on your phone and
plays a full level, and the worst collapse holds ~60 fps in a development build (Profiler
over USB), or the cheapest fix is known (a lower falling cap on phones, composite debris).

### R2 — Release candidate (M) — 2 Nov – 13 Dec 2026
Ads and the privacy policy come first: the closed test (R3) can't start without the store
declarations that depend on them.
1. **Ads and consent** (first week): the Google Mobile Ads (AdMob) Unity plugin with its UMP
   consent form (D23), an AdMob adapter behind `IAdService`, test ads in development builds,
   a **Privacy options** button in Settings for EEA/UK players. Steps: `monetization.md`.
2. **Privacy policy** page (on the VPS next to the relay, or GitHub Pages): what the ad SDK
   collects, consent, the relay seeing IP addresses, no accounts, the save file staying on
   the device, a contact address.
3. **Online**, O2–O4 in `multiplayer.md`:
   - play tests between two phones and between a phone and a PC;
   - the WebGL build on itch.io, and a phone on mobile data, a PC and a browser tab joining
     each other through the relay already on the VPS;
   - a backgrounded or locked phone, timeouts, the relay down;
   - a **version check**, so a store build and an older itch build refuse each other with a
     message instead of desyncing.
4. **Audio**: break sounds per material, a collapse rumble, prop and gas-tank blasts, a music
   track per theme. Use CC0 or bought licences and record each source and licence in a
   credits list; replace anything whose origin is unknown. A credits screen in Settings
   (it also names the Black Ops One font, SIL OFL).
5. **Feel and the first five minutes on a phone**:
   - crack overlays (three stages, from the art pipeline);
   - the phone letterbox: decided (2026-10-24), full screen everywhere with the HUD drawn over the level;
   - tune scroll speeds, upgrade costs and the cash rate from closed-test feedback;
   - touch glyphs in the tutorial prompts;
   - from app start to the first falling building in under a minute. Built 2026-11-17 as the
     cold open (`hit-plan.md` §5.1 F4): a brand-new profile skips the title and the lobby and
     starts at the Tutorial's painted weak point, where the first collapse comes about a second
     after the scene appears plus the player's press (five seconds with no press). Not yet seen
     in the editor or timed on a phone, where the scene's loading time is the rest of it;
     `GameConfig.coldOpen` turns it off. Off since 2026-12-25 (Oeds, first phone test): a new player
     starts at the title and the menu, and picks the Tutorial or level 1 on the first PLAY.
6. **Clip mode** for marketing: hide the HUD, 9:16 framing, slow motion. Built 2026-10-23
   as an editor tool that records shot files by script (Clip Lab, `tools/media/media.py`,
   `store-media.md` §3); not yet run in Unity.
7. **Pre-launch report**: Play runs every closed-track upload on real devices for free. Fix
   every crash it finds.

**Done when:** a release-signed AAB with test ads, consent and online play through the VPS
passes the pre-launch report with no crashes, and closed testers finish the campaign.

### R3 — Closed test (12+ testers × 14 days) — start by 16 Nov 2026
- Before the first closed release, Play wants the app content declarations: privacy policy
  URL, ads, content rating (IARC questionnaire), target audience (13+, so not the Families
  program), Data safety, app access, and a basic store listing. Do them in the week of
  9 Nov; they can be improved later.
- **You:** recruit 20+ testers (friends, family, colleagues, the tester call in
  `marketing.md`). 12 must stay opted in for **14 days in a row**; the spares cover
  drop-outs. Prefer people who will play: when you apply for production, Google asks what
  testers did and what you changed.
- Ship updates during the test. Ask testers three things: what was confusing, what was fun,
  would you keep it installed.
- **You:** after 14 days, apply for production access on the Play Console dashboard. Google
  says the review usually takes up to 7 days. Target: access by about 10 Dec.

**Done when:** production access is granted.

### R4 — Store listing and run-up — 1 Dec 2026 to launch
- The listing: title (30 characters), short description (80), full description, icon
  512×512, feature graphic 1024×500, 4–8 landscape screenshots with a caption each, and a
  30–60 s trailer on YouTube. The art pipeline and the clip mode make most of these
  (shot list, captions and the recording plan: `store-media.md`).
- **You:** EU trader status, a self-declaration under the Digital Services Act; earning
  money through ads points towards trader, and a trader's address, e-mail and phone number
  appear on the store page. Settle which address may be public (a business address or a
  P.O. box service) before you declare (D24). KVK registration is a separate, Dutch question
  (`monetization.md`).
- **Pre-registration** as soon as production access is granted: a "notify me" page that
  every clip and post can link to before launch.
- The press kit page and the outreach list (`marketing.md`).

**Done when:** pre-registration is live with the trailer, and the press kit is up.

### R5 — Launch — week of 11 Jan 2027
- Production release with a **staged rollout** (20% → 50% → 100% over a few days) while
  watching Android vitals: Play shows apps less when the user-perceived crash rate is over
  1.09% or the ANR rate over 0.47%.
- Launch week as in `marketing.md`: posts, press e-mails, the small paid push.
- Reply to every review in the first month; fix-only updates go out within days.

**Done when:** the rollout is at 100% with vitals under those thresholds.

### After launch (v1.x)
An update every 2–4 weeks keeps the listing fresh and gives the clips something new to
show:
- **v1.1:** fixes from launch; the **remove-ads purchase** (Unity IAP on Play Billing, needs a
  payments profile; *code in 2026-10-27: the shop's REMOVE ADS; left: the Play product and a
  phone test, `monetization.md`*); a share button that sends a join code with the store and
  itch links.
- **v1.2:** **bonus objectives** and the **cosmetics shop** (below): goals that make the 12
  levels worth playing again, and a lasting use for cash, so the rewarded 2x cash still means
  something once the five upgrades are maxed.
- **v1.3:** **Theme 4** through the content pipeline (M5), first run end to end on one pitch.
- **Ranked dailies** (`ranked.md`, built 2026-10-28; left: the PlayMode check, the deploy, the
  privacy policy online and Play's data safety form): one level a day for everyone, a solo
  and a co-op board, no upgrades in ranked; the device sends a log of the run and our server
  replays it with the game's own models and scores it, so only runs the rules allow get on.
  They come before the looks: a look is worth buying once people other than your partner
  see it (on the boards and the ghosts). Store listings translated for the top countries.
- Later: an Android TV listing, PC on itch.io or Steam, iOS, endless mode, a level editor.

#### Bonus objectives (v1.2, S/M) — ✅ built 2026-10-27, awaiting a playtest
*As built:* `Run/Model/Objectives` with six kinds (WRECK 90%, 12+ BLOCKS IN ONE COLLAPSE, FISTS
ONLY (two weapon hits free, since a pickup lands in hand unasked; no dynamite at all), NO
DYNAMITE, NOT A SCRATCH, BEAT PAR), 150 cash each once; shown in the level select, the
pause menu (struck through once out of reach this run) and the results. Changed from the plan:
the collapse job counts a cascade (a collapse plus the crumbles within 3 s), because on the
early levels no single collapse brings down 20 cells while every cascade reaches 16
(`LevelGenerationTests` checks it on 10 seeds per level); with a fixed target every kind is
possible on every level, so no level analysis picks them. The look for a full sheet waits for
the looks. Left: playtest and tune the cash.

Every level gets a job sheet of three bonus objectives on top of its stars, shown in the level
select and ticked off on the results screen.
- Kinds, all judged from what a run already counts (`RunScore`, `DestructionEvents`,
  `PlayerHealth`): bring a building down in one collapse, a destruction share (e.g. 90%),
  fists only (no weapon pickups), no dynamite, no damage taken, a chain multiplier reached,
  a finish within par.
- Picked from the level's own seed (Pcg32), so a level always has the same sheet, and only
  objectives the level makes possible: "one collapse" needs a building whose weak point brings
  down enough (`BuildingValidator.WeakPoint`). A campaign level can pin its sheet in its JSON. The
  daily gets a new sheet every day.
- Model: an objective kind and target, judged by a pure check over a run summary
  (EditMode-tested); the objectives done saved per level in `LevelRecord`.
- Reward: cash once per objective; all three on a level unlocks a look from the cosmetics
  shop, which ties the two together.
- Online co-op: the sheet is the crew's, judged on the host like the score.
- Measure against the closed test's baseline: replays per level and the share of runs that
  tick at least one objective. Keep it if replays per level rise by about half (an estimate,
  to be set from the baseline); take the sheet off the results screen if players ignore it.

#### Cosmetics shop (v1.2, M) — started 2026-10-27
*As built:* actions cost cash (the burp free; prices are first guesses), `Meta/Model/Looks`
(how a look is had, owning, wearing per player, saved), the LOOKS screen, the supporter's look
tied to REMOVE ADS. Since 2026-10-30 looks are separate items in five slots, worn in any mix,
one per slot per player: 37 items in `Resources/Looks.json`.
- OUTFIT (11): trousers and shoes.
- SIGN (16): five recolours of the player's own sign, nine other traffic signs as heads (no
  entry, give way, priority road, 30 zone, parking, no parking, railway, and each player's sign
  for the other), and two more recolours, one for 12 full job sheets and one with REMOVE ADS.
- CHAIN, BRACELETS (3 each): silver, gold, ice / leather.
- TATTOO (4): hearts on the arms, an eagle on the chest, both.
Most are for cash ($1,500–6,000). FOREMAN, SITE LEGEND, the ICE CHAIN and the VIOLET SIGN come
with full job sheets; SUPPORTER and the GOLD SIGN come with REMOVE ADS.
How it works:
- Colours are a palette swap applied while the game runs (`Meta/View/LookSkin`, once per set of
  items on the CPU), so they work in either pipeline and need no extra sprite sets.
- The accessories are overlays drawn by `tools/artpipe/accessories.py` at spots set by hand per
  frame (`content-work/looks/anchors.json`).
- The signs are pixel art from `tools/artpipe/heads.py`. Each is turned and placed per frame where
  the old sign was, behind whatever was in front of it.
- Online a player's items go as one packed int in `NetPlayer`.
- `tools/artpipe/looks.py` draws them all to review.
*Left:* new shapes on the body (hats, vests), which need drawn or generated frames for every pose;
prices after the closed test; looks on the boards and ghosts (ranked K6).

A LOOKS tab in the shop next to the upgrades and ACTIONS. Looks only, never stronger, so
online co-op and the stars stay fair.
- Crew skins: separate items per slot (outfit, sign, chain, bracelets, tattoo), worn in any mix,
  for the animator's sprites and every action frame (built: `LookSkin`, the overlays, the signs).
- Effects: dust and debris colours, explosion styles, the look of the TNT.
- Prices in cash; a few looks only from completed job sheets, and one exclusive skin in a
  **Supporter pack**: the v1.1 remove-ads purchase bundled with it.
- Actions cost cash too (all but the burp), so cash keeps a use after the upgrades are maxed.
- Saved in `SaveData` like `actions` (owned looks, the look each player wears); online the
  look goes with `NetPlayer`'s kit, so the partner sees it.
- Not for money: themes (they would split who can play online together) and upgrades (pay to
  win, and it breaks the stars).
- Measure against the closed test's baseline: how often players take the 2x cash offer after
  the first theme. Keep it if that rate stops falling once the upgrades are maxed; if it
  keeps falling, there are too few sinks or they cost too much.

---

## 5. Procedural generation design

**Principle: generate data, not scenes.** Generators turn a JSON spec plus a seed into a
`BuildingSpec` / `LevelSpec`, which is validated by pure code and then instantiated. Agents
and people edit specs, never prefab or scene YAML. Because the output is deterministic, a
level is fully described by `{specId, seed}`. That gives shareable daily seeds for free and,
later, netcode that only replicates the seed and the destroyed cells.

### Code layout
Feature folders inside the `Demolition` assembly, split by MVC layer (no separate asmdef):
```
Assets/Scripts/Demolition/Generation/
  Model/      Pcg32, BuildingArchetype (JSON), TileKind, BuildingSpec, BuildingGrammar,
              BuildingValidator; later LevelSpec, LevelGrammar, TraversalValidator (M3)
  View/       BuildingTileset (ScriptableObject: TileKind → sprites)
  Controller/ BuildingBuilder (spec → blocks); later LevelBuilder
Assets/Editor/Generation/           Building Lab window + -executeMethod entry points
Assets/Content/<theme>/             Archetypes/*.json, <Theme>Tileset.asset; later levels/*.json
tools/artpipe/                      Python art tooling (see §6)
```
Specs are JSON read with `JsonUtility`; tile names are strings parsed to `TileKind`, so no
extra JSON package is needed. ScriptableObjects hold only the asset references JSON can't.

### 5.1 Buildings: grammar → validate → build
1. **Massing.** The archetype picks width, floors and floor height, plus optional setbacks,
   an L-shape, or a tower on a podium.
2. **Skeleton.** A foundation row (anchors), `Support` columns every *k* cells, floor slabs
   every *h* rows.
3. **Envelope.** Walls, then window rhythm (Glass) and doors at ground level. This uses the
   window rules `DemoBootstrap` already proved: no wall cell may rest on a pane.
4. **Roof.** Flat cap, gable (45° rider planks, like the hand-made roofs), or a prop such as
   a water tower or billboard.
5. **Interior.** Stairs and platforms so players can climb, plus a background wall made of
   `bg` riders.
6. **Decor riders.** Signs, AC units, awnings, antennas. They're cosmetic and fall with
   their host block.
7. **Validate and score.**
   - Every cell is supported at spawn, and the baseline overload stays under
     `overloadTolerance`.
   - **Weak-point profile:** for each structural cell, how many cells detach if it alone is
     removed (a what-if `RemoveCells` on a cloned structure; `BuildingStructure` needs a
     `Clone()`).
   - The archetype sets targets, e.g. "1–3 weak points that each drop 30–80% of the
     building". This is the knob that keeps generated buildings *fun to demolish*, not just
     standing.
8. Failures retry with the next seed offset, a bounded number of times.
9. **Weak point up high (D29).** An archetype with a `shape` is built to it instead of storey on
   storey, and the validator wants no weak point in the bottom two rows: it stands on keys up
   high, which bring it down together. `pillar` looks like any building from the street: a ground
   floor with solid walls, a door at each end, supports every few columns and a full slab over it;
   an open storey with a window in each wall and two pillars, one in each half, holding up the
   storeys above. What stands on them is carried by nothing straight under it, so it never
   strains: either pillar holds it all, and it falls once both are gone. No single hit brings it
   down; a player climbs in at the window and takes out both (or throws dynamite in between).

Visually, each block picks its sprite variant from a **4-neighbour mask** within its
material (edges, corners, caps), so generated walls read as authored. Gameplay materials
stay the 5 `BlockMaterial` values. A theme maps its own looks onto them; for example,
"concrete" can use Brick stats with a concrete tile set.

Example archetype (`Assets/Content/town/archetypes/rowhouse.json`):
```json
{
  "id": "town.rowhouse",
  "width": [6, 10], "floors": [2, 4], "floorHeight": 3,
  "structure": { "columnSpacing": [3, 5], "column": "Support", "slab": "Wood" },
  "envelope":  { "wall": "Brick", "window": "Glass", "windowRhythm": "2-1", "door": "ground" },
  "roof": ["flat", "gable"],
  "decor": ["chimney", "satellite_dish", "awning"],
  "targets": { "weakPoints": [1, 3], "cascade": [0.3, 0.8] }
}
```

### 5.2 Levels: pacing → segments → build
- A level spec gives the theme, length, seed, scroll speed and **pacing**: a sequence of
  segment types with an intensity curve (build-up, peaks, breathers).
- **Segment library:** `start`, `street`, `cluster:n` (n buildings), `terrace:n` (n
  buildings of one archetype at one size: a continuous roofline), `islands:n` (n
  buildings with a pit and a landing strip between each), `yard:n` (n breakable props in
  a row), `gap` (jump), `tower` (vertical climb, camera zooms), `hill`, `plateau` (a
  building on high ground), `sewer` (camera rail dips), `gate` (a wall that must be broken
  to pass: forced destruction), `breather`, `finish`.
- Segments keep today's contract: they connect at an entry/exit ground height, like the
  current `EndPosition`. Ground comes from theme tiles on a Tilemap. Buildings fill the
  slots from the theme's archetypes, weighted by intensity.
- **Validation:**
  - The traversal validator checks every gap and ledge against jump arcs computed from
    `PlayerMotor`'s `maxSpeed` / `jumpImpulse` / gravity.
  - The total destructible cell count and weak-point count fall in a target band.
  - The bot run completes under the camera speed.
- **Runtime:** a level is generated at load from `{spec, seed}`, with no baking. Segments
  stream in ahead of the camera and are destroyed once they're behind the kill edge, so
  long levels stay cheap.

Example level (`Assets/Content/town/levels/town-03.json`):
```json
{
  "id": "town-03", "theme": "town", "seed": 48213,
  "length": 420, "scrollSpeed": 1.6, "parTime": 150,
  "pacing": ["start", "street", "cluster:2", "gap", "tower", "breather",
             "sewer", "cluster:3", "gate", "finish"],
  "pickups": { "dynamite": 4, "axe": 1, "wreckingBall": 1, "resurrect": 1 }
}
```

---

## 6. Art pipeline

The goal is coherent pixel art without a human artist. The reliable approach is to **split
the work by what each method does well**, and push *everything* through the same normalizer
and QA gate.

| Asset kind | Method | Why |
|---|---|---|
| Material tiles (brick, concrete, metal, wood, glass, girder) + autotile edges | **Procedural, code-drawn** (Python) from palette ramps | Tileable, on-palette and consistent by construction. Agents write these generators well. |
| Damage cracks (3 stages), rubble chunks, dust, UI frames | Procedural | Shared across materials; cheap, big feel. |
| Props, signs, vehicles, water towers, key art | **AI image generation**, then normalize | Needs variety and character, and is forgiving of small inconsistencies. |
| Parallax backgrounds (3–4 layers per theme) | AI generation + normalize + desaturate/value-shift per layer | Big, low-detail, sits behind gameplay. Reuses the unused `Parralyx.cs`. |
| Player characters | **Keep the existing hand-drawn sheets.** P2 / skins via palette swap. | The warning-sign demolition man *is* the style anchor. |

**Style bible** (one per theme, machine-readable `style.json` plus a short `style-bible.md`):
- 32 px/unit, pixel art, point filtering.
- A **master palette** (~32–48 colours) shared by all themes; each theme uses a subset plus
  2–3 accent colours, so themes still read as one game. Each material gets a 3–4 step
  ramp.
- Light from the top-left. 1 px outline in the darkest ramp colour on foreground objects
  only. Backgrounds have no outline, lower contrast and cooler values.
- Reference sheet: the existing object set and player sheet are attached to every
  generation request.

**Tooling (`tools/artpipe/`, Python + Pillow + numpy)**
- `tiles.py`: material generators (running-bond brick with mortar and per-brick tone
  jitter, panelled metal with rivets, plank wood with grain, glass with a diagonal
  highlight, X-truss girders), their 16 autotile variants, crack overlays.
- `normalize.py`: any image → target grid (nearest/box downscale), palette quantize (nearest
  in CIELAB), hard alpha threshold, foreground outline pass, trim and pivot.
- `qa.py`: 100% palette compliance, no semi-transparent pixels, pixel-grid integrity, tile
  seam continuity, foreground/background contrast, and a **contact sheet** next to the
  reference art for visual review.
- Unity side: an `AssetPostprocessor` sets import settings for anything under
  `Assets/Content/**/Sprites` (32 PPU, Point, no compression, pivot rules by name), plus one
  SpriteAtlas per theme.

**Generators:** the project already has Unity AI (`com.unity.ai.assistant`), and the Unity
MCP server exposes asset-generation tools, so start there because it's already wired into
the editor. Fall back to an open pixel-art model via Hugging Face. Check commercial-use terms
for whichever model ships art. AI output is **never** used raw: always normalize → QA →
human pick from 3–4 candidates.

---

## 7. Agentic content pipeline

Each stage is an agent role that writes **files in the repo**, runs **validators it can't
argue with**, and stops at a **human gate**. The repo is the shared memory, and a PR is the
review unit (one branch per theme).

```
pitch ─▶ Theme director ─▶ [gate] ─▶ Architect ─┐
                                    Artist ─────┼─▶ Integrator ─▶ [gate: play + merge PR]
                                    Level designer ┘
```

| Role | Writes | Automatic checks | Human gate |
|---|---|---|---|
| **Theme director** | `theme.json`, `style.json`, `style-bible.md`, archetype list, hazard/prop list, asset manifest | Schema valid; palette contrast and ramp checks | ✅ Approve concept + palette (the one gate that matters most) |
| **Architect** | `archetypes/*.json` + preview contact sheet | `BuildingValidator` over 1,000 seeds: stands, stress baseline, weak points in target | Glance at the sheet |
| **Artist** | Sprites listed in the manifest | `normalize` → `qa` → critique loop (looks at the contact sheet next to the reference and the bible checklist, retries with notes) | ✅ Pick candidates for hero assets |
| **Level designer** | `levels/*.json` | Level generation + traversal + bot run: completable, par time, destruction potential in band | ✅ Play it |
| **Integrator** | ScriptableObjects, imports, PR | `dotnet build`, EditMode tests, PlayMode smoke (spawn the level, simulate, no exceptions, fps budget), screenshots via the Unity MCP camera capture | ✅ Merge |

**How it runs**
- Each role is a Claude Code subagent (`.claude/agents/<role>.md`) with a skill holding its
  checklist, chained by a workflow script. Any stage can be re-run alone, because it reads
  and writes files.
- Validators are command-line entry points so agents get hard pass/fail:
  - Unity: `-executeMethod Demolition.Generation.Cli.Validate <theme>`, which writes a JSON
    report.
  - Art: `python tools/artpipe/qa.py`.
  - Batch mode only works with the editor closed. When it's open, the agent goes through
    the Unity MCP server (run command, test runner, console logs) instead.
- Candidate and scratch art lives outside `Assets/` (`content-work/<theme>/`), so Unity
  never imports rejected files.
- **Order matters:** the pipeline is only as good as the generators it feeds. Building it
  before M2/M3 exist would just produce prompts with nothing to run them through.

---

## 8. Decisions needed

| # | Question | Recommendation |
|---|---|---|
| D1 | Co-op: is a player who falls behind (or dies) out for the whole run? | **Decided:** one free rejoin at the partner after 5 s (score penalty). After that, out until the partner collects a Resurrect pickup. Details in M1. |
| D2 | When does a level finish? | When all living players cross the finish line, with a 5 s "last call" after the first crosses. |
| D3 | Destruction vs speed weighting | Destruction-led score with collapse credit and chain multiplier; speed as a ×1.0–1.5 multiplier against par (§M1). |
| D4 | Online multiplayer in v1? | **Decided (2026-10-20):** yes, online co-op ships with the Android v1.0 (R2), on Netcode for GameObjects (NGO), not Fishnet. Was post-v1 until then. Plan and its decisions (D11–D19): `docs/multiplayer.md`. |
| D5 | Campaign levels: baked scenes or generated at load? | **Generated at load from `{spec, seed}`.** Bake only if a level needs hand polish. |
| D6 | Skill shop / upgrades in v1? | **Decided:** yes, in v1 (M6). |
| D7 | Art anchor | Keep the existing demolition man and object set as Theme 1 (Town) and as the reference for every generated theme. |
| D8 | Image generator | Unity AI first (already in the project and the MCP). Check commercial terms before shipping its output. |
| D9 | Target platform | **Decided (2026-10-17):** PC (Windows, Steam Deck), TV (gamepads, couch co-op) and phones/tablets in landscape (touch). WebGL (browser) added later the same day, online play included (`docs/multiplayer.md` D19). One build of the UI for all: code-built uGUI through `UiFactory`, safe area, HUD size setting. |
| D10 | Business model | **Decided (2026-10-17):** free, with ads on phones only (interstitials between runs, opt-in rewarded "2x cash"); a "remove ads" purchase later. See `docs/monetization.md`. |
| D20 | Release target | **Decided (2026-10-20):** Google Play first, week of 11 Jan 2027. Other platforms after launch. **Changed (2026-11-21):** from an organization developer account, not a personal one. It needs the organization's D-U-N-S number (free from Dun & Bradstreet; Google allows up to 30 days to get one, and the Play payments profile must match D&B's record letter for letter). Google's rule of 12 testers for 14 days names personal accounts created after 13 Nov 2023 only ([help](https://support.google.com/googleplay/android-developer/answer/14151465), Nov 2026), so R3's closed test is likely not required; the console says so once the account exists. |
| D21 | Marketing budget | **Decided (2026-10-20):** €100–500 for launch and the first months. Plan: `marketing.md`. |
| D22 | Package name and developer name | Developer name **decided (2026-10-22): OG Studio**, contact `OGpriv@proton.me`. The package name `com.ogeegames.demolitionmen` is set in Player Settings (2026-10-22, changed from `com.ogstudio.demolitionmen` 2026-11-23); it becomes permanent with the first upload to Play. |
| D23 | Ad network | AdMob directly, with its UMP consent form: one SDK, consent included and Google-certified for the EEA/UK. LevelPlay (the earlier pick) mediates more networks but needs a consent tool on top; mediation can come later through AdMob. |
| D24 | Public trader details | Before declaring trader status (R4): which address and phone number may be shown on the store page. |
| D25 | Game name | Search the Play Store and the EU/US trademark registers for the name before the listing goes up; renaming after marketing has started loses the audience built so far. A subtitle in the title helps search (e.g. "Demolition Men: Wreck Co-op"). **Checked (2026-11-21), no conflict found:** TMview (EUIPO, Benelux, the EU's national offices, USPTO, UKIPO, WIPO and more) has no live DEMOLITION MAN or DEMOLITION MEN mark: Warner's DEMOLITION MAN marks from 1993 and every later one (UK, Germany, Poland, EUIPO) have ended or expired, and the two US DEMOLITION MEN filings (2023, 2025; classes 37 and 39) ended. Live marks with the words are demolition firms in classes 6–7 and 37–40, among them an Australian logo with "THE DEMOLITION MEN" in it (1738007, not classes 9, 28 or 41). Nearest in games: DEMOMAN (US, filed 31 Mar 2026, classes 9 and 41), a different word. No app with either name on Google Play or in the App Store (NL, US). Not covered: rights without a registration, and the film itself: keep the film and its actors out of the art, the text and the ads. A register search is not legal advice. |
| D26 | Render pipeline | **Decided (2026-10-21):** URP with the 2D Renderer, before R1 profiling: 2D lights in the dark themes and bloom/vignette, with an EFFECTS setting for slow phones. Code in `Demolition.Lighting`; editor steps in `rendering.md`. |
| D27 | Different screens, same rules | **Decided (2026-10-30):** the width of the world shown and the out-of-bounds edge are the same on every device (32 units across, `ScrollEdge`), with the height following the screen, so a wider screen no longer sees further or gets more room behind, on the ranked boards and online alike. Keeps the full screen decided on 2026-10-24 (R2): bars only past 2.4:1. What's left: a narrower screen sees more sky (4:3 about 24 units high, 20:9 about 14). |
| D28 | The browser build | **Decided (2026-11-21):** no official release in a browser for now: not on itch.io, not on the portals (`hit-plan.md` §4.1 is off). Later the browser gets a smaller game than the app, with fewer upgrades and fewer looks, because no ads run there to pay for it. The code still builds for WebGL; `GameConfig.playUrl` stays empty, so the invite link's SHARE and the rubble card's `play it:` line stay off. Still open: whether the invite link (`hit-plan.md` §4.2) gets the limited build on the VPS, and how the limit is set (a build define or a field in `GameConfig`, read by the shop and `PlayerUpgrades`). |
| D29 | Where the weak point is | **Decided (2026-12-21):** every building's weak point was at the foot of its street wall (the best hit was on the bottom row in all 101 campaign buildings, usually a support), so after a few levels the game stopped asking where to hit. Buildings with their weak point up high come in from Town 3: an archetype `shape` (the first, `pillar`: from the street a building like the others, whose first floor is an open storey held up by two pillars; `town.offices`, `port.terminal`, `neon.skybar`), placed where a level's pacing says `high`, with a ladder up its street wall to that storey's window. The validator turns down a high building with any weak point in the street (street hits bring down at most about 9%). Town 1 and 2 keep the street hit and its painted X. A first look (2026-12-22) had the top on a bare stalk over a plinth; Oeds found it ridiculous, so the open storey has walls and windows like the rest. A second look had one pillar in that storey; Oeds found it too easy to see and did not want a single point of failure, so there are two, and the building only falls once both are gone (no single block brings it down). Built on a branch to play before deciding whether it goes out at launch or in v1.1. Other shapes (hung floors) and hazards inside a building can follow. |
| D30 | Getting out in time | **Decided (2026-12-23):** a building on its last support fell the moment that broke, with the player still under it. Now a support that is half broken, and that holds up 6 cells or more on its own, creaks for a second and then gives way by itself, while what it holds leans, shakes and sheds dust: time to get out. An overloaded support creaks as it starts to crumble too. A first build held the cut-off part in the air for that second; Oeds turned that down: creak only while something still holds it, and with nothing left under it a building falls at once. Of the 14 two-pillar buildings in the campaign none gave any warning before and all give about a second now, if the player stops hitting when it creaks (calculated with fists, not played). Half its health and the second are `StructureDefaults.GroanHealth` and `GroanSeconds`; the second could get shorter in later levels. Ranked rules version 6. |
| D31 | Fewer buttons on a phone | **Decided (2026-12-25, Oeds):** five buttons were too many, and they sat where the player runs to. Now the stick also jumps (push up), HIT stays, a swipe anywhere else throws TNT the way it went, with its flight and blast drawn while the finger is down, and ACTION shows only once its meter is full. JUMP, TNT and SWAP are gone: the weapon picked up last is always in hand, and when it breaks the other one that still has hits (on every device; the keys that switch weapons stay on a keyboard and a gamepad). TNT has no limit but the sticks carried: every throw goes at once, on every device. The camera holds the front player at about a third of the screen instead of the middle; the out-of-bounds edge is unchanged (D27). Pushing up at a ladder always climbs, so nobody jumps there by accident; the price is that a touch player gets off a ladder at its foot or its top, not halfway. How far up the stick jumps (`TouchInputSource.JumpAt`), how long a swipe must be (`TouchGestures.SwipeShare`) and where the player stands (`ScrollEdge.HoldFront`) are first guesses, to tune on a phone. Ranked rules version 7. |

---

## 9. Risks

| Risk | Mitigation |
|---|---|
| AI art drifts off-style | Procedural for everything tileable, palette lock + normalizer, reference sheet in every request, human gates on hero assets. |
| Generated buildings feel samey | Archetype variety, weak-point targets, curated seeds for the campaign. Generators run in the Building Lab so a human can taste them quickly. |
| Many blocks per level hurt perf | Standing blocks are static (cheap), segments stream and despawn, falling cap, composite debris (M6), a profiling gate in M3. |
| Scope creep (online, shop, editor) | The v1 fence in §3. Post-v1 items wait. |
| Losing the uncommitted migration | M0 first. |
| Pixel shimmer with continuous zoom | Point filtering and integer-ish zoom snapping. `com.unity.2d.pixel-perfect` is installed if it becomes a problem. Low priority. |
| Fewer than 12 testers stay the full 14 days (R3) | Recruit 20+, remind them weekly, start by 16 Nov so a restart still fits before January. |
| Production access refused or slow | Apply with real tester feedback and the changes made; about four weeks of buffer between the target (10 Dec) and launch. |
| Online breaks on mobile networks | Test on mobile data early in R2. The game is complete offline, so a late online problem can ship as "online co-op in the next update" without moving the launch. |
| A low-end phone can't hold the frame rate | Profile in R1; a falling cap per platform, composite debris; exclude devices below a RAM floor in Play's device catalog. |
| A small audience | Organic clips first, paid ads only after the listing converts (`marketing.md`). It is a side project: scale the weekly rhythm to the hours you have. |
| Ads trip a policy review | Test ads only in development builds, never tap your own ads, interstitials only between runs, the ads declaration filled in. |

---

## 10. Next five tasks (2026-10-20)

1. **You:** create the Play Console account and start the identity verification; pick the
   package name (D22).
2. **Agent:** the R1 Player Settings, app icon and build entry point; **you** build, upload
   to internal testing and install it on your phone.
3. **You + agent:** profile the worst collapse on your phone and fix it if it drops frames.
4. **Agent:** the AdMob + UMP adapter, the Privacy options button and a privacy policy draft
   (R2 steps 1–2), so the R3 declarations can be filled in by 13 Nov.
5. **You:** open the marketing accounts and post the first clips; post the tester call
   (`marketing.md` §5).

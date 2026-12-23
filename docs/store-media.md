# Store media and clips: what we show and how we record it

**Status:** plan 2026-10-22; the recording tools built 2026-10-23 (§3) and run in Unity the
same day (on Linux): every shot recorded and tuned, the takes that need you recorded (§2.5), and
the Shorts, GIFs, all 8 screenshots and the trailer made; reviewed that evening (§4.1), with
what comes next in §4.2. It covers the
listing graphics of roadmap R4, the clip mode of R2 step 6, and the first marketing clips
(`marketing.md` §2–3). Section 6 lists what else Play and the first ads still need.

The approach: **record from the editor by script** where we can, and record on the phone
only what has to be real (touch controls, two devices playing online). A shot is a small
JSON file. The editor plays it and records it, and Python cuts, crops and captions the
result. When the art, the lighting or the HUD changes, we re-run the batch instead of
re-recording by hand.

---

## 1. What we need

| Asset | Spec | Used for | Needed by |
|---|---|---|---|
| Store screenshots | 4–8 landscape images, 16:9. Record them at 3840×2160 and upload them at 1920×1080 or larger, as PNG without alpha. Three or more at 1920×1080 or larger make a game eligible for Play's large-format promotion. Each needs alt text of 140 characters or less. | Phone, 7" and 10" tablet listings (the same set) | The basic listing, week of 9 Nov (R3) |
| Feature graphic | 1024×500, no alpha | Listing header | Done (`tools/artpipe/brand.py`) |
| Icon | 512×512 | Listing | Done (`brand.py`) |
| Preview video | A YouTube URL, public or unlisted. It must be embeddable, not age-restricted, with no monetization and no copyright claims. Only the first 30 s autoplay, muted, so the text on screen carries the message. Show gameplay in the first 10 s. | Listing (games are strongly advised to have one) | R4, December |
| Trailer | 30–40 s, 1920×1080, 60 fps. The same cut serves as the preview video. | Listing, press kit, YouTube | R4 |
| Short clips | 1080×1920, 7–15 s, 60 fps | YouTube Shorts, TikTok, Reels: 2–3 a week from now | Now |
| GIFs | 640–800 px wide, 10 s or less | Reddit, the press kit, the tester call | Mid-November |
| Ads videos (later) | Landscape, portrait and square, on YouTube, 10 s or more | Google Ads App campaign | Pre-registration or launch |
| Ads images (later) | 1200×1200, 1200×628, 1200×1500; plus 5 headlines (30 characters or less) and 5 descriptions (90 or less) | Google Ads | Pre-registration or launch |

Play's rules for listing graphics, including the video:
- Show the real game. Gameplay should be at least 80% of the video.
- A caption takes at most 20% of a screenshot.
- No ranking or promotion words: best, #1, top, new, free, sale.
- No calls to action (download now, play now), no device frames, no store badges.
- Don't repeat the same message across the short description, the screenshots and the video.

Ads aren't the store listing, so an ad version may end on a "Get it on Google Play" badge.

---

## 2. What we show

Pitch: **"Find the weak point. Bring the whole building down, with a friend."**

The hooks, strongest first:
1. A whole building falls from one well-placed hit (the support graph).
2. Blasts: dynamite at the supports, a row of gas tanks setting each other off.
3. Co-op, and online co-op from phone to phone, which few phone games offer. (Not a PC or a
   browser for now: no release there, roadmap D28.)
4. Big set pieces: a tower dropping, a gate turning to dust, a wrecking ball through glass.
5. Three cities that look different (Town by day, Port in rust, Neon at night with lights),
   plus a fresh street every day.

Rules for every clip:
- Something is already moving in the first second. Open on the hit, not on a walk-up.
- One idea per clip. End on the dust settling, so the clip loops well.
- No logo intro. The logo appears only on the trailer's end card.
- Hook text goes in the upper third. On 9:16, keep it out of the bottom 20% and the right
  edge, where TikTok and Shorts draw their buttons.
- Only real gameplay. Slow motion is fine; staged outcomes are not.

### 2.1 Directed shots

Each shot is a JSON file in `content-work/shots/` (section 3.2). The agent picks the exact
building and its weak point headless, from the level layouts that
`tools/unity-check/check.sh levels` writes. The places below were tuned by recording them
(2026-10-23).

| ID | What happens | Where | Camera | Slow motion | Used for |
|---|---|---|---|---|---|
| `one-hit` | P1 walks in and hits the building's weak-point support; the building comes down | `town-04` rowhouse (#0) | Frame the building | 0.3× for 1.5 s from the collapse | Short 1, trailer opening, screenshot 1, ads |
| `night-tnt` | P1 punches the weak-point support for 2 s, throws dynamite at it and backs off; a flash, then the floors drop (one stick does 300, a support has 400) | `neon-02` arcade (#10) | Frame | 0.4× from the collapse | Screenshot 3, a Short, trailer |
| `tower` | Punches, then dynamite at the base of the tower; it drops in one piece | `port-04` crane tower (#1), 1080×1920 | Tall frame (made for 9:16) | 0.5× | A Short, trailer climax, screenshot 4 |
| `gas-chain` | P1 stands right of the row, turns and hits its last tank; the three set each other off (separate props don't: the gap between them is the blast's reach) | `neon-04` yard, three tanks (#19) | Pan along the row | 0.5× from the blast | A Short, trailer |
| `wrecking-ball` | Swings in through the glass front to the weak-point support; the floors crumble down a moment later (the arcade's columns hang from its roof, so overload does it) | `neon-04` arcade (#3) | Frame | 0.5× on the first impact, 0.3× on the collapse | Screenshot 5, a Short |
| `co-op` | P1 (in front) walks through to the far wall and smashes it from inside; P2 follows and takes the weak point (players collide, so the one behind can't pass) | `town-04` rowhouse (#0) | Frame | 0.3× | Screenshot 2, trailer |
| `gate` | Knock out the wooden footing; the wall turns to dust | `town-02` gate (#12) | Frame | 0.35× for 2 s from the collapse | A Short |
| `headbutt` | Breaks in, jumps head-first into the first floor's planks; the wall and a beam come down on the player | `town-02` rowhouse (#2): a ceiling at row 4 is the lowest a jump reaches | Tight follow | None | A Short (the funny one) |
| `keep-up` | P1 stands still while the camera scrolls on, the out-of-bounds sign counts down, P1 sprints back into view and it clears (a standing jump over the islands' pits falls short) | `town-02` street before the shop (#0) | The run's own camera, already scrolling, with the HUD on | None | Trailer, a Short |
| `cities-*` | The bot runs along one street per theme | `town-02` terrace, `port-04` silos, `neon-04` hotels | Follow | — | Spare: the trailer's montage uses runs by hand (§2.5) |

**Bot footage** runs alongside these: the `BotPilot` plays whole levels (one per theme, plus
`town-04`) while the recorder runs, with the HUD on. It is raw material, and a cutter turns
its biggest collapses into short clips (section 3.4). Runs played by hand look human where the
bot doesn't, so the trailer uses those (§2.5).

### 2.2 Store screenshots (order matters: the first three are seen most)

Screenshots are taken with the HUD on, because the HUD shows that this is a game. The touch
controls appear in one of them only (Settings ▸ touch controls ON in the editor). The
captions are drafts.

| # | Image | Caption | Alt text (draft) |
|---|---|---|---|
| 1 | `one-hit`, mid-collapse, Town | FIND THE WEAK POINT | A muscled demolition man punches a support column and a red brick row house collapses into dust. |
| 2 | `co-op`, both players and falling glass | WRECK IT WITH A FRIEND | Two demolition men smash a building from both sides while bricks and glass rain down. |
| 3 | `night-tnt`, the flash, Neon | BRING DYNAMITE | A stick of dynamite explodes against a neon-lit building at night and the floors above start to fall. |
| 4 | `tower`, leaning, Port | TOPPLE THE TOWER | A tall dockside crane tower topples onto the street. |
| 5 | `wrecking-ball`, with the touch controls | SWING THE WRECKING BALL | A wrecking ball swings through the glass front of a neon arcade. |
| 6 | Level select | 3 CITIES + A DAILY STREET | The level select with three cities, Town, Port and Neon, each with four streets and a daily street. |
| 7 | Results, three rainbow stars | BEAT PAR FOR RAINBOW STARS | The results screen: three rainbow stars for a finish within par, score and cash counting up. |
| 8 | Shop | UPGRADE YOUR CREW | The skill shop: upgrades for power, health, speed, dynamite and tools. |

The caption sits on a hazard-stripe bar in Black Ops One, the in-game title's look (gold with
an ink outline), no more than 15% of the height. Screenshot 7 must come from a real run:
played by you, or by the bot with the upgrades maxed, on a level it can finish within par.

### 2.3 Trailer (35 s, landscape; it is also the Play preview video)

| Time | Shot | Text on screen |
|---|---|---|
| 0:00–0:03 | `one-hit` | FIND THE WEAK POINT |
| 0:03–0:09 | `night-tnt`, `gas-chain` | — |
| 0:09–0:15 | `co-op`, then the online pair side by side (two phones, section 2.5; the cut on disk has no online pair yet) | WRECK IT WITH A FRIEND · ONLINE CO-OP |
| 0:15–0:20 | `wrecking-ball`, `headbutt`, `gate`, about 1.5 s each | — |
| 0:20–0:24 | `keep-up` | KEEP UP |
| 0:24–0:28 | `tower`, in slow motion (the biggest moment comes late) | — |
| 0:28–0:31 | `cities-*` (3 × 1 s), then the rainbow stars | 3 CITIES + A DAILY STREET |
| 0:31–0:35 | End card: the logo from `brand.py` | Store version: ONLINE CO-OP. Ad version: the Google Play badge. |

Music: one of the game's own tracks, cut on the beat ("Summon the Rawk" or "Rock_Theme",
CC BY 4.0). The attribution goes in the video description. The game's sound effects play
on top.

### 2.4 First Shorts (about 3 weeks of posts, up to the tester call)

| # | Clip | Hook text |
|---|---|---|
| 1 | `one-hit` | ONE HIT. WHOLE BUILDING. |
| 2 | `gas-chain` | GAS TANKS WERE A MISTAKE |
| 3 | `tower` | TOWER VS ONE STICK OF DYNAMITE |
| 4 | The real online pair, two phones (`short-4-online`; its take is phone above PC, so hold it back until two phones are recorded: D28) | TWO PHONES. ONE WRECKING CREW. |
| 5 | `gate` | THE GATE TURNED TO DUST |
| 6 | `headbutt` | NO HELMET, NO PROBLEM |
| 7 | `night-tnt` | NIGHT SHIFT |
| 8 | Dev clip: the Building Lab showing weak points in red, cut to the same building falling in game | HOW THE GAME KNOWS WHERE TO HIT |

Clip 8 is for r/gamedev, r/Unity2D and Bluesky, where how-it-works posts do well.

### 2.5 Takes that need you (recorded 2026-10-23)

- **Online co-op on two devices:** the phone hosts `town-01` and the editor joins
  (`OnlineSession.Join(code)`), its player the `BotPilot`. Both screens record at once: the
  phone with `adb shell screenrecord` (§3.5), the editor with `ClipLab.RecordTake` at 960×540,
  30 fps, which keeps real time (§3.1). The strongest proof of the co-op hook: in the trailer
  and Short 4 (`short-4-online`), lined up by the HUD timers. Each device simulates its own
  debris, so the same collapse falls a little differently on each screen.
  `raw/online-phone/`, `raw/online-pc/`.
- **Touch play on the phone:** the tutorial and Main Street with the touch controls, on a
  release build: a steady 60 fps while it recorded. `raw/phone-touch-town-01/`.
- **Runs by hand** in the editor with the HUD on: `town-04`, `port-04` and `neon-02`, each
  finished within par. Recorded at a fixed step, so the game ran at about a quarter speed for
  the player; the video is smooth 60 fps. The trailer's three-cities montage and its rainbow
  stars. `raw/play-*/` (`play-neon-02` has no sound: it was converted by hand).
- A run for screenshot 7: `town-01` within par at 82%.
- Not done: **local co-op with two gamepads** in the editor.

---

## 3. How we record

### 3.1 What is built (2026-10-23)

| Piece | What it does | Where |
|---|---|---|
| Unity Recorder | `com.unity.recorder` 5.1.7 in `Packages/manifest.json` (it brings Timeline). It records the Game view at a constant frame rate and sets `Time.captureFramerate`, so a heavy collapse never drops a frame in the video, even if the editor slows down. On Linux it has no H.264: the Clip Lab records VP8 WebM at a high bitrate and, when the take ends, ffmpeg turns it into `take<n>.mp4` in the background (libx264, else the GPU's `h264_nvenc`, else `libopenh264`; `ClipLab.Status()` counts the takes still converting). The Game view's Mute Audio is switched off while a take records, or the take is silent. | Package |
| `ShotSpec`, `ShotPlanning` | Models: a shot file, its checks (`Errors()`), its lanes, the take's event log (`ShotLog`) and the framing maths; the weak point a step walks to is `BuildingValidator.WeakPoint`. Unit-tested (`ShotTests`), including every file in `content-work/shots`. | `Scripts/Demolition/Clips/Model/` |
| `ClipDirector` | Plays a shot in the Level scene (editor only): a temporary profile with the shot's upgrades and no music, the players placed at the building with their kit and driven through `ScriptedInputSource`s (walks go through the `BotPilot`), the camera framed, the HUD hidden, the time scale owned. Logs every collapse, break and blast at its video time to `take<n>.json`, plus any step that timed out or was still waiting when the shot ended. | `Scripts/Demolition/Clips/Controller/` |
| `ClipLab` | Tools ▸ Demolition ▸ Clip Lab: every shot file with Preview and Record, Record all, Stop, Still (the Game view at 2x, for menus), Open media folder. Takes run one after another, each in its own play mode. For agents through the Unity MCP: `ClipLab.Record("one-hit")`, `ClipLab.Record("one-hit", 1)`, `ClipLab.RecordAll()`, `ClipLab.Preview(id)`, `ClipLab.Status()`, `ClipLab.Stop()`, `ClipLab.Still()`; `ClipLab.RecordTake(name, w, h, fps)` and `StopTake()` record whatever plays (a run by hand, online play) into `raw/<name>/`. Without the MCP, from the command line with the editor closed: `-executeMethod ClipLab.RecordCli -shots a,b [-takes n] [-preview]` records and quits the editor, exit code 1 if a take failed (§3.6). Like a shot, a take records at a fixed step: at 1080p60 the game runs at about a quarter speed for whoever plays it (the encoder can't keep up), while 960×540 at 30 fps with `Application.targetFrameRate` about 34 keeps real time, which online play needs. Its own asmdef (`Demolition.Clips.Editor`), compiled only when the Recorder is installed. | `Assets/Editor/Clips/` |
| Game hooks | `BotPilot.StopX` / `ThrowsDynamite` / `Arrived`, `PlayerHealth.Invincible` (a shot's `invincible`), `LevelBootstrap.Players`, `RunController.IgnoreBounds`, `RunJuice.BaseTimeScale`, `ScrollCamera.PlaceScrolling` (a `run` shot at a building starts with the camera already scrolling). Nothing changes in normal play. | |
| `ShotRunTests` | PlayMode: every shot except bot footage plays to its end without recording, and no step timed out. Run it after changing a shot or the levels, from the Test Runner window: started from a Unity MCP command (`TestRunnerApi.Execute`, 2026-10-23 on Linux) the editor hung right after the play mode domain reload. Agents can record one take of each shot instead; its log lists the same timeouts. | `Tests/PlayMode/` |
| `tools/media/media.py` | Python, Pillow, numpy (through `tools/artpipe/brand.py`) and ffmpeg; H.264 from libx264, else `h264_nvenc`, else `libopenh264` (Fedora's ffmpeg has no x264). `crop` (9:16, 16:9, 1:1), `cut` (clips around the biggest collapses in a take's log), `contact` (a sheet of frames from every take, timeouts in red), `gif`, `store` (captioned screenshots, ads images, alt texts; refuses words Play bans), `edit` (a Short or the trailer from a cut list, text in the title's look, music laid under; a segment can crop closer with `zoom`, `x`, `y`, which the Shorts need: the square master leaves the subject small in 9:16; a `pair` puts two devices in one frame, on 16:9 top left and bottom right with the text in the free corner, on 9:16 one above the other, each whole or cropped around the action). `store` skips stills that aren't there yet. A segment's `texts` shows several captions in turn (`from`, `to` in seconds into it); an `image` card with a `badge` puts the store badge under the logo. `make` records the takes a cut list names that aren't on disk, then edits (§3.6). | `tools/media/` |
| Shot files | 21: the clips of §2.1, `cities-*`, `broll-*` (whole levels with the bot) and `store-1…5` (16:9 with the HUD, stills at 3840×2160). Buildings and weak points picked from the level dump (`check.sh levels` now writes each building's `weak`: x, y, w, h, share it brings down). | `content-work/shots/` |
| Cut lists | `short-1…8` and `short-4-online` (9:16), `gif-1…3`, `trailer.json` (16:9, store version; `trailer-draft.json` is the cut before the takes of §2.5), `store.json` (the 8 screenshots with captions and alt texts). They point at `take1` unless a pick said otherwise. | `content-work/edits/` |

The roadmap's "clip mode in development builds" became this editor tool. A clip mode on the
phone is skipped: footage from the phone is there to show the touch controls, so it keeps
the HUD.

### 3.2 A shot file

```json
{
  "id": "one-hit",
  "level": "town-04",
  "building": 0,
  "offset": -5,
  "upgrades": 5,
  "camera": {"mode": "frame", "pad": 2},
  "width": 1920,
  "height": 1920,
  "length": 35,
  "steps": [
    {"p": 1, "do": "walk", "to": "weakpoint"},
    {"p": 1, "do": "hit", "until": "collapse", "cells": 15, "seconds": 12},
    {"p": 0, "do": "wait", "until": "collapse", "cells": 15, "seconds": 25},
    {"p": 0, "do": "slowmo", "scale": 0.3, "seconds": 1.5},
    {"p": 0, "do": "wait", "seconds": 5}
  ]
}
```

- **Where:** `level` (a campaign id), `seed` (0: the level's own), `building` (index in the
  level's buildings, props included; -1: the spawn), `offset` (players start this far from
  its left edge; the take nudges it by 0.37 per take so takes differ), `players` (1 or 2).
- **Kit:** `upgrades` (every shop upgrade at this level), `dynamite`, `weapon` (`axe`,
  `wreckingball`) with `weaponHits`, `actions` (the players' actions by id, P1 first: `boer`,
  `kontplof`, `kees`, `sloop`, `bakkie`, `stagiair`, `hesje`, `schep`, `radio`; none: the burp)
  and `charged` (start with a full action meter). The bot fires its action by itself.
- **Lanes:** `p` 0 is the director, 1 and 2 the players; write `p` on every step. Each lane
  runs its steps in order, side by side. The shot ends when lane 0 runs out (or at
  `length`). Seconds are video seconds.
- **Player steps:** `walk` (`to`: `weakpoint`, `building` (its left edge), `end` (past it), or
  `x` from the left edge; the bot breaks what's in the way and stops where a swing would
  reach the target), `hit` (for `seconds`, or `until` an event), `tnt`, `action` (fires the player's
  action; the shot starts `charged`), `jump` (`x` + or -
  moves while jumping), `back` (walk left for `seconds`), `swap`, `wait`, `bot` (the
  `BotPilot` plays, dynamite included, for `seconds` or `until`).
- **Director steps:** `wait` (`seconds`, or `until` an event with `seconds` as the
  timeout), `slowmo` (`scale` for `seconds`; the lane goes on meanwhile), `still` (`name`;
  `stillScale` times the frame), `end`.
- **Events:** `collapse` (of at least `cells`), `break`, `blast`, `over` (the run ended).
- `weakpoint` is the ground-level block whose loss brings down the most of the building,
  replayed the way `BuildingValidator` judges weak points.
- **The painted X:** `weakMark: true` paints it on the shot's building's weak point, as the first
  levels do (`hit-plan.md` F1). Without it every shot shows the buildings bare.
- **Camera:** `frame` (the building and the players' start, plus `pad`, standing on the
  ground), `pan` (`from` to `to` over `seconds`, at `size`), `follow` (the front player
  plus `lead`, at `size`), `run` (the run's own camera, scrolling and out-of-bounds
  included).
- **Frame:** `width` × `height`, `fps`, `takes`. Square frames keep the subject in the
  middle 9/16, so every crop holds it.
- **What the director takes care of:** a temporary profile (your save is untouched) with the
  shot's upgrades, quality HIGH and no music; the level's pickups between the start and the
  building are removed, so the kit is exactly the shot's; recording again adds takes after
  the ones on disk (take4, take5…) instead of overwriting them.

### 3.3 What clip mode changes while a shot plays

- **No letterbox:** the camera rect goes full screen, with no bars, whatever is decided for
  the game (section 5, decision 1).
- **HUD, touch controls and countdown hidden** unless the shot asks for them. Scrolling and
  out-of-bounds are off, except with the `run` camera.
- **Smooth slow motion:** physics runs at a fixed 50 Hz (`Fixed Timestep` 0.02) and the
  falling blocks don't interpolate. At 60 fps the debris would judder, and badly so in slow
  motion. The director sets `Time.fixedDeltaTime = Time.timeScale / 60`, one physics step
  per recorded frame. `RunJuice`'s hit-stop puts the time scale back to 1 afterwards; in a
  shot, it returns to the director's scale instead (`RunJuice.BaseTimeScale`). Hit-stop and
  shake run on video time while a recorder fixes the frame rate (`CameraShake.Clock`), so a
  slow editor frame doesn't cut them short in the video. The same judder shows in normal play
  on a 60 Hz phone, players included: every `Rigidbody2D` in the prefabs and the generated
  blocks has interpolation off. Fix it for the game in R2, with Interpolate on the players
  and the falling blocks, or a 1/60 s timestep.
- **Music off; sound effects recorded.** The music is laid over in the edit, so cuts don't
  jump inside the track.

### 3.4 One recording, three formats

Clips are recorded at **1920×1920** with the subject framed in the central 1080×1080 square.
One take then gives three formats by cropping: 1080×1920 (the middle strip), 1920×1080 (the
middle band) and 1080×1080 (scaled down). It is the same take in every format, with nothing
to re-run (`media.py edit` crops from the master by itself). The ads images (1:1, 1.91:1,
4:5) come from the stills in the same way. A tall subject gets its own frame instead:
`tower` records at 1080×1920, because a square frame of a 30-storey tower is mostly sky.
Levels have 12 rows of ground below their lowest street (`LevelLayout.GroundDepth`), so a
square frame never sees under it; `ShotTests` checks that, and that no frame starts left of
the level, for every `frame` and `pan` shot.

Store screenshots are their own shots (`store-*`): 1920×1080 with the HUD, stills at
`stillScale` 2, so 3840×2160.

**Highlights:** the director's sidecar lists every collapse with its time, its size in cells
and its position. `media.py cut` takes the N biggest and cuts from 2 s before the hit to
3 s after it. On bot footage this mines clips without anyone watching the whole recording.

**Takes and picking:** physics varies a little between takes, so each shot records 3 takes.
`media.py contact` puts frames from every take on one sheet. The agent proposes the best
take and you confirm.

Media files stay out of git (`content-work/media/`, gitignored). Back them up to a drive.

### 3.5 Recording the phone

[scrcpy](https://github.com/Genymobile/scrcpy) (Android 11 and later for audio) shows the
phone on the PC and records it, sound included:

```
scrcpy --record=content-work/media/phone/take1.mp4 --max-fps=60 --video-bit-rate=16M --no-window
```

The game runs full screen, so the status bar never shows. Without scrcpy, adb records it
(no sound; the music goes under it in the edit anyway). This is how the takes of §2.5 were made:

```
adb shell screenrecord --time-limit 0 --bit-rate 30M /sdcard/Movies/take.mp4   # adb shell pkill -INT screenrecord stops it
adb pull /sdcard/Movies/take.mp4 content-work/media/raw/<name>/take1.mp4
```

It records at the screen's size (2410×1080 on the Pixel 10 Pro), and its frame times show the
game's real frame rate. Android's own screen recorder (with "media sound") is the other fallback.

---

### 3.6 An ad from one command (2026-12-05)

An ad is a shot file per new take (`content-work/shots/`) and a cut list (`content-work/edits/`).
Then, with the Unity editor closed:

```
python tools/media/media.py make content-work/edits/ad-concept-1-one-hit.json [--unity <editor>]
```

`make` looks for every take the cut list names (`content-work/media/raw/<shot>/take<n>.mp4`).
Those on disk are used as they are; for the rest it starts the editor with
`-executeMethod ClipLab.RecordCli -shots <ids> -takes <n>`, which records them through the Clip
Lab exactly as the window does and quits the editor (no `-batchmode`: the Recorder records the
Game view, which batch mode never draws, so it needs a desktop session and, on the laptop, the
NVIDIA card, §4.4). It waits for the MP4s (on Linux ffmpeg converts them after the editor quits),
warns about steps that timed out in a take's log, and runs `edit`. The editor is found through
`--unity`, else `UNITY_EDITOR`, else the Hub's folder for the version in `ProjectVersion.txt`;
its log goes to `content-work/media/raw/unity-<shots>.log`. To record a take again, delete it
or point the cut list at the next take number.

So an agent makes an ad by writing those two files and running one command; the bot does the
playing (`walk`, `hit`, `bot` steps), the shot file the camera and the slow motion, the cut list
the timing, the captions and the end card. Write the takes' `at` (`collapse`, `blast`) rather
than seconds, so a cut list still fits after a take is recorded again.

**The end card** (`image` with `badge`): `brand/logo.png` with Google's official *Get it on
Google Play* badge under it, from <https://play.google.com/intl/en_us/badges/>, saved as
`brand/google-play-badge.png` (not in the repository yet: `make` stops and says so). Ads may use
the badge; the store listing video may not (`store: true` cut lists refuse FREE anyway). Add the
Galaxy Store badge the same way once the game is there.

`make --again` records every take the cut list names again, for a new build (new sounds, art
or lighting): it moves `raw/<shot>/` aside to `raw/<shot>.old-<time>` first. Takes no shot file
records (the phone, runs by hand) stay as they are.

### 3.7 Ad packs: what each network gets (2026-12-18)

```
python tools/media/media.py pack content-work/ads/launch.json [--again]
```

A campaign file (`content-work/ads/*.json`) names the cut lists (each with `also`: the other
shapes it should come in), the image folders and the ad text, per network where it differs.
`pack` makes any video that isn't on disk (`make`; with `--again` it records and remakes all of
them), renders the other shapes (the video whole over a blurred, darker fill of itself, so no
caption is cropped), and writes `content-work/media/ads/<name>/`:

- `google/`, `tiktok/`, `meta/`, `youtube/`: `videos/` and `images/` holding only what passes
  that network's checks (`NETWORKS` in `media.py`: shapes, seconds, MB, sound), and `text.txt`
  with the headlines, descriptions or ad texts that fit its limits and the Play link with an
  install referrer per network (`utm_source=tiktok`, …), so Play Console's acquisition report
  shows which network brought an install;
- `CHECKLIST.md`: per network, where in its ads manager it all goes, the files, the text, what
  was left out and why, and the gaps (a shape no video comes in);
- `manifest.json`: the same for scripts.

What stays manual, and why:

| Step | Why not automated |
|---|---|
| Uploading to YouTube | The YouTube Data API locks uploads from an unaudited API project to private, and the audit takes weeks. Google Ads uploads a video file to the linked channel as unlisted itself, so the ads don't need it; the Shorts and the trailer go up through YouTube Studio. |
| Creating campaigns (Google Ads, TikTok, Meta) | Each spends money and accepts terms: Oeds presses. The Google Ads API needs an approved developer token, TikTok's and Meta's marketing APIs an app review; not worth it for one launch burst. An agent can fill the forms in Chrome from the pack; Oeds picks the files in the upload dialog and presses Publish. |
| Picking the winners | A few days of each network's numbers; then cut the losers (`marketing.md` §4). |

**The ad concepts** (`edits/ad-concept-*.json`, 1080×1920; reworked 2026-12-19 to the rules in §3.8):
1 *One hit* (17 s): the X hit on `shots/ad-one-hit.json` (the `one-hit` shot with the X painted) and
the collapse at 0.3× with ONE HIT. then WHOLE BUILDING., then four more collapses in quick cuts.
2 *Where would you hit it?* (16 s): lettered rings (`marks`) pop up over the `one-hit` take while it
plays, all three on the ground storey: A the left wall (the player hits it first: it stays standing,
red), B the right wall, C the column (it brings the building down, green): failure, then success;
round 2 (`fall-port-02-office`) stops before the answer with YOUR TURN (A and B its two columns, C
its right wall). A quiz only offers spots on the ground storey: in the game the weak point is
always down there, and a ring higher up looks wrong to anyone who plays (Oeds, 2026-12-20).
3 *Two phones* needs takes made by hand: two phones online recorded with `adb shell screenrecord`
(§3.5) as `raw/two-phones/host.mp4` and `guest.mp4`, plus 4 s of hands on the phones as `hands.mp4`;
until they are there `make` stops and names the missing file (`-standin` is a version without them).
4 *It escalated* (22 s) opens on the tower blast, then climbs from the shack (day 1) to the tower
(day 7). 5 *Meet the crew* (21 s) strings five actions, each cut to its payoff. 6 *Wrong spot*
(18 s): the fail hook, HIT THE WALL? STILL STANDING. then HIT THE X. WHOLE BUILDING.; it runs beside
1, which opens on the payoff, so the campaign shows which opening works. 7 *First game* (17 s, a
draft, not in `ads/launch.json` until Oeds says yes): the developer's own line over a collapse, THE
FIRST GAME / I'M PUBLISHING MYSELF. (Oeds, 2026-12-23: the first real game they publish
themselves, not the first they ever made, so the ad never says "my first game"), then the weak point,
co-op, gas tanks, the tower and WOULD YOU PLAY IT?; it tests the indie story against gameplay alone. Every take they use is
one the Clip Lab records.

### 3.8 What makes an install ad work (research, 2026-12-19)

From the ad platforms' own guidance and the 2025 creative reports (the research and its sources:
<https://claude.ai/artifact/8XGZeJMurXm3fW1szdoxGe>). Most numbers are the platforms' own and
correlational, so they are direction, not law; the campaign's own numbers decide.

| Rule | Why | Checked |
|---|---|---|
| Play, and the best moment, in the first 2-3 s; no still or walk-up first | Google App campaigns: grab interest in 2-3 s; TikTok: say what it is in 3 s | opens on a take, freeze ≤ 1 s |
| 2 cuts in the first 5 s, 5 or more scenes | Google: successful app ads average 2+ cuts in 5 s; TikTok gaming: 5+ scenes, +171% conversions | yes |
| Text from the first second; it must work muted | TikTok gaming: text in the first 7 s, +43%; Google: some placements play muted | yes |
| The game's name on screen from the start (`logo`) | Google ABCD: brand in the first 5 s (ABCD ads +30% short-term sales likelihood) | yes |
| End on the store badge and a request: PLAY FREE NOW | TikTok: a text call to action, +152% | badge and text |
| 15-30 s, in several lengths and every shape | Google: 15-30 s, a variety; TikTok: 21-34 s, +280% | 15-30 s |
| A fail or challenge hook beside the satisfying one | AppsFlyer 2025: casual ads ending on a failure +65% installs per impression on social; failure-then-success 4× in hyper-casual; challenge ads 13% vs 6% day-7 | no |
| Only the game's real play | CHI PLAY 2024: ads showing another game lose trust and players; regulators act | no |
| Make many, cut the losers after 3-4 days | AppsFlyer: the top 2% of gaming ads take 53% of spend; Google takes 20 videos | no |

`edit` prints the checked rules an ad misses (an ad: a cut list whose last segment has a `badge`);
`pack` lists them in `CHECKLIST.md` under *Ad rules missed*.

## 4. Session plan, 2026-10-23

**Setup (you, about 20 minutes):**
- Open the project: Unity installs the Recorder (and Timeline). Commit the
  `Packages/packages-lock.json` change it makes.
- `winget install Gyan.FFmpeg Genymobile.scrcpy`, and Python with Pillow and numpy for `media.py`
  (on Fedora: `dnf install python3-pillow python3-numpy`; its `ffmpeg-free` will do).
- Run Claude Code locally in the project, with the Unity MCP connected, so the agent can
  start shots (`ClipLab.Record(...)`) and look at the contact sheets.

**The session:**
1. **Decisions** (section 5): the letterbox, and the name check. Both change what we record.
2. **Smoke test:** Clip Lab ▸ `one-hit` ▸ Preview, then Record with 1 take. Check that the
   video is smooth at 60 fps, that the sound is in sync, that the weak point is the one
   that falls, and that the crops work
   (`python tools/media/media.py crop content-work/media/raw/one-hit/take1.mp4`). Then run
   `ShotRunTests` (PlayMode): any shot whose steps time out is listed and gets tuned first.
3. **Batch:** Record all (the clips × 3 takes, the store shots × 2, the bot footage once:
   roughly 30 minutes, unattended).
4. **Pick takes:** `python tools/media/media.py contact content-work/media/raw`; the agent
   proposes a take per shot, you confirm, and the take numbers go into
   `content-work/edits/*.json`.
5. **Takes with you** (§2.5): online co-op, touch play on the phone, runs by hand, local
   co-op with gamepads, and a run for screenshot 7.
6. **Stills:** level select, results and shop with Clip Lab ▸ Still, saved as
   `content-work/media/stills/level-select.png`, `results.png`, `shop.png`; then
   `python tools/media/media.py store content-work/edits/store.json`.
7. **Edit:** `media.py edit` on `short-1…3` and on `trailer.json` (run `brand.py` first for
   `brand/logo.png`).
8. **Upload:** the trailer to YouTube as unlisted. Check YouTube Studio ▸ Copyright for
   claims on the music before the video goes anywhere.

What the session should produce: 8 screenshots, 8 Shorts ready to post, a 35 s trailer
draft, 3 GIFs, and the material for the tester call.

**Done (2026-10-23):** every step but 8 (the upload) and the gamepad co-op take. The takes of a
shot barely differ (the 0.37 nudge hardly changes the physics), so the cut lists use take 1
except the gate (take 3) and keep-up (take 2). What is on disk and what it's worth: §4.1; what
comes next: §4.2.

### 4.1 Review (2026-10-23)

Everything in `content-work/media/` (gitignored, 3.6 GB: back it up) against §1 and §2.

| Asset | Wanted | Have | Verdict |
|---|---|---|---|
| Store screenshots | 4–8, 16:9, 1920×1080 or larger, PNG, caption at most 20%, alt text; the first three carry the strongest hooks | 8 at 3840×2160 RGB with captions and `alt.txt` (`store/`) | **Fix three before uploading.** 1 and 2 are nearly the same frame (the rowhouse's frame after the hit, a score popping), and 2 barely shows the second player. 3 (dynamite) and 5 (wrecking ball) are Neon and read dark at thumbnail size; the ball in 5 is hard to make out. 4 and 6–8 are fine. Every gameplay shot is full screen, the shipped game isn't (§5, decision 1). |
| Feature graphic, icon | 1024×500 without alpha; 512×512 | `brand/` | Done. |
| Trailer and preview video | 30–40 s, 1080p60, gameplay in the first 10 s; the first 30 s autoplay muted; on YouTube | `edits/trailer.mp4`, 35.7 s, 1080p60; not uploaded | **Re-cut, then upload.** 0:03–0:09 is two Neon shots that read nearly black, inside the muted autoplay that has to sell the game; keep-up spends 4 s on a player standing still; the rowhouse appears twice (the opener and co-op); in the online pair the phone has bars and the PC hasn't. The online pair, the runs by hand and the rainbow stars work. |
| Shorts | 8, 1080×1920, 7–15 s, moving in the first second, ending on the dust so they loop | 9 (`short-1…8`, `short-4-online`) | **Re-cut most.** 6 of 9 run 5.6–6.5 s; gas-chain (2) and gate (5) end on 4 s of a player standing; 1, 4-co-op and 8 are the same rowhouse collapse; 2 and 7 are Neon and dark. Good as they are: 3 (tower), 4-online, 6 (headbutt), 8 (dev). Short 4 is `short-4-online`; `short-4-co-op` goes. |
| GIFs | 640–800 px wide, 10 s or less | 3 (`edits/gif-*`), 4.5–6 s, 6–13 MB | Done. One-hit shows a sliver of the next building at its right edge. |
| Ads images | 1200×1200, 1200×628, 1200×1500 | 24 (`store/*-ad-*`) | Done; the screenshot fixes flow through with `media.py store`. |
| Ads copy | 5 headlines (30), 5 descriptions (90) | Drafts in §6 | Drafted 2026-10-23. |
| Ads videos | Landscape, portrait and square, 10 s or more, on YouTube | The trailer (landscape); the Shorts are under 10 s; no square | Later: pre-registration. |
| Ad trailer | The trailer ending on the Google Play badge | — | Later: needs the store link. |
| Press kit | One page: description, facts, trailer, 5 screenshots, 3 GIFs, logo, contact (`marketing.md` §2) | The pieces, no page | December (R4). |
| Raw takes | — | Every shot (3, 2 or 1 takes), the bot runs, runs by hand, touch play and the online pair | Enough for the re-cuts. The phone takes show the bars. |

Three patterns behind the fixes:
- **One building does too much.** The `town-04` rowhouse carries the trailer's opener and its
  co-op shot, Shorts 1, 4-co-op and 8, and screenshots 1 and 2.
- **Neon reads dark on video** with the lighting the game keeps (`NeonTheme.ambientIntensity`
  0.2, on purpose: average luma about 10/255 against 140 in Town). Tested 2026-10-23: a
  brighter ambient lifts the buildings only a little (0.65: +40%) and washes the player out to
  white under the headlamp unless the headlamp dims as the ambient rises. So: show Neon where a
  blast or the signs light it, and lead with Town and Port.
- **Clips end on idle.** Cut where the dust settles, not seconds later.

### 4.2 Next

In order. The dates follow `marketing.md` §5.

| # | What | Who | When |
|---|---|---|---|
| 1 | Decide the letterbox (§5, decision 1): it decides whether the screenshots and the editor footage show the shipped game. Full screen is a game change, and the phone takes get retaken later; keeping the bars means recording the screenshots and the trailer again with them. | You | Now |
| 2 | The name check (§5, decision 2), then the accounts, YouTube first. Nothing gets posted or uploaded before. | You | Now, by 15 Nov |
| 3 | Screenshots: retake 2 (co-op) on another building with both players large in a collapse; retake 3 and 5 at a blast's peak, or move them down the order; then `media.py store`. | Agent, in the editor | After 1 |
| 4 | Shorts: re-cut to 8–10 s, ending on the dust; gas-chain and gate trimmed at the end; one building per Short (the rowhouse stays Short 1's); `short-4-co-op` removed. | Agent | Now: cut lists only |
| 5 | Trailer: Town or Port in the first 10 s (the tower, the online pair), Neon later and at its blasts, keep-up down to 2 s, co-op on another building. | Agent | Now, and again after 1 |
| 6 | Upload the trailer unlisted, check YouTube Studio ▸ Copyright, then link it as the preview video. The music is CC BY: credit it in the description. | You | After 2 and 5 |
| 7 | Post the Shorts, 2–3 a week, strongest first: 3 (tower), 4-online, 6 (headbutt), 1, 8, then the re-cut Neon ones. | You | Once the accounts exist |
| 8 | The tester call (draft in §6): it needs the closed test's opt-in link and the Discord invite. | Agent drafted, you post | Mid-November |
| 9 | Menu stills from your own save instead of the temporary profile (Town cleared, Port begun, $2,450), if you prefer. | You and agent | Any time |
| 10 | Local co-op with two gamepads, only if a re-cut needs it. | You | Optional |
| 11 | The press kit page, the ads videos (portrait and square, 10 s or more) and the ad trailer with the badge. | Agent | December (R4) |

### 4.3 Re-recording (2026-10-26)

Since the takes of §4.1 the game changed under them: full screen on every device with steel
HUD panels (decision 1 settled), back walls behind the windows, the run-in during the
countdown, and the crew's actions with their sounds and the HUD's action bar. Every take goes
again. The bot fires its action now (`BotTactics`), so the bot footage carries one each:
`broll-town-02` the crane, `broll-town-04` the controlled demolition, `broll-port-04` the
intern, `broll-neon-02` the radio; `cities-*` start charged with the burp, the crane and the
demolition. The bot footage plays mortal with the HUD on, so first run `BotSurvivesLevel`
(PlayMode, Test Runner window): every level the bot dies on gets tuned before the batch.

### 4.4 Re-recorded by the agent (2026-11-16 and 17)

Recorded unattended through the Unity MCP on the Linux laptop, 67 takes in `content-work/media/raw/`
(gitignored: back it up). What it took, so the next batch runs clean:
- **The editor on the NVIDIA card.** On the integrated GPU Unity caps the Game view at 1496 px and
  a 1920 px take comes out with black bars; the Clip Lab now refuses such a take.
- **The queue runs without focus.** The next take started from `EditorApplication.delayCall`, which
  an editor that isn't the focused window never runs; `ClipLab.Tick` starts it now.
- **A shot's `actions` are owned.** Since the shop sells actions, a profile that doesn't own one
  carries the burp: every shot and `BotSurvivesLevel` fired the burp whatever they asked for.
- **Memory.** x264 on 32 threads held 2.5 GB per conversion (now `-threads 8`); render edits
  between batches, not during one; never edit a project `.cs` while a batch records (Unity
  recompiles inside the take and the shot never starts).

**On disk:** 25 Shorts (`edits/short-*`: the 6 of §2.4 re-cut, 11 collapses on buildings no other
clip uses, 8 actions), 3 GIF clips, `edits/trailer-draft.mp4` (32 s, from takes the editor makes by
itself), all 8 screenshots with their ads images (`store/`), and 36 landscape highlights cut from
the bot's runs (`raw/broll-*/take1-hl*.mp4`). The shot files: 9 directed, 11 `fall-*`, 8 `action-*`
(the new `action` step fires the player's action), 12 `broll-*` (one per level, each with another
action), 3 `cities-*`, 5 `store-*`.

**Changed against §2:** co-op and screenshot 3 moved to the Port cannery (`port-01` #8), so the
Town rowhouse is the one-hit's alone; the screenshots lead with the bright ones (one-hit, tower,
co-op) and Neon's two follow; screenshot 7 is the bot's own finish on Main Street with three gold
stars, captioned WRECK IT ALL FOR 3 STARS, because no run is within par yet (below).

**The bot** (`BotPilot`, mortal, upgrades 5) finishes all 12 levels after one change: with the
camera closing in it starts working itself loose after 1.2 s, not 3. Demolition 97% on `town-01`
down to 35% on `neon-04`; seven levels reach three stars. It is 15–70% over par everywhere (par is
55% of the scroll time: 45.7 s on `town-01`, the bot takes 52.5), so there are no rainbow stars.

**Still open:** the butt slam's clip (no roof in the 12 levels can be reached: it needs a street
made for it); Neon reads dark (§4.1); the takes of §2.5 (phone, online pair, gamepads); the three
hooks of `hit-plan.md` §4.3; a run within par for rainbow stars; the headbutt no longer brings the
wall down on the player.

### 4.5 Re-recorded by the agent (2026-11-20)

Everything again, for the game as it is now: lit Neon buildings (Neon reads well now), furnished
rooms, the crew's looks, the ladders and plated buildings. The takes of 11-17 are in
`media/archive-2026-10-23/`, takes turned down in `media/rejected/`.
- **The stick in the blast.** A gas tank or a demolition charge showed a dynamite stick for a few
  frames before its explosion: `Explosion.controller` blended out of the stick's state on exit
  time. The transition now has no exit time and no blend. Every take with a blast came after it.
- **Shots changed:** co-op and screenshot 3 moved to `port-04` #7 (offset -5, P1 walks to 11):
  the cannery start had the players inside the next building. `action-sloop` jumps right before
  firing (the charges went on a crate behind the player). `climb-bank` is new: the bot up the
  ladder of the plated bank on `town-02` (#8) and in at the window, as b-roll. The painted X stays
  out of every shot (`LevelBuilder` skips it in the Clip Lab: footage shows the buildings bare),
  so there is no shot of it. The headbutt Short and GIF are gone (a headbutt no longer brings
  anything down); the gas chain is GIF 3 now.
- **Cut lists:** `trailer.json` (35 s); `apple-preview-iphone.json` and `apple-preview-ipad.json`
  (28 s, 30 fps, 1920×886 and 1600×1200, AAC stereo: what App Store Connect takes); the ads videos
  `ad-16x9`, `ad-9x16` and `ad-1x1` (15 s). `trailer-draft.json` is gone.
- **Stills:** the menus from a temporary profile (Town cleared, two of it within par, Port begun,
  $2,450, a few looks owned and worn). Screenshot 6 shows the job sheets, the rainbow stars and
  RANKED; 7 is the bot's finish on Main Street (three gold stars, 95%, first clear, the job
  sheet, SHARE); 8 is now the looks shop, DRESS UP YOUR CREW (`stills/shop.png`, the skill shop,
  and `stills/actions.png` are there if you prefer one of them).
- **App Store screenshots:** `"apple": true` in `store.json` makes `store/apple-iphone/`
  (2868×1320, the 6.9" iPhone) and `store/apple-ipad/` (2752×2064, the 13" iPad) beside the
  Play ones: the same caption and frame, the margins the shape leaves filled with the frame
  blurred and dark.
- **Python:** `media.py` draws its text through `tools/artpipe/brand.py`, which needs numpy;
  Fedora's system Python has none, so run it from a venv with Pillow and numpy.

**On disk:** 22 Shorts, 3 GIFs, the trailer, both Apple previews, the three ads videos, 8
screenshots with their ads images and both Apple sets, 12 `broll-*` runs.

**Still open:** `short-4-online` (a new pair, two phones: with no PC or browser release
(roadmap D28) the phone + PC take and its PHONE + PC caption must not go out) and `short-8-dev-weak-point` (a new
Building Lab still, `stills/lab-rowhouse-marked.png`); the other takes of §2.5; a run within
par; the butt slam.

**Running on the spot, fixed.** The bot often ran on the spot after its action or a stick of
dynamite: it only turns to face the building (a stick push too small to move it) or pushes
against a wall, and the animator's `Speed` followed the stick. `PlayerMotor` now runs the legs
only while the body moves (0.5 units/s, read before the step's push, since an impulse shows in
the velocity at once), and not while a blast throws the player. Measured in bot runs of
`town-01`, `town-05` and `port-01`: the run cycle on a standing player went from 1.6–7.0 s per
level (3.2 s at a stretch) to under 0.8 s, never more than 0.15 s at a time. All 12 `broll-*`
were recorded again after it; the old takes are in `media/rejected/broll-running-in-place/`.
The first new take of `town-01` hung: after its burp's step back the bot faced left in front of a
support it stood to finish, and `BotPilot` holds a swing until it faces ahead but gave it no
stick to turn with, so it stood there (`media/rejected/broll-bot-stuck/`). It now turns with the
`Face` nudge. The first new take of `neon-04` failed after 32 s: below the street, a pit ahead
and a ceiling too low to jump under, the bot waits for headroom (`PitAhead` && !`Headroom`
brakes), nothing gave it any, and the camera's edge took it out
(`media/rejected/broll-bot-died/`; the take after it finished, 95 s). That wait is still in
`BotPilot`. The 36 highlights (`raw/broll-*/take1-hl1..3.mp4`, the three biggest collapses of
each run) are cut again from the new takes.

## 5. Decisions for the start of the session

| # | Question | Recommendation |
|---|---|---|
| 1 | The letterbox: `Main Camera 1` draws into 75% of the screen's height (bars top and bottom). Keep it on phones? (`overnight-2026-10-17.md`, question 2) | **Full screen.** On a 20:9 phone the bars leave a strip about 3:1. Store screenshots would carry 25% black, or show a game that isn't the one shipped. Decide it before recording the screenshots. **Still open (2026-10-23):** the release build on the phone has the bars; every editor shot, screenshot and the trailer is full screen. |
| 2 | The name (roadmap D25). "Demolition Men" is one letter away from *Demolition Man*, a Warner Bros. film from 1993 that had licensed games. | Search Play, EUIPO TMview and USPTO **before** opening the marketing accounts and handles. A rename after clips are out loses the audience. Clips carry the name only on the end card, so they are cheap to redo; handles and the listing are not. |
| 3 | The look being recorded: are the URP editor steps (`rendering.md`) done? | If not, do them first. Neon's lights, bloom and blast flashes change every night shot. **Done:** recorded with URP lighting; Neon's ambient stays at 0.2 (§4.1). |
| 4 | Upgrades in shots: `one-hit` with maxed power is still real (the shop sells it). | Fine. The upgrades are part of the game, and the screenshots show the shop. **Settled.** |

Re-recording is cheap. When the crack overlays (R2) or the audio change, run the batch again.

---

## 6. The rest of publishing and advertising

Besides the media, the release needs the following. The status of items marked
*check* isn't recorded in the repo; tick them off tomorrow.

| Item | Who | Status | When |
|---|---|---|---|
| Name check (D25) | Agent | Done 21 Nov: no live mark, no app with the name (roadmap D25) | — |
| D-U-N-S number of the organization (D20) | You | Found 21 Nov (through Apple's lookup: D&B's own lookup is for the US only) | — |
| Play Console account as an organization, identity verification ($25). It asks for the organization's website and phone number, a contact person, a developer e-mail and phone number (each confirmed with a code); the payments profile's name and address must match D&B's letter for letter. Play shows the legal name, the D-U-N-S number, the address, the developer e-mail and phone number on the store page | You | Open | Now |
| Upload keystore, with two backups | You | Open (roadmap §2.2) | R1 |
| First AAB on the internal testing track | You | *check* | R1 |
| Listing text: title (30), short description (80), full description (4000), screenshot alt texts | Agent drafts, you paste | Drafts below | With the screenshots |
| Category (Game ▸ Action or Arcade), tags, contact e-mail `OGpriv@proton.me` | You | Open | Basic listing |
| App content: privacy policy URL (done), contains ads (yes), app access (everything without login), content rating (IARC questionnaire: cartoon violence, no blood), target audience 13+, Data safety (AdMob: advertising ID, approximate location, app interactions, diagnostics; the relay sees IP addresses), advertising ID declaration (the AdMob SDK adds `AD_ID`) | Agent drafts the answers, you submit | Open | Week of 9 Nov, before the closed test |
| EU trader status and which address is public (D24) | You | Trader (21 Nov): an organization earning from ads and REMOVE ADS. The address, phone and e-mail of the organization's account are shown in the EEA | Account creation |
| Closed test, 12+ testers × 14 days | You | Likely not needed: an organization account (D20) | Only if the console asks for it |
| Tester call: a post with 1 GIF and 1 screenshot | Agent drafts, you post | Draft below | Mid-November |
| Accounts: YouTube (needed anyway for the preview video), TikTok, Instagram, Bluesky, Discord, with one handle across them (itch.io waits: no browser release, D28) | You | Open | Now: the name check is done |
| Paid ads | — | Not yet | See below |

**Advertising starts organic.** The app must be on Play before money can buy anything.
Google Ads runs **pre-registration campaigns** for Android: the app needs an AAB on a track
and pre-registration set up in the Play Console, and it must launch within 90 days. That
fits December, once production access is granted. `marketing.md`'s rule still holds: spend
only once the listing converts, and use the clips that did best for free as the ads.

### Listing text drafts

- **Title** (30 characters at most): `Demolition Men` (14). With a search subtitle:
  `Demolition Men: Wreck It Co-op` (30). Settle it after the name check.
- **Short description** (80 at most): *Find the weak point. Bring the whole building down,
  with a friend.* (66)
- **Ads headlines** (5, 30 characters at most): *One hit. Whole building.* (24) · *Find the
  weak point.* (20) · *Two phones. One wrecking crew.* (30) · *Wreck streets with a friend* (27)
  · *Dynamite, gas tanks, rubble* (27).
- **Ads descriptions** (5, 90 at most):
  - *Find the weak point and bring the whole building down with one well-placed hit.* (79)
  - *Co-op demolition: wreck a street with a friend, on one screen or online.* (72)
  - *Dynamite, gas tanks and a wrecking ball. Three cities to level, a fresh street daily.* (85)
  - *Beat par for rainbow stars, then upgrade your crew's power, boots and dynamite.* (79)
  - *Join a friend online with a six-letter room code. No account needed.* (68)
- **Tester call** (Reddit, the Discord, friends; with `gif-1-one-hit` and screenshot 1):

  > **Looking for 20 Android testers for a co-op demolition game**
  >
  > Demolition Men is a 2D demolition game: find a building's weak point and bring the whole
  > thing down, alone or with a friend, on one screen or online. It comes to Google Play in
  > January, and Play wants a closed test first: 20 testers for 14 days.
  >
  > What it takes: an Android phone, joining the test through the link below, and playing a
  > few streets over the two weeks. Tell us in the Discord what broke and what felt good.
  >
  > Join the test: `<opt-in link>` · Discord: `<invite>`

---

## 7. Risks

| Risk | Mitigation |
|---|---|
| The recorder's sound drifts from the picture when the editor runs below 60 fps | Smoke test first. The music is added in the edit anyway; if the effects drift, record them in a second pass at real time. |
| A Content ID claim on a CC BY track (third parties sometimes claim Kevin MacLeod's music) | Upload unlisted and check for claims before linking. If a claim appears, swap the track; Play refuses preview videos with claims. |
| Physics plays differently on each take | Three takes per shot; pick one. |
| Footage goes stale after art, lighting or HUD changes | Shots are files; re-run the batch. |
| The editor shows effects a slow phone has off (Settings ▸ EFFECTS) | Record with the defaults the game ships with. The phone takes show the phone. |

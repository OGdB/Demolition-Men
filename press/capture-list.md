# Capture list: screenshots and GIFs

**Status:** draft, 2026-12-05. What to capture for the store pages, the itch.io page and the
press kit, and where each one comes from. Most of it exists already as Clip Lab shots and cut
lists (`docs/store-media.md` §3–4); this list says which take serves which page, and what is
still missing.

Recording and cutting: Tools ▸ Demolition ▸ Clip Lab for takes, `tools/media/media.py` for
crops, captions and GIFs. Output goes to `content-work/media/` (gitignored). Finished press
files go to `press/kit/` only if you want them in the repo; they are large, so the default is
to keep them in `content-work/media/` and upload from there.

---

## 1. Sizes per destination

| Destination | Asset | Size | Notes |
|---|---|---|---|
| Google Play | Screenshots | 4–8, 16:9, 1920×1080 or larger, PNG without alpha | Caption at most 20% of the image; alt text 140 characters or less. Set in `content-work/edits/store.json`. |
| Google Play | Feature graphic, icon | 1024×500, 512×512 | Done: `brand/feature-graphic.png`, `brand/icon-512.png`. |
| Galaxy Store | Icon | 512×512 PNG, at most 1 MB | `brand/icon-512.png`. |
| Galaxy Store | Screenshots | 4–8, 2:1 landscape, 320–3840 px a side, PNG or JPEG | Crop the 3840×2160 masters to 3840×1920. No caption may name another store. |
| Apple App Store (later) | Screenshots | 2868×1320 (6.9" iPhone), 2752×2064 (13" iPad) | Made already: `store/apple-iphone/`, `store/apple-ipad/` (`"apple": true` in `store.json`). |
| Every page off the stores | Store badges | Each store's official badge, unaltered | Google Play, Galaxy Store, App Store badges from each store's brand page; only once that store's listing is live. |
| itch.io | Cover image | 630×500 (shown smaller in browse) | Must read at 315×250. A GIF is allowed. 3 MB at most. |
| itch.io | Banner | up to 960 wide, about 300 high | Replaces the title on the page, so it carries the logo. 3 MB at most. |
| itch.io | Screenshots | 3–5, shown 347 px wide in the sidebar | GIFs allowed. **3 MB at most per file**: the current GIFs (6–13 MB) are too big for itch. |
| Press kit | Screenshots | 5, 1920×1080 PNG, no captions | Press wants clean frames to crop; captions only on store images. |
| Press kit | GIFs | 3, 640–800 wide, 10 s or less | Reddit and press. Keep each under 10 MB; make an itch copy under 3 MB. |
| Press kit | Logo, icon, key art | PNG with alpha | `brand/logo.png`, `brand/logo-stacked.png`, `brand/icon-512.png`, `brand/feature-graphic.png`. |
| CrazyGames (after D28) | Covers | 1920×1080, 800×1200, 800×800 | No text but the title, no borders, no store icons; the three must look alike. |
| CrazyGames (after D28) | Preview video | 15–20 s, 1080p 16:9 and 1080p 2:3, under 50 MB, no sound | No black bars, no "Play now". |

---

## 2. Screenshots

Taken with the HUD on (it shows that this is a game). The first three are seen most, so the
bright Town and Port shots lead.

| # | Shot | Source | Play caption | Press kit | itch | State |
|---|---|---|---|---|---|---|
| 1 | One hit on the weak point, the row house mid-collapse (Town) | `shots/one-hit`, still `store-1-one-hit/take2-c.png` | FIND THE WEAK POINT | yes | yes | Have it |
| 2 | The crane tower leaning, dust rising (Port) | `store-4-tower/take1-a.png` | TOPPLE THE TOWER | yes | yes | Have it |
| 3 | Both players inside the cannery as it comes down (Port) | `store-2-co-op/take2-c.png` | WRECK IT WITH A FRIEND | yes | yes | Have it; check both players read at thumbnail size |
| 4 | Dynamite flash on a neon building at night | `store-3-night-tnt/take1-a.png` | BRING DYNAMITE | yes | — | Have it |
| 5 | Wrecking ball through a glass front, touch controls on | `store-5-wrecking-ball/take1-b.png` | SWING THE WRECKING BALL | — | yes | Retake: it shows the touch buttons of before 2026-12-25 (JUMP, TNT, SWAP), now gone. |
| 6 | Level select: three cities, daily, ranked | `stills/level-select.png` | 3 CITIES + A DAILY STREET | — | — | Have it |
| 7 | Results: three stars, job sheet | `stills/results.png` | WRECK IT ALL FOR 3 STARS | — | — | Have it. Swap for rainbow stars once a run within par is recorded. |
| 8 | Looks shop on both players | `stills/looks.png` | DRESS UP YOUR CREW | — | — | Have it |

**To capture:**

| # | What | How | For |
|---|---|---|---|
| A | A crew special move mid-strike: the crane's pallet landing on a roof, or the charges going off 3-2-1 | Still from `shots/action-kees` or `action-sloop` at the strike frame (`still` step in the shot file) | Press kit, itch, a candidate to replace Play #8 |
| B | Online co-op on two phones side by side, the same collapse on both | Two phones recorded with `adb shell screenrecord` (§3.5 of store-media); a frame from each, put side by side | Press kit; the strongest proof of the co-op hook. Not a phone + PC frame: no PC release (D28). |
| C | Touch play on a phone, real screen grab | `adb exec-out screencap -p` during a run of `town-01` | Press kit (shows it is a phone game) |
| D | Neon City wide, lights on before the hit, then lights dying as it falls | Still from `shots/fall-neon-01-club`, two frames | itch body image, press |
| E | Rainbow-star results | A hand run of `town-01` within par, then `ClipLab.Still()` on the results | Play #7 |
| F | Cover art for itch (630×500): the logo over a collapse frame | `brand.py` with frame 1 or 2 as background, logo stacked, no other text | itch cover |
| G | itch banner (960×300): the logo on a skyline strip | `brand.py`, from the feature graphic | itch banner |

Clean press versions: `media.py store` writes captioned images; for the press kit export the
same stills without the caption bar (the raw `take*-*.png` at 3840×2160, scaled to 1920×1080).

---

## 3. GIFs

| # | Clip | Source | Length | State |
|---|---|---|---|---|
| 1 | One hit, the whole row house drops | `edits/gif-1-one-hit` | 4.5–6 s | Have it. Trim the sliver of the next building at the right edge. |
| 2 | The crane tower falls in one piece | `edits/gif-2-tower` | about 5 s | Have it |
| 3 | Three gas tanks set each other off | `edits/gif-3-gas-chain` | about 5 s | Have it |

**To capture:**

| # | What | Source | For |
|---|---|---|---|
| 4 | Two players, one building: co-op collapse | `shots/co-op`, cut around the collapse | Press kit, Reddit (co-op is the second hook) |
| 5 | A special move: controlled demolition 3-2-1 and the building beside drops | `shots/action-sloop` | Press kit, Reddit, itch screenshot slot |
| 6 | Neon power cut: the windows going dark from the break outward | `shots/fall-neon-01-club` | Bluesky, #screenshotsaturday |
| 7 | Keep up: the out-of-bounds countdown and the sprint back | `shots/keep-up`, 2–3 s around the sprint | Explains the scrolling rule in one loop |

**Every GIF:**
- Moving in the first frame; ends where the dust settles, so it loops.
- 640–800 px wide, 10 s or less, 15–20 fps.
- Two exports: one under 10 MB (press, Reddit) and one under 3 MB (itch: smaller, fewer
  frames or 480 px wide).
- `python3 tools/media/media.py gif <video> --start <s> --length <s> --width 800 --fps 20`; for
  the itch copy, `--width 480 --fps 15`. A GIF's video is the clip its cut list in
  `content-work/edits/gif-*.json` renders first (`media.py edit`).

---

## 4. Order of work

1. GIF 1 trim, then the itch-sized copies of GIFs 1–3.
2. Screenshot A and GIF 5 (special moves are not on any store image yet).
3. GIF 4 (co-op).
4. The Galaxy Store set: the 8 screenshots cropped to 3840×1920 (2:1).
5. Cover F and banner G for the itch page.
6. Screenshot B and C: need two phones and a release build, so they need you.
7. Screenshot E, rainbow stars: needs a run within par, by hand.
8. GIFs 6 and 7, and screenshot D, if time allows.

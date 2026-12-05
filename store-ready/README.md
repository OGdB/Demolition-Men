# Store-ready: Demolition Men on Google Play

Everything the Play Console listing and the first ads need, one folder per Play Console slot.
Made on 5 December 2026 from the Clip Lab takes with `tools/media/media.py` (`store`, `edit`, `make`).

## Main store listing (Play Console ▸ Grow ▸ Store presence ▸ Main store listing)

| Slot | Folder | Files | Size |
|---|---|---|---|
| App icon | `app-icon/` | `icon-512.png` | 512×512, 32-bit PNG |
| Feature graphic | `feature-graphic/` | `feature-graphic-1024x500.png` | 1024×500, 24-bit PNG |
| Phone screenshots | `phone-screenshots/` | `01`–`05` | 1920×1080 (16:9) |
| 7-inch tablet screenshots | `7-inch-tablet-screenshots/` | `01`–`05` | 2560×1440 (16:9) |
| 10-inch tablet screenshots | `10-inch-tablet-screenshots/` | `01`–`05` | 3840×2160 (16:9) |
| Chromebook screenshots | `chromebook-screenshots/` | `01`–`05` | 1920×1080 (16:9) |
| Video | not a file | Play takes a YouTube link: upload `videos/trailer.mp4` to YouTube (public or unlisted, ads off) and paste the URL | |

Every screenshot set holds the same five shots, in this order. Upload them in this order:
1. `01-weak-point`: FIND THE WEAK POINT
2. `02-tower`: TOPPLE THE TOWER
3. `03-co-op`: WRECK IT WITH A FRIEND
4. `04-dynamite`: BRING DYNAMITE
5. `05-wrecking-ball`: SWING THE WRECKING BALL

Alt text for each screenshot is in `screenshot-alt-text.txt`.
The captions avoid the words Play refuses: no ranking, price or call to action.
Foldable and XR screenshots are skipped. Play doesn't require them, and the game has no XR build.

Three more screenshots are planned but missing: the level select, the results screen and the looks shop (`content-work/edits/store.json`, 06–08).
They need menu stills in `content-work/media/stills/` first. After that, `python tools/media/media.py store content-work/edits/store.json` makes all eight.

## Videos (`videos/`, not in git: 160 MB)

| File | Length | Size | What |
|---|---|---|---|
| `trailer.mp4` | 34.9 s | 1920×1080 | The store trailer, for YouTube and the listing |
| `ad-concept-1-one-hit.mp4` | 15 s | 1080×1920 | One hit, whole building |
| `ad-concept-2-where-would-you-hit-it.mp4` | 20 s | 1080×1920 | Quiz: A, B or C |
| `ad-concept-3-two-phones-standin.mp4` | 20 s | 1080×1920 | **Stand-in.** Two co-op Clip Lab takes, one above the other, where the real ad shows two phones side by side. Replace it with real phone footage (`content-work/edits/ad-concept-3-two-phones.json`: `raw/two-phones/host.mp4`, `guest.mp4`, `hands.mp4`). |
| `ad-concept-4-it-escalated.mp4` | 24.6 s | 1080×1920 | Day 1 a punch … day 7 the tower |
| `ad-concept-5-meet-the-crew.mp4` | 26 s | 1080×1920 | The crew's special moves |

The ads end on the official *Get it on Google Play* badge (`brand/google-play-badge.png`).

To make the videos again: `python tools/media/media.py make content-work/edits/<cut list>.json`. With the editor closed, it records any missing takes first.

## Ad images (`ad-images/`)

Each screenshot as a still for the first ads: `-ad-191x100` (1200×628, landscape), `-ad-1x1` (1200×1200), `-ad-4x5` (1200×1500).

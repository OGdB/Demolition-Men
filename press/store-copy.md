# Store page copy

**Status:** draft, 2026-12-05. For you to paste and edit. One source for every store page and
portal, so the wording stays the same everywhere.

**Where players get it: phone app stores.** Every page here exists to send people to a phone
download. Google Play is the main store (launch week of 11 Jan 2027), the Samsung Galaxy Store
the second (no fee, section 6), and the Apple App Store maybe later (it costs $99 a year). The
web is for finding the game, not for playing it: the itch.io page (section 5) is a showcase that
links to the phone stores, and there is no browser release (roadmap D28). The portal copy
(section 7) is parked until that changes.

**The call to action, everywhere outside a store's own listing:** *Get Demolition Men on your
phone*, then one button per store that is live (Google Play, Galaxy Store, App Store), with
each store's official badge. Never inside a store's listing: Play bans calls to action in its
graphics, and Samsung bans mentioning other stores in its metadata.

Facts this copy relies on, checked against the code on 2026-12-05: 12 campaign streets in 3
cities plus the Tutorial and a daily street; 9 crew actions; online co-op through a 6-letter
room code with no account; local co-op with a gamepad per player; ranked dailies; free with
ads and a REMOVE ADS purchase. Change the copy if any of these change.

Play's metadata rules: no ranking or promotion words (best, #1, top, new, free, sale) and no
calls to action in the title, short description or graphics. The texts below keep them out of
the Play text altogether, so they can be reused anywhere.

---

## 1. Name and taglines

| Use | Text | Characters |
|---|---|---|
| Title | Demolition Men | 14 |
| Title with search subtitle (Play, 30 max) | Demolition Men: Wreck It Co-op | 30 |
| Pitch line | Find the weak point. Bring the whole building down, with a friend. | 66 |
| Play short description (80 max) | Find the weak point. Bring the whole building down, with a friend. | 66 |
| itch.io short description (one line under the title) | Co-op demolition: find the weak point, drop the whole building. | 63 |
| One-liner for posts and e-mails | A 2D co-op demolition game where one well-placed hit brings a whole building down. | 82 |
| Tweet-length (under 200) | Demolition Men: punch out the right support and the whole building comes down. Two players, one screen or two phones. Coming to phones in January. | 146 |

---

## 2. Long description

Use this for Play (it is 1,967 characters; the limit is 4,000) and, as it is, the body of the
itch.io page. Play shows the first few lines before "About this game" is opened, so the first
paragraph has to sell it alone.

```text
Find the weak point. Bring the whole building down.

Demolition Men is a loud, fast 2D demolition game. Every building stands on real supports: knock out the right column and everything above it loses its footing, floor by floor, until the street is rubble. Read the building, hit it where it hurts, and watch it fall.

WRECK IT WITH A FRIEND
Play alone or as a two-man crew. Pass a second gamepad to a friend, or play online from two phones: one hosts, the other types a six-letter room code. No account needed.

KEEP UP
The street scrolls on. Smash everything you can before the camera leaves you behind, then beat the clock to the finish for stars.

BRING THE RIGHT TOOLS
Fists, an axe, a wrecking ball and dynamite. Headbutt the ceiling, swing through glass fronts, set off gas tanks in a chain. When the crew's meter fills, call in a special move: the crane drops pallets, controlled demolition fells the next building in a 3-2-1, the site radio shakes the walls loose, and the burp... you will see.

THREE CITIES
Town by day, rust-red Port with its cranes and silos, and Neon City at night, where the lights die as the buildings go. Twelve streets to level, plus a fresh street every day and a ranked daily board.

UPGRADE YOUR CREW
Earn cash from every run. Spend it on power, health, speed, more dynamite and tougher tools, new special moves, and looks: traffic signs for heads, outfits, chains and tattoos.

FEATURES
- Support-based destruction: buildings collapse when they lose their path to the ground
- Solo, local co-op with gamepads, and online co-op between two phones
- 12 campaign streets in 3 cities, a tutorial, a daily street and ranked dailies
- 9 special moves for the crew
- Job sheets: three bonus jobs on every street
- Stars for demolition, rainbow stars for a finish within par
- Touch controls built for phones, full gamepad support
- Hand-made pixel art and a hard-rock soundtrack

Demolition Men contains ads. One purchase removes them.
```

---

## 3. Feature list (short form)

For press, the itch.io sidebar, a store with a bullet field, or a slide.

- One hit in the right place drops the whole building.
- Two players: one screen with gamepads, or online from two phones with a room code.
- Fists, axe, wrecking ball, dynamite and chain-reacting gas tanks.
- 9 crew special moves, from a crane drop to a controlled demolition.
- 3 cities, 12 streets, a daily street and a ranked daily board.
- Stars, rainbow stars, job sheets and a shop full of upgrades and looks.
- Pixel art and hard rock.

---

## 4. Tags and categories

**Google Play**
- Category: Game ▸ Action (fallback: Arcade).
- Tags (Play lets you pick up to 5 from its list): Action, Arcade, Multiplayer, Co-op,
  Pixel art. If a tag is not on Play's list, Casual or Offline are the next picks.

**itch.io** (up to 10 tags; use itch's suggested tags, no synonyms, and leave out what the
metadata fields already say, such as multiplayer and platforms)
- Genre: Action.
- Tags: `destruction`, `physics`, `co-op`, `local-co-op`, `pixel-art`, `2d`, `arcade`,
  `beat-em-up`, `short`, `funny`.
- Multiplayer fields: Local multiplayer, Server-based networked multiplayer, Co-op, Player
  count 1–2.
- Inputs: Keyboard, Gamepad, Touchscreen (only once the browser build ships; a coming-soon
  page has no inputs to list).
- Average session: A few minutes. Language: English. Accessibility: Configurable controls is
  not true yet, so leave it unticked.
- Release status: In development until launch, with "Coming to Android phones in January 2027" in the body (section 5).

**Galaxy Store**
- Category: Games ▸ Action. Age rating: from the IARC answers (cartoon violence, no blood).
- Search keywords (optional field): the search words below.

**Search words** (for store and portal keyword fields and Play's description, already used above):
demolition, destruction, wreck, building collapse, co-op, two player, dynamite, wrecking ball,
physics, pixel art.

---

## 5. itch.io page: a showcase that sends players to their phone

No playable build: the page shows the game and hands the visitor to a phone store. Set its
kind to "Games", status "In development" until launch, then "Released"; leave "Downloadable"
and "Playable in browser" off.

Body, above the long description:

```text
GET DEMOLITION MEN ON YOUR PHONE
[Google Play badge]  [Galaxy Store badge]

[trailer embed]
```

Before launch, the first line reads "Coming to Android phones in January 2027" and the badges
wait (Play's pre-registration link can stand in once it exists). Then section 2 from
"Demolition Men is a loud..." on, then the store badges again at the bottom, then YouTube,
Discord and Bluesky. itch.io lists the page under Most Recent the moment it is published, so
publish it only once it is complete.

---

## 6. Samsung Galaxy Store

No fee to register or publish (Samsung takes a share only of sales through its own
checkout). Checked 2026-12-05 against Samsung's
[Get Started](https://developer.samsung.com/galaxy-store/prepare.html),
[Register Your App](https://developer.samsung.com/galaxy-store/launch.html),
[FAQ](https://developer.samsung.com/galaxy-store/faq.html) and
[App Distribution Guide](https://developer.samsung.com/galaxy-store/distribution-guide.html).

**Listing text.** Same as Play, with one rule that matters: the metadata (title, description,
tags, screenshots, seller name) must not promote other app stores or platforms, and must not
use Samsung's names or imply a tie with Samsung. The long description in section 2 names no
store, so it goes in as it is.

| Field | Text |
|---|---|
| App title | Demolition Men |
| Short description | Find the weak point. Bring the whole building down, with a friend. |
| Description | Section 2 as it is |
| Search keywords | The search words in section 4 |
| Support e-mail, privacy policy URL | The same as on Play (the privacy page the relay serves) |
| YouTube URL (optional) | The trailer |

Samsung's pages give no character limits; the Seller Portal shows them when you fill it in.
Play's limits (30, 80, 4,000) are a safe guess.

**Graphics** (sizes in `capture-list.md` §1)
- Icon: 512×512 PNG, at most 1 MB: `brand/icon-512.png`.
- Screenshots: 4–8, 2:1 landscape, 320–3840 px a side, PNG or JPEG. Samsung gives no exact
  pixel size; 3840×1920 from the 3840×2160 masters (crop 120 px off the top and bottom) fits.
  Use the uncaptioned frames or re-caption them: a caption must not say "Google Play".
- No feature graphic or promo video required. Samsung asks for art only if it picks the game
  for an editorial feature.

**Before the first upload** (these are not listing copy, but they decide whether a Galaxy
release works):
- A commercial seller account, needed for free apps too: the organization's D-U-N-S number,
  a company-domain e-mail and a PayPal or bank account in the same country. Approval takes
  days; D-U-N-S checks up to 10 business days.
- The binary: an APK or an AAB (Samsung turns an AAB into one APK and must then hold the
  signing key). Target API 33 or higher and 64-bit: the Play build already is (API 36,
  ARM64).
- **REMOVE ADS:** the purchase goes through Unity IAP's Google Play store. Samsung recommends
  a separate package name for an app on both stores that sells through Samsung In-App
  Purchase, and a Galaxy Store build probably can't sell through Google Play. To check
  before the Galaxy build: whether Galaxy needs Samsung IAP for the purchase, or ships with
  the purchase hidden (the shop already hides it where no store sells it).
- Ads must have a visible close or skip button (AdMob's do). No login, so the review needs
  no test account.

---

---

## 7. Web portals (waits for roadmap D28)

For CrazyGames, Poki and similar, once a browser build is released. CrazyGames has no
character limits on its fields. Portal players arrive cold and decide within seconds, so the
copy says what to press.

**Description**

```text
Demolition Men is a 2D demolition game for one or two players. Every building stands on real supports: knock out the right one and the whole thing comes down. Smash your way down the street before the camera leaves you behind, set off dynamite and gas tanks, swing a wrecking ball through glass, and finish within par for rainbow stars. Play with a friend on the same keyboard, or online with a six-letter room code.
```

**Controls** (from `KeyLayout`; check them against the browser build before posting)

```text
One player: A/D or arrows move, Space/W/Up jump, Z or F hit, X or R dynamite, C special move, Q/E switch weapon, mouse wheel zoom.
Two players on one keyboard: left half A/D, W or Space, F hit, R dynamite, G special, Q/E weapon; right half arrows, Up jump, K hit, O dynamite, L special, U/I weapon.
Gamepad and touch supported.
```

Escape and Ctrl/Cmd+W are a problem on CrazyGames (Escape leaves fullscreen); the pause key (Esc)
needs another binding in the portal build. Note it in the D28 work.

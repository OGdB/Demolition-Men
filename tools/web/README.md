# The browser build on oeds.space

The WebGL build plays at <https://oeds.space/play/demolition-men/> (and on the project page
`oeds.space/p/demolition-men`). The portfolio site (`~/oeds-portfolio` on the VPS, container
`oeds-portfolio`) serves it from its data folder: `~/oeds-portfolio/data/games/<game id>/`, with
`index.html` (the site's own loading page in Ogee style, not Unity's template), `Build/` and
`StreamingAssets/`. The page asks for every build file with `?v=YYYYMMDD-HHMM` behind it, so a
new build gets a new version and no browser loads the old one from its cache.

## 1. Build

In the editor: **Tools ▸ Demolition ▸ Build ▸ WebGL for oeds.space**. From a terminal, with the
editor closed:

```
"$UNITY" -batchmode -quit -projectPath "Demolition Men" -buildTarget WebGL \
  -executeMethod WebBuild.BuildCli -logFile -
```

Both make `Demolition Men/Builds/WebGL/` (the same build the itch.io upload sends) and write its
version, the local time of the build, to `Builds/WebGL.version`, e.g. `20261205-1600`. When
nothing in `Assets/`, `Packages/` or `ProjectSettings/` changed since the last build, they keep
that build and its version. Gzip compression with the decompression fallback (Player Settings)
makes the `.unityweb` files the page loads.

## 2. Deploy

```
tools/web/deploy.sh <ssh-target>            # the build that is there
UNITY=/path/to/Unity tools/web/deploy.sh --build <ssh-target>   # build first, then deploy
```

`<ssh-target>` is your SSH host for the VPS (an alias from `~/.ssh/config`, or `user@host`);
it needs key login, since the script runs `ssh` with `BatchMode`, and `rsync` on both ends.
The script:

1. checks the build has its four files and a version;
2. copies `Build/` and `StreamingAssets/` into `<game dir>.new/` next to the live folder;
3. copies the live `index.html` there with every `?v=…` changed to the new version (the page
   itself is never taken from the repo, so edits made on the site stay);
4. moves the live folder to `~/demolition-web-backups/<game id>-<old version>` and the new one
   into its place, in one go, so nobody gets half an upload; keeps the last 5 backups;
5. fetches the page and each build file from the site and fails if any isn't served.

Settings (environment, all optional): `GAME_DIR` (the game folder from the login's home,
default the current game id under `oeds-portfolio/data/games/`), `SITE` (where it is checked,
default `https://oeds.space/play/demolition-men`), `KEEP` (backups kept, default 5). No password
or key goes in the repo: SSH uses your own.

## Going back

On the VPS, put the previous build back (the version is in the backup's name):

```
cd ~/oeds-portfolio/data/games
mv <game id> ~/demolition-web-backups/<game id>-broken
mv ~/demolition-web-backups/<game id>-<version> <game id>
```

## Not yet

The invite link (`GameConfig.playUrl`, `docs/hit-plan.md` §4.2) expects each version's build in
its own folder, `<playUrl>/<Application.version>/`. This deploy keeps one folder; once
`playUrl` is set, deploy per version as well.

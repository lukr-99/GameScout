# Releasing GameScout

GameScout ships as a per-user Windows installer, and the app checks GitHub Releases for updates on
launch. Cutting a release is fully automated by tagging.

> **Update discovery:** the repository is public, so the anonymous release API and asset downloads
> the app relies on both work — installed builds discover new tags on launch with no embedded
> credential. (While the repo was private these returned 404; keep the release repo public, or add
> explicit user authentication, for discovery to keep working.)

## Before the first release with dotnetlib
The app restores `DotNetLib.Core` and `DotNetLib.Tray` from dotnetlib's private GitHub Packages feed
(`nuget.config`). Both workflows pass the `DOTNETLIB_PACKAGES_TOKEN` repository secret (a classic PAT
with `read:packages`) to restore. Check it exists with `gh secret list` before pushing a tag; without
it restore fails and no release is made.

## How a release works
1. Bump `<VersionPrefix>` in `Directory.Build.props` (e.g. `0.4.0`) and commit.
2. Tag and push:
   ```bash
   git tag v0.4.0
   ```
   ```bash
   git push origin v0.4.0
   ```
3. The **Release** workflow (`.github/workflows/release.yml`) runs on the tag:
   - runs the tests,
   - `dotnet publish` the app self-contained for `win-x64`,
   - builds `GameScoutSetup-<version>.exe` with Inno Setup,
   - writes `GameScoutSetup-<version>.exe.sha256` (`sha256sum` format),
   - creates a GitHub Release and attaches both files.
4. Existing installs (0.4.0 and later) find the newer tag on launch (dotnetlib's `UpdateService`),
   show a tray notification, and offer **Install update** in the tray menu and in Settings > Updates.
   Install downloads the installer to `%LOCALAPPDATA%\GameScout\updates`, checks it against the
   `.sha256`, starts it with `/SILENT /SUPPRESSMSGBOXES /NORESTART /SP-` and exits. Setup replaces the
   files and starts GameScout again (the `[Run]` entry with `Check: WizardSilent`).
5. A release without the `.sha256` is never installed automatically; the app opens the release page
   instead, which is also the manual path.

> **0.2.0 and 0.3.0 cannot update themselves.** Their "Download update" item only opens the installer
> link in the browser. Install 0.4.0 once by hand; later versions then update in place.

## Building the installer locally (Windows)
```bash
dotnet publish src/GameScout.App/GameScout.App.csproj -c Release -r win-x64 --self-contained true -o publish
iscc /DAppVersion=0.3.0 installer/GameScout.iss   # needs Inno Setup 6 (ISCC.exe on PATH)
```
The installer lands in `installer/dist/`.

## Versioning
- App/assembly version comes from `Directory.Build.props` `<VersionPrefix>`; CI overrides it from the
  tag via `-p:Version=<tag>`.
- Debug builds append a `-dev` suffix (`<VersionSuffix>`), so a locally-run test instance shows
  e.g. `GameScout 0.3.0-dev` in its title bar and tray tooltip while a release shows `GameScout 0.3.0`.
  The suffix only affects the informational version; `AssemblyVersion` stays numeric.
- The update checker compares `major.minor.build` of the running assembly against the latest release
  tag (a leading `v` and any pre-release suffix are ignored). Keep tags as `vX.Y.Z`.

## Update pieces
```text
GitHubReleaseSource (dotnetlib) -> UpdateService.CheckForUpdateAsync (dotnetlib, version compare)
  -> UpdateInstaller (GameScout.Core: HTTPS only, .sha256 check, private folder)
  -> IInstallerLauncher (App: ProcessInstallerLauncher) -> app exits -> Setup restarts the app
```
`UpdateCoordinator` holds the state the tray and Settings show. A `-dev` build checks but never
installs a release over itself.

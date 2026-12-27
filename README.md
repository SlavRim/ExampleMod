# ExampleMod

Standalone example mod repository for **SlavRim.ModSdk**. It demonstrates the layout
a normal mod uses when it consumes the SDK from NuGet: C# source, assets, translations,
multi-version configuration, local path setup, deployment, and verification.

This folder is self-contained. It does not reference the SDK source tree, so you can
copy it out of this repository and use it as the starting point for your own mod.
Keep `.github/workflows/`: `build.yml` builds and releases your mod, and `sdk-update.yml`
tells you when a newer SDK is out (see [CI](#ci)). `rim-mod-tool update` (which runs `sync`) keeps both current
with this repository's; to keep one you customize, add `sdk-update.ignore` or `build.ignore` to the mod's root.

## Description

The part of this section between the `DESCRIPTION` markers is the mod's description.
`rim-mod-tool sync` writes it to `Assets/About/About.xml` for the in-game mod list, and
`rim-mod-tool publish` uploads it to the Steam Workshop converted to BBCode. Edit it here,
not in `About.xml`. See
[Workshop description from the README](https://github.com/SlavRim/ModSdk/blob/main/docs/usage/workshop-description.md)
for what Markdown is supported.

<!-- DESCRIPTION:START -->
**ExampleMod** is the template mod for the [SlavRim Mod SDK](https://github.com/SlavRim/ModSdk).
It adds no gameplay. On startup it logs *Hello, world!* and the build that was loaded
(game version, target framework, configuration, and commit), so you can see which
assembly RimWorld picked.

### What the SDK does for it

- **One project for every game version**: RimWorld 1.3 to 1.7 are built from the same
  `src/` folder, each against its own reference assemblies and .NET target.
  - Version-specific code uses symbols such as `RW_1_7` and `RW_1_6_OR_GREATER`.
  - `LoadFolders.xml` makes the game load the right assembly.
- **Generated metadata**: `rim-mod-tool sync` keeps `LoadFolders.xml`, the supported
  versions, the packageId, and this description up to date.
- **Build, deploy, launch**: every build is copied into the game's Mods folder, and
  `rim-mod-tool dev` also starts the game and streams its log.
- **Release pipeline**: CI builds and verifies every version and packages a zip, and
  `rim-mod-tool publish` uploads the mod to the Steam Workshop.

### Links

- [Source code](https://github.com/SlavRim/ExampleMod)
- [SDK documentation](https://github.com/SlavRim/ModSdk/tree/main/docs)
<!-- DESCRIPTION:END -->

## Package pins

- `global.json` and `src/ExampleMod.csproj` pin `SlavRim.ModSdk`.
- `.config/dotnet-tools.json` pins `SlavRim.ModTool`.
- Keep them in sync when upgrading.

They are restored from NuGet by default, so no `Directory.Build.props` or manual SDK
import is required.

For local SDK development, copy the SDK repository's `NuGet.config.example` to
`NuGet.config`, pack the packages into `artifacts/local-packages`
(`rim-sdk-tool pack --release --version X.Y.Z --output artifacts/local-packages`), pin that version
with `rim-mod-tool update --package-version X.Y.Z`, and then build.
Delete `NuGet.config` to restore from nuget.org again.

## How the SDK is wired

- `global.json` pins the .NET SDK and the MSBuild SDK package.
- `src/ExampleMod.csproj` uses the SDK as its project SDK:
  `<Project Sdk="SlavRim.ModSdk">`.
- `versions.json` defines the supported game versions.
- `Generated/` contains files produced by `rim-mod-tool sync`.

The SDK finds the mod root by walking up to `versions.json`, so no
`Directory.Build.props` or manual import is required.

## Publicized game assemblies

`Assembly-CSharp` is publicized by default with `Krafs.Publicizer`, so internal game
members are available to mod code.

Disable it for a build with:

```powershell
dotnet build src/ExampleMod.csproj -p:PublicizeGameAssemblies=false
```

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- Optional: an installed game for local references, deployment, and F5.

Restore the CLI once after cloning:

```powershell
dotnet tool restore
```

## Quick start

```powershell
dotnet build src/ExampleMod.csproj                  # default version, debug configuration
dotnet build src/ExampleMod.csproj -c 1.6_DEBUG     # a specific game version
```

When building the solution directly, pass the configuration explicitly:

```powershell
dotnet build ExampleMod.slnx -c 1.7_DEBUG
```

To discover the installed game and generate local paths / IDE launch profiles:

```powershell
dotnet tool run rim-mod-tool setup
```

## Supported versions

<!-- VERSIONS:START -->
| Configuration | Game | Target framework | Reference package |
|---|---|---|---|
| `1.3` / `1.3_DEBUG` | 1.3 | `net48` | `Krafs.Rimworld.Ref 1.3.3389` |
| `1.4` / `1.4_DEBUG` | 1.4 | `net48` | `Krafs.Rimworld.Ref 1.4.3901` |
| `1.5` / `1.5_DEBUG` | 1.5 | `net48` | `Krafs.Rimworld.Ref 1.5.4409` |
| `1.6` / `1.6_DEBUG` | 1.6 | `net48` | `Krafs.Rimworld.Ref 1.6.4871` |
| `1.7` / `1.7_DEBUG` | 1.7 | `net10.0` | `Krafs.Rimworld.Ref 1.7.5028` |
<!-- VERSIONS:END -->

1.7 targets the .NET 10 runtime (WaylithCLR). Its assemblies live in the game root
rather than a `Managed` subfolder.

## Daily development

```powershell
dotnet tool run rim-mod-tool dev --version 1.7                 # build, deploy, launch, tail Player.log
dotnet tool run rim-mod-tool dev --version 1.7 --no-launch --no-tail
dotnet tool run rim-mod-tool build                             # build and deploy every supported version (Debug)
dotnet tool run rim-mod-tool build -c Release                  # build and deploy every supported version (Release)
dotnet tool run rim-mod-tool verify                            # build all versions (Release) and validate output
dotnet tool run rim-mod-tool verify --version 1.7 --no-build
dotnet tool run rim-mod-tool update                            # update SDK/tool pins to latest NuGet versions
dotnet tool run rim-mod-tool version patch                     # tag and push the next release (see Releasing)
dotnet tool run rim-mod-tool publish --change-note "..."       # upload the tagged release to the Steam Workshop
```

`build` and `dev` build the `_DEBUG` configuration by default and `verify` builds
Release; pass `-c Release` or `-c Debug` to choose. `dev` works on Windows, macOS, and
Linux.

Every build deploys to the game's `Mods` folder when a game install is known for that
version (see below), including builds started from an IDE. Pass `--no-deploy`, or set
`<Deploy>false</Deploy>`, to skip it. Without an install, deploying is skipped silently.

Builds compile against the installed game's assemblies when its install is known, its
`Version.txt` matches, and `versions.json` allows local references for the version
(`localRefsSupported`); otherwise against the `Krafs.Rimworld.Ref` NuGet package, so a
build works without the game. `--refs Local` or `--refs NuGet` forces one (MSBuild:
`-p:UseLocalGameAssemblies=true|false`). Reference assemblies contain no method bodies;
local game assemblies do. For 1.7, the game root is the local assemblies directory.
`publish` and `package --build` always use NuGet references, for reproducible releases.

The examples use `dotnet tool run rim-mod-tool` for the pinned local tool. If you
install the tool globally, use `rim-mod-tool` directly.

## Paths and precedence

`LocalPaths.props` is a git-ignored file in the mod root. It tells the SDK and CLI
where your local RimWorld installs are.

Generate it automatically:

```powershell
dotnet tool run rim-mod-tool setup
```

Or copy `LocalPaths.props.example` to `LocalPaths.props` and edit it manually:

```xml
<Project>
	<PropertyGroup>
		<GameDir Condition="'$(GameVersion)' == '1.6'">D:\Steam\steamapps\common\RimWorld 1.6\</GameDir>
		<GameDir Condition="'$(GameVersion)' == '1.7'">D:\Steam\steamapps\common\RimWorld\</GameDir>
	</PropertyGroup>
</Project>
```

- `GameDir` is the game install for the version being built: builds deploy to its
  `Mods` folder and, where allowed, compile against its assemblies. The SDK and the CLI
  (`dev`, `setup`, launch profiles) read the same entries.
- For 1.7+, point at the game root (the folder containing `RimWorld.exe` and
  `Assembly-CSharp.dll`); the managed subdirectory is empty.
- `RimWorldDir` from SDK versions before 0.3 is no longer read; the build warns when it
  is set. Rename it to `GameDir`, or regenerate the file with `setup --force`.

`GameDir` is resolved in this order:

1. MSBuild global property (`-p:GameDir=...`); `dev` passes the install it launches
2. `LocalPaths.props`
3. Environment variable `GAME_DIR`
4. Steam auto-detection in the SDK (only an install whose `Version.txt` matches)

Deploying, and compiling against local assemblies, refuse a game directory whose
`Version.txt` does not match the selected game version.

`dotnet tool run rim-mod-tool setup` writes both `LocalPaths.props` and
`src/Properties/launchSettings.json` (git-ignored), with profiles that run
`rim-mod-tool dev` for the installed game versions. Re-run setup to refresh the
profiles, or edit `LocalPaths.props.example` by hand.

## Output layout

Every build produces a complete, game-ready mod folder:

```
ExampleMod/build/ExampleMod/
  About/
  Languages/
  LoadFolders.xml
  1.3/Assemblies/ExampleMod.dll
  1.4/Assemblies/ExampleMod.dll
  1.5/Assemblies/ExampleMod.dll
  1.6/Assemblies/ExampleMod.dll
  1.7/Assemblies/ExampleMod.dll
  1.7/build-info.json
```

`LoadFolders.xml` selects the matching version folder at runtime. Each version
folder also contains `build-info.json` with the mod version, game version, target
framework, configuration, git commit, and the UTC compile time of the assembly.

The mod version is not written anywhere in the project: it comes from the nearest `vX.Y.Z`
git tag (`1.2.0` on the tagged commit, `1.2.1-dev.3` three commits later, `0.0.0-dev`
without tags). To release a version, tag it with `rim-mod-tool version` (see
[Releasing](#releasing)). See
[Mod version](https://github.com/SlavRim/ModSdk/blob/main/docs/usage/build-and-deploy.md#mod-version).

At startup the mod logs:

```
[ExampleMod] 1.2.1-dev.3, target 1.7 (net10.0), 1.7_DEBUG, commit 846d66f
```

The same values are embedded as `AssemblyMetadataAttribute`s and read by the
`BuildMetadata` class the SDK generates in the project's `RootNamespace`
(`BuildMetadata.Summary`, `.Version`, `.PackageId`, ...). See
[Build metadata](https://github.com/SlavRim/ModSdk/blob/main/docs/usage/build-and-deploy.md#build-metadata).

## Releasing

A release is a `vX.Y.Z` tag. Commit and push your changes, then tag the commit:

```powershell
dotnet tool run rim-mod-tool version patch       # 1.2.0 -> 1.2.1; or minor, major
dotnet tool run rim-mod-tool version 1.3.0       # an explicit version
```

`version` fetches the remote's tags, refuses a version that is not above the latest
`vX.Y.Z` tag (`patch`, `minor` and `major` bump that tag, starting from `0.0.0`), tags the
current commit and pushes the tag. It asks before tagging when the working tree has
uncommitted changes, and offers to push the current branch first when the remote does not
have the commit yet. If the tag push fails, the local tag is deleted again, so you can rerun
it. `--yes` answers every question with yes (required without a terminal), `--remote NAME`
picks the remote (default: the one the branch tracks, then `origin`), and `--no-push` only
tags locally. The same by hand:

```powershell
git tag v1.3.0
git push origin v1.3.0
```

Pushing the tag runs [CI](#ci), which builds the tagged version and attaches
`<ModName>.zip` to a GitHub release.

### Publishing to the Steam Workshop

`rim-mod-tool publish` builds every game version in Release, runs `verify`, and uploads
the mod through the Steamworks API. The Steam client must be running and logged in to an
account that owns RimWorld. Publish from the tagged commit: `publish` refuses a build that
is not a release version (`1.2.1-dev.3`, `0.0.0-dev`) unless `--force` is passed.

The first publication creates the Workshop item, private until you change its visibility,
and saves its id to `Assets/About/PublishedFileId.txt`; commit that file:

```powershell
dotnet tool run rim-mod-tool publish --create --change-note "First release"
```

Later publications update that item:

```powershell
dotnet tool run rim-mod-tool version patch
dotnet tool run rim-mod-tool publish --change-note "Fix a crash when loading saves"
```

An update uploads the content and the tags (`Mod` plus every supported game version), and
keeps the title and description edited on Steam (unless `--sync-metadata`), the preview
image (unless `--sync-preview`), and the visibility (unless `--visibility`). The
description comes from the [Description](#description) section, and the preview from
`Assets/About/Preview.png`, or `Preview.gif` for an animated one (at most 1 MB).

`--dry-run` builds, verifies, and lists everything that would be uploaded without
contacting Steam. See
[Publishing to the Steam Workshop](https://github.com/SlavRim/ModSdk/blob/main/docs/usage/publishing.md)
for the full requirements and options.

## Version definitions

`versions.json` is the only file you edit to add, remove, or update a game version:

- `version`
- `targetFramework` (`net48` or `net10.0`)
- `refPackage` (`Krafs.Rimworld.Ref` version)
- `harmony` (optional `Lib.Harmony` version for mods that set `<Harmony>true</Harmony>`)
- `executable`
- `managedSubdir` (empty means the game root, as used by 1.7+)
- `localRefsSupported`
- `experimental`

`defaultVersion` selects the target when building the project without `-c`.

`rim-mod-tool sync` generates (the build fails when they are out of date):

- `Generated/Versions.g.props`
- `Generated/VersionSelection.g.props`
- `ExampleMod.slnx` configurations
- `Assets/LoadFolders.xml`
- `Assets/About/About.xml` `supportedVersions`, and `packageId` from the project's
  `<PackageId>` (left alone when the project sets none)
- `Assets/About/About.xml` `description`, from the [Description](#description) section
- the table above

Do not edit generated files by hand. Run:

```powershell
dotnet tool run rim-mod-tool sync
```

To remove a version, delete its entry and run the same command.

## Adding a new game version

```powershell
dotnet tool run rim-mod-tool add-version --version 1.8 --ref-package 1.8.5033
```

The command adds one entry to `versions.json` and regenerates all derived files.

Options:

- `--experimental` — allow CI to fail this version.
- `--make-default` — make it the target of the default `_DEBUG` build.
- `--target-framework`, `--executable`, `--managed-subdir` — legacy
  `Managed`-based versions.
- `--local-refs-supported` — allow compiling this version against a local game install.

Then add `Assets/1.8/` only if that version needs its own XML:

```powershell
dotnet tool run rim-mod-tool verify --version 1.8
```

## Version-specific code

Use the generated configuration symbols instead of checking configuration names:

```csharp
#if RW_1_7_OR_GREATER
// 1.7+ API
#endif

#if RW_1_6
// exactly 1.6
#endif
```

Available symbols: `RW_1_3` … `RW_1_7`, and `RW_1_3_OR_GREATER` … `RW_1_7_OR_GREATER`.
`DEBUG` is defined for `_DEBUG` configurations.

## CI

`.github/workflows/build.yml` is the example standalone pipeline:

- restores the pinned `rim-mod-tool`
- checks generated files with `sync --check`
- builds and verifies all versions in Release with `verify`
- packages the universal mod zip as `<ModName>.zip`, with `ModName` read from the project,
  so the workflow needs no changes when the mod is renamed or copied
- creates a GitHub release with the zip for `v*` tags (see [Releasing](#releasing))

`.github/workflows/sdk-update.yml` keeps the mod on the latest SDK. It is opt-in, through the
Actions variable `SDK_UPDATE_CHECK`, set in the repository or once for a whole organization
(a repository value overrides the organization's):

| `SDK_UPDATE_CHECK` | What happens |
|---|---|
| unset | Nothing on a schedule. *Actions → sdk-update → Run workflow* lists newer `SlavRim.ModSdk` / `SlavRim.ModTool` versions in the run summary. |
| `issue` | Weekly, one "SDK update available" issue stays open while a newer version exists and closes once the pins are current. Close it by hand to skip that version until a newer one is out. No secrets needed. |
| `pr` | Weekly, by hand, and right after each SDK release: pins the new version and runs `update` (which runs `sync`, also updating `sdk-update.yml`, `build.yml`, `AGENTS.md` and `.editorconfig` to ExampleMod's latest, except one with an `sdk-update.ignore`, `build.ignore`, `AGENTS.ignore` or `editorconfig.ignore` file) and `verify`, and opens an "Update SDK to X" PR. A run after a release waits until NuGet serves the new version. Every run syncs even when the pins are current, so changes to ExampleMod's synced files arrive without an SDK release, as a "Sync files with template" PR; nothing is opened when `sync` changes nothing. |
| `merge` | As `pr`, then lands the PR as one commit once its CI passes. If the default branch's last commit is an earlier SDK update or sync, that commit is replaced instead, so back-to-back updates don't leave a trail of commits. |

`pr` and `merge` work best with a GitHub App: put its id in the Actions variable
`SDK_BOT_APP_ID` and its private key in the secret `SDK_BOT_PRIVATE_KEY`, and install it on
the repository with Contents and Pull requests read/write, and Workflows read/write so the
PR can include the updated workflows (without it, the PR leaves them as they are). In the SlavRim organization this
is already set up; install the app on a mod's repository and each SDK release reaches it
within minutes. Without an app, the workflow uses `GITHUB_TOKEN`: enable *Allow GitHub
Actions to create and approve pull requests*, and note that GitHub starts no CI on such a PR
(close and reopen it to run CI), so `merge` leaves it open. If a ruleset requires approvals,
add the app as a bypass actor so `merge` can merge without one. Replacing the previous update
force-pushes the default branch, which the bypass must also allow (a ruleset bypass does; classic
branch protection needs the app under *Allow force pushes*); otherwise the update is added as a
new commit. A tagged commit, or an update that was squash-merged by hand, is never replaced.

Changes an SDK release needs beyond the pins can be prepared on a branch named
`sdk/<version>`, e.g. `sdk/0.4.0`; the update PR then comes from that branch, so they merge
together with the pin bump. `merge` merges such a branch with a merge commit instead of
squashing it, so its commits stay on the default branch.

This repository uses `merge`.

To update by hand:

```powershell
dotnet tool run rim-mod-tool update   # recommended: updates the pins, then runs sync
dotnet tool run rim-mod-tool verify
```

In `SlavRim/ExampleMod` itself, the workflow runs a different job: it does the update and
opens a PR, merged once its CI passes, whenever SlavRim/ModSdk publishes a version.

## Repository files

- `global.json` — .NET SDK and MSBuild SDK package pins.
- `.config/dotnet-tools.json` — pinned `rim-mod-tool` CLI.
- `.github/workflows/build.yml` — CI build, verify, package, and release pipeline.
- `.github/workflows/sdk-update.yml` — opt-in SDK update checks, issues, or PRs (`SDK_UPDATE_CHECK`).
- `ExampleMod.slnx` — solution with one configuration per game version.
- `src/` — C# mod project.
- `Assets/` — `About`, translations, and `LoadFolders.xml`.
- `Assets/About/PublishedFileId.txt` — the Workshop item id, written by the first `publish --create`.
- `Generated/` — version metadata generated by `rim-mod-tool`.
- `LocalPaths.props.example` — local game path template.

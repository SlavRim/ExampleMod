# ExampleMod

Standalone example mod repository for **SlavRim.ModSdk**. It demonstrates the layout
a normal mod uses when it consumes the SDK from NuGet: C# source, assets, translations,
multi-version configuration, local path setup, deployment, and verification.

This folder is self-contained. It does not reference the SDK source tree, so you can
copy it out of this repository and use it as the starting point for your own mod.

## Package pins

- `global.json` and `src/ExampleMod.csproj` pin `SlavRim.ModSdk`.
- `.config/dotnet-tools.json` pins `SlavRim.ModTool`.
- Keep them in sync when upgrading.

They are restored from NuGet by default, so no `Directory.Build.props` or manual SDK
import is required.

For local SDK development, copy the SDK repository's `NuGet.config.example` to
`NuGet.config`, pack the packages into `artifacts/local-packages`, and then build.
Delete `NuGet.config` to restore from nuget.org again.

## How the SDK is wired

- `global.json` pins the .NET SDK and the MSBuild SDK package.
- `src/ExampleMod.csproj` uses the SDK as its project SDK:
  `<Project Sdk="SlavRim.ModSdk">`.
- `versions.json` defines the supported game versions.
- `Generated/` contains files produced by `rim-mod-tool sync-versions`.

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
dotnet tool run rim-mod-tool build                             # build every supported version (Debug)
dotnet tool run rim-mod-tool build --release                   # build every supported version (Release)
dotnet tool run rim-mod-tool verify                            # build all versions and validate output
dotnet tool run rim-mod-tool verify --version 1.7 --no-build
dotnet tool run rim-mod-tool update                            # update SDK/tool pins to latest NuGet versions
```

`dev` builds and deploys the selected version's `_DEBUG` configuration by default;
pass `--release` for a release build. It works on Windows, macOS, and Linux, and
automatically uses local game assemblies where supported. For 1.7, the game root is
used as the local assemblies directory. Use `--nuget-refs` to force NuGet reference
assemblies instead.

`build` uses NuGet reference assemblies by default so it works without an installed
game. Pass `--local-refs` to compile against the installed game. Reference assemblies
contain no method bodies; local game assemblies do.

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
	<ItemGroup>
		<RimWorldInstall Include="1.6">
			<Path>D:\Steam\steamapps\common\RimWorld 1.6\</Path>
		</RimWorldInstall>
		<RimWorldInstall Include="1.7">
			<Path>D:\Steam\steamapps\common\RimWorld\</Path>
		</RimWorldInstall>
	</ItemGroup>

	<Choose>
		<When Condition="'$(GameVersion)' == '1.6'">
			<PropertyGroup>
				<RimWorldDir>D:\Steam\steamapps\common\RimWorld 1.6\</RimWorldDir>
				<GameDir>D:\Steam\steamapps\common\RimWorld 1.6\</GameDir>
			</PropertyGroup>
		</When>
		<When Condition="'$(GameVersion)' == '1.7'">
			<PropertyGroup>
				<RimWorldDir>D:\Steam\steamapps\common\RimWorld\</RimWorldDir>
				<GameDir>D:\Steam\steamapps\common\RimWorld\</GameDir>
			</PropertyGroup>
		</When>
	</Choose>
</Project>
```

- `RimWorldInstall` items are used by the CLI for `dev`, setup, and launch.
- The `Choose` blocks set `RimWorldDir`/`GameDir` for the active `GameVersion` and are
  used by the SDK build.
- Keep both sections in sync.
- Directories must end with a path separator.
- `RimWorldDir` is the game install used for local references.
- `GameDir` is used for deployment and defaults to `RimWorldDir` when omitted.
- For 1.7+, point at the game root (the folder containing `RimWorld.exe` and
  `Assembly-CSharp.dll`); the managed subdirectory is empty.
- The generated `Choose` blocks set `UseLocalGameAssemblies=true`, so IDE builds use
  local game assemblies. `rim-mod-tool build` still defaults to NuGet; use
  `--local-refs` to force local references.

Paths are resolved in this order:

1. MSBuild global properties (`-p:RimWorldDir=...`, `-p:GameDir=...`)
2. `LocalPaths.props` (`RimWorldInstall` items plus per-version `Choose` blocks)
3. Environment variables (`RIMWORLD_DIR`, `GAME_DIR`)
4. Steam auto-detection in the SDK

Deployment refuses to copy a build into a game directory whose `Version.txt` does
not match the selected game version.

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
folder also contains `build-info.json` with the game version, target framework,
configuration, git commit, and UTC build time.

At startup the mod logs:

```
[ExampleMod] target 1.7 (net10.0), 1.7_DEBUG, commit 846d66f
```

The same values are embedded as `AssemblyMetadataAttribute`s and read by
`src/Core/BuildMetadata.cs`.

## Version definitions

`versions.json` is the only file you edit to add, remove, or update a game version:

- `version`
- `targetFramework` (`net48` or `net10.0`)
- `refPackage` (`Krafs.Rimworld.Ref` version)
- `executable`
- `managedSubdir` (empty means the game root, as used by 1.7+)
- `localRefsSupported`
- `experimental`

`defaultVersion` selects the target when building the project without `-c`.

`rim-mod-tool sync-versions` generates:

- `Generated/Versions.g.props`
- `Generated/VersionSelection.g.props`
- `ExampleMod.slnx` configurations
- `Assets/LoadFolders.xml`
- `Assets/About/About.xml` `supportedVersions`
- the table above

Do not edit generated files by hand. Run:

```powershell
dotnet tool run rim-mod-tool sync-versions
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
- `--target-framework`, `--executable`, `--managed-subdir`, `--local-refs` — legacy
  `Managed`-based versions.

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
- checks generated files with `sync-versions --check`
- builds and verifies all versions with `verify --release`
- packages the universal mod zip
- creates a GitHub release for `v*` tags

## Repository files

- `global.json` — .NET SDK and MSBuild SDK package pins.
- `.config/dotnet-tools.json` — pinned `rim-mod-tool` CLI.
- `.github/workflows/build.yml` — CI build, verify, package, and release pipeline.
- `ExampleMod.slnx` — solution with one configuration per game version.
- `src/` — C# mod project.
- `Assets/` — `About`, translations, and `LoadFolders.xml`.
- `Generated/` — version metadata generated by `rim-mod-tool`.
- `LocalPaths.props.example` — local game path template.

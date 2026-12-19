# AGENTS.md

Instructions for working in this RimWorld mod repository.

## Tool

The CLI is pinned in `.config/dotnet-tools.json` and restored with:

```powershell
dotnet tool restore
```

Run the local tool with:

```powershell
dotnet tool run rim-mod-tool <command>
```

A global install is also fine:

```powershell
dotnet tool install -g SlavRim.ModTool
rim-mod-tool <command>
```

The command examples below use `rim-mod-tool`; with the local tool, prefix them with
`dotnet tool run`.

## Common commands

```powershell
rim-mod-tool setup                       # detect RimWorld and write local paths/profiles
rim-mod-tool sync                        # regenerate version-derived files
rim-mod-tool build                       # build and deploy every supported version, debug configs
rim-mod-tool build -c Release            # build and deploy every supported version, release configs
rim-mod-tool build --version 1.7         # build one game version
rim-mod-tool dev --version 1.7           # build, deploy, launch, tail Player.log
rim-mod-tool verify                      # build all versions (Release) and validate the output
rim-mod-tool verify --version 1.7 --no-build
rim-mod-tool verify -c Debug             # validate the debug build instead
rim-mod-tool package --build             # build Release and package a universal zip
rim-mod-tool update                      # update SDK/tool pins to latest NuGet versions
rim-mod-tool update --check              # fail when pins are out of date
```

Direct project builds:

```powershell
dotnet build src/ExampleMod.csproj
dotnet build src/ExampleMod.csproj -c 1.6_DEBUG
dotnet build ExampleMod.slnx -c 1.7_DEBUG
```

## Source of truth

`versions.json` defines the supported game versions and `defaultVersion`.

Edit `versions.json`, then run:

```powershell
rim-mod-tool sync
```

The tool regenerates:

- `Generated/Versions.g.props`
- `Generated/VersionSelection.g.props`
- `Assets/LoadFolders.xml`
- `Assets/About/About.xml` `supportedVersions`, and `packageId` from `<PackageId>` in `src/ExampleMod.csproj`
- `Assets/About/About.xml` `description`, from the `DESCRIPTION` section of `README.md` (edit the README, not `About.xml`)
- `ExampleMod.slnx` configurations
- the version table in `README.md`

Do not edit generated files by hand. Remove a version by deleting its
`versions.json` entry and running `sync`.

Add a version with:

```powershell
rim-mod-tool add-version --version 1.8 --ref-package 1.8.5033
```

## Layout

- `src/` — C# project and source.
- `src/Properties/` — launch settings.
- `Assets/` — game-facing XML, `About`, languages, and `LoadFolders.xml`.
- `Generated/` — generated version metadata.
- `build/ExampleMod/` — packaged, game-ready output.
- `LocalPaths.props` — local machine paths, generated and git-ignored.
- `versions.json` — supported game versions.

## Version-specific code

Use generated symbols, not configuration names:

```csharp
#if RW_1_7_OR_GREATER
// 1.7+ API
#endif

#if RW_1_6
// exactly 1.6
#endif
```

Available: `RW_1_3` … `RW_1_7`, `RW_1_3_OR_GREATER` … `RW_1_7_OR_GREATER`,
and `DEBUG` for `_DEBUG` configurations.

## Translations

Keyed strings live in `Assets/Languages/<Language>/Keyed/*.xml`; English is the reference.
When you add, rename, or remove a key, make the same change in every language folder under
`Assets/Languages/` (and any version-specific `Assets/<version>/Languages/`), translating the
text rather than copying the English. `rim-mod-tool verify` warns when a language's keys
differ from English; resolve those warnings before considering a change complete.

## Notes

- Requires .NET SDK 10.
- Game assemblies are publicized by default with `Krafs.Publicizer`. Disable with
  `-p:PublicizeGameAssemblies=false`.
- `rim-mod-tool setup` writes `LocalPaths.props` and
  `src/Properties/launchSettings.json`; both are git-ignored. The launch profiles
  run `rim-mod-tool dev` for the installed game versions.
- Run `rim-mod-tool verify` before considering a change complete.

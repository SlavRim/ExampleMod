namespace ExampleMod;

/// <summary>
/// Build information written into the assembly at compile time.
/// Useful for verifying which DLL the game actually loaded.
/// </summary>
public static class BuildMetadata
{
    public static string ModName => Get(nameof(ModName));
    public static string GameVersion => Get(nameof(GameVersion));
    public static string TargetFramework => Get(nameof(TargetFramework));
    public static string Configuration => Get(nameof(Configuration));
    public static string Commit => Get(nameof(Commit));

    public static string Summary =>
        $"target {GameVersion} ({TargetFramework}), {Configuration}, commit {Commit}";

    private static string Get(string key)
    {
        var prefix = typeof(BuildMetadata).Assembly.GetName().Name;
        return typeof(BuildMetadata).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == $"{prefix}.{key}")
            ?.Value ?? "unknown";
    }
}

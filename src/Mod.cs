global using Mod = ExampleMod.Mod;

namespace ExampleMod;

public sealed class Mod : Verse.Mod
{
    public static Mod Instance { get; private set; }
    public Mod(ModContentPack content) : base(content)
    {
        Instance = this;
        SayHelloWorld();
        Log.Message($"[{BuildMetadata.ModName}] {BuildMetadata.Summary}".Colorize(Color.cyan));
    }
    private static void SayHelloWorld([CallerFilePath] string? file = null, [CallerMemberName] string? member = null, [CallerLineNumber] int line = 0) => 
        // Language data is not loaded while mods are constructed, so translate once loading finishes.
        LongEventHandler.ExecuteWhenFinished(() =>
            Log.Message(Translations.HelloWorld(file!, member!, line).Colorize(Color.cyan)));
}
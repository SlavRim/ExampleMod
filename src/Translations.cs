namespace ExampleMod;

/// <summary>
/// Keyed translation strings. Each key is declared once here and its text lives in
/// Assets/Languages/Language_Name/Keyed/Language_Name.xml, one file per language.
/// </summary>
public static class Translations
{
    /// <summary>Translated "Hello, world!" message including the caller location.</summary>
    public static TaggedString HelloWorld(string file, string member, int line) =>
        nameof(HelloWorld).Translate(file, member, line);
}

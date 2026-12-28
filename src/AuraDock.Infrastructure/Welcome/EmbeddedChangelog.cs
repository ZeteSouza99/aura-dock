using System.Globalization;
using AuraDock.UseCases.Welcome;

namespace AuraDock.Infrastructure.Welcome;

// The changelogs are inside the program, like the dictionaries, so they always match the version in use.
public sealed class EmbeddedChangelog(CultureInfo culture) : IChangelogSource
{
    private const string EnglishName = "CHANGELOG.md";

    public string Read()
    {
        var assembly = typeof(EmbeddedChangelog).Assembly;
        // English has no code in the name, and is also what a language without a changelog reads.
        using var stream = assembly.GetManifestResourceStream($"CHANGELOG.{culture.Name}.md") ?? assembly.GetManifestResourceStream(EnglishName)
            ?? throw new InvalidOperationException($"{EnglishName} is not inside the program.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}

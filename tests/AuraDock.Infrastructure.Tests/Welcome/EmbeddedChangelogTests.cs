using System.Globalization;
using System.Reflection;
using AuraDock.Infrastructure.Languages;
using AuraDock.Infrastructure.Welcome;
using AuraDock.UseCases.Welcome;

namespace AuraDock.Infrastructure.Tests.Welcome;

public sealed class EmbeddedChangelogTests
{
    // The build may add the code of the commit after a plus sign.
    private static readonly string Version =
        typeof(EmbeddedChangelog).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];

    // A version that leaves without its changes would open an empty welcome.
    [Fact]
    public void EveryLanguageTellsWhatTheVersionInUseBrought() => Assert.All(new LanguageCatalog().Options, option =>
        Assert.True(Changelog.Find(Read(option.Code), Version)?.Groups.Count > 0));

    [Fact]
    public void ReadsTheChangelogOfTheLanguage() => Assert.True(Read("pt-BR").StartsWith("# Mudanças", StringComparison.Ordinal));

    [Theory]
    [InlineData("en-US")]
    [InlineData("fr-FR")]
    public void ReadsEnglishWhenTheLanguageHasNoChangelog(string culture) => Assert.True(Read(culture).StartsWith("# Changes", StringComparison.Ordinal));

    private static string Read(string culture) => new EmbeddedChangelog(CultureInfo.GetCultureInfo(culture)).Read();
}

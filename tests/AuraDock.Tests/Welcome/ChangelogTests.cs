using AuraDock.UseCases.Welcome;

namespace AuraDock.Tests.Welcome;

public sealed class ChangelogTests
{
    private const string Text = """
        # Changes

        The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

        ## Unreleased

        ### Added

        - Something that is not out yet.

        ## [0.2.0] - 2026-12-25

        The file manager finds again what was just used.
        Everything works in the three styles.

        ### Added

        - **Recent** in the sidebar.
        - **Extract here** opens `.7z` files.

        ### Fixed

        - An extraction that fails leaves nothing behind.

        ## [0.1.0] - 2026-12-20

        ### Fixed

        - The first correction.
        """;

    [Fact]
    public void ReadsTheSummaryAndTheGroupsOfOneVersion()
    {
        var notes = Changelog.Find(Text, "0.2.0")!;

        Assert.Equal("The file manager finds again what was just used. Everything works in the three styles.", notes.Summary);
        Assert.Equal(["Added", "Fixed"], notes.Groups.Select(group => group.Title));
        Assert.Equal(["**Recent** in the sidebar.", "**Extract here** opens `.7z` files."], notes.Groups[0].Items);
        Assert.Equal(["An extraction that fails leaves nothing behind."], notes.Groups[1].Items);
    }

    [Fact]
    public void ReadsAVersionWithoutSummary()
    {
        var notes = Changelog.Find(Text, "0.1.0")!;

        Assert.Equal("", notes.Summary);
        Assert.Equal(["The first correction."], Assert.Single(notes.Groups).Items);
    }

    [Theory]
    [InlineData("0.3.0")]
    [InlineData("0.2")]
    [InlineData("")]
    public void FindsNothingForAVersionThatIsNotThere(string version) => Assert.Null(Changelog.Find(Text, version));

    [Fact]
    public void ReadsLinesThatEndAsWindowsWritesThem()
    {
        var notes = Changelog.Find(Text.ReplaceLineEndings("\r\n"), "0.1.0")!;

        Assert.Equal(["The first correction."], Assert.Single(notes.Groups).Items);
    }
}

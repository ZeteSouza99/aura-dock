using AuraDock.Domain.AppUpdates;

namespace AuraDock.UseCases.AppUpdates;

public sealed class UpdateSearch(IReleaseSource source, string currentVersion, TimeProvider clock)
{
    // Long enough for the settings to be opened many times with one search.
    private static readonly TimeSpan AnswerLife = TimeSpan.FromHours(1);

    private readonly ReleaseVersion? current = ReleaseVersion.Parse(currentVersion);
    // The notice writes it from a timer and the settings read it from the screen.
    private volatile UpdateAnswer? last;

    // What the last search found. It is kept after the answer gets old, because a newer version stays newer.
    public AppRelease? Newer => last?.Newer;

    public bool HasRecentAnswer => last is { } answer && clock.GetUtcNow() - answer.Time < AnswerLife;

    // Null when this is already the newest one.
    public async Task<AppRelease?> FindNewerAsync()
    {
        var latest = await source.GetLatestAsync();
        var newer = latest is not null && current is not null && latest.Version.IsNewerThan(current) ? latest : null;
        last = new UpdateAnswer(newer, clock.GetUtcNow());
        return newer;
    }
}

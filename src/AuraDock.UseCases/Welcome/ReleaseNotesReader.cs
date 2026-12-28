namespace AuraDock.UseCases.Welcome;

public sealed class ReleaseNotesReader(IChangelogSource source, string currentVersion)
{
    // Null when the changelog says nothing about the version in use.
    public ReleaseNotes? Read() => Changelog.Find(source.Read(), currentVersion);
}

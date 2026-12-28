namespace AuraDock.UseCases.Welcome;

// What one version brought. The summary is empty when the version has only the lists.
public sealed record ReleaseNotes(string Summary, IReadOnlyList<ReleaseNotesGroup> Groups);

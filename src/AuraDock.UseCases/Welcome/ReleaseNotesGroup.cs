namespace AuraDock.UseCases.Welcome;

// The title is the one of the changelog, like Added or Fixed.
public sealed record ReleaseNotesGroup(string Title, IReadOnlyList<string> Items);

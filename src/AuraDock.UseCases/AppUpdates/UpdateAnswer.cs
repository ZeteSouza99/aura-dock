namespace AuraDock.UseCases.AppUpdates;

// Newer is null when the search found that this is already the newest version.
internal sealed record UpdateAnswer(AppRelease? Newer, DateTimeOffset Time);

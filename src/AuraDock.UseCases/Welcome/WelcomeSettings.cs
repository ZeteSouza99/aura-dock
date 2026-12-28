namespace AuraDock.UseCases.Welcome;

public sealed record WelcomeSettings
{
    // Empty until the welcome opens for the first time.
    public string SeenVersion { get; init; } = "";
    public bool IsHidden { get; init; }
}

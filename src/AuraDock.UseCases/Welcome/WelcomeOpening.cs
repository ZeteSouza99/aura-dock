namespace AuraDock.UseCases.Welcome;

// The welcome opens by itself after the install and after each update, until the person asks not to see it again.
public sealed class WelcomeOpening(IWelcomeRepository repository, string currentVersion)
{
    private WelcomeSettings settings = repository.Load();

    public bool IsDue => !IsHidden && settings.SeenVersion != currentVersion;

    // Another version was seen before this one. It is read before MarkSeen.
    public bool IsAfterUpdate => settings.SeenVersion.Length > 0 && settings.SeenVersion != currentVersion;

    public bool IsHidden
    {
        get => settings.IsHidden;
        set => Save(settings with { IsHidden = value });
    }

    public void MarkSeen() => Save(settings with { SeenVersion = currentVersion });

    private void Save(WelcomeSettings changed)
    {
        settings = changed;
        repository.Save(settings);
    }
}

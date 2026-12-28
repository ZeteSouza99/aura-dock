using AuraDock.UseCases.Welcome;

namespace AuraDock.Tests.Welcome;

internal sealed class WelcomeStub : IWelcomeRepository
{
    public WelcomeSettings Saved { get; private set; } = new();

    public WelcomeSettings Load() => Saved;

    public void Save(WelcomeSettings settings) => Saved = settings;
}

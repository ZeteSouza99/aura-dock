using AuraDock.Infrastructure.Common.Configuration;
using AuraDock.Infrastructure.Common.Json;
using AuraDock.UseCases.Welcome;

namespace AuraDock.Infrastructure.Welcome;

public sealed class JsonWelcomeRepository(ConfigurationFolder folder) : IWelcomeRepository
{
    private readonly JsonStore store = new(folder, folder.WelcomeFile);

    public WelcomeSettings Load() => store.Read<WelcomeSettings>() ?? new WelcomeSettings();

    public void Save(WelcomeSettings settings) => store.Write(settings);
}

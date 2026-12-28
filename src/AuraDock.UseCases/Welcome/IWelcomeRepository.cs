namespace AuraDock.UseCases.Welcome;

public interface IWelcomeRepository
{
    WelcomeSettings Load();
    void Save(WelcomeSettings settings);
}

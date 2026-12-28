namespace AuraDock.UseCases.Welcome;

public interface IChangelogSource
{
    // The whole changelog, in the language in use.
    string Read();
}

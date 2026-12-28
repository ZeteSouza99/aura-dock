namespace AuraDock.Domain.Windowing;

// Written where the other apps have the path of their program.
public static class OwnAppTarget
{
    private const string Prefix = "auradock:app/";

    public static string Get(OwnApp app) => Prefix + app;

    public static OwnApp? Find(string target) =>
        target.StartsWith(Prefix, StringComparison.Ordinal) && Enum.TryParse<OwnApp>(target[Prefix.Length..], out var app) ? app : null;
}

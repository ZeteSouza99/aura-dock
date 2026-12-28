using AuraDock.Domain.Windowing;

namespace AuraDock.Domain.Docking;

public sealed record DockEntry(
    DockEntryKind Kind,
    string Name = "",
    string ProcessName = "",
    string Target = "",
    bool IsShellItem = false,
    bool HasTile = true)
{
    public static DockEntry ForTarget(string name, string target) => new(DockEntryKind.App, name, "", target, true);

    // Only for minimized windows.
    public nint Window { get; init; }

    public bool IsSeparator => Kind == DockEntryKind.Separator;

    public bool BelongsTo(AppWindow window) => Matches(window.ProcessName, window.WebApp?.Id ?? "", window.Own);

    public bool IsSameApp(DockEntry other) => Matches(other.ProcessName, other.WebAppId, other.Own);

    // Null for the apps of other people.
    public OwnApp? Own => Kind == DockEntryKind.App ? OwnAppTarget.Find(Target) : OwnDockKinds.FindApp(Kind);

    private string WebAppId => Kind == DockEntryKind.App ? WebApp.GetId(Target) : "";

    // A site installed as an app shares the process with the browser, and the apps of Aura Dock share one, so there the process says nothing.
    private bool Matches(string processName, string webAppId, OwnApp? own)
    {
        if (Own is not null || own is not null) return Own == own;
        var hasWebApp = WebAppId.Length > 0 || webAppId.Length > 0;
        return hasWebApp
            ? WebAppId.Equals(webAppId, StringComparison.OrdinalIgnoreCase)
            : ProcessName.Length > 0 && ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase);
    }
}

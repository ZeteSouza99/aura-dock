using AuraDock.Domain.Windowing;

namespace AuraDock.Domain.Docking;

// Only some of the apps of Aura Dock can stay in the dock. The others appear in it while they are open.
public static class OwnDockKinds
{
    private static readonly IReadOnlyDictionary<OwnApp, DockEntryKind> Kinds = new Dictionary<OwnApp, DockEntryKind>
    {
        [OwnApp.Terminal] = DockEntryKind.Terminal,
        [OwnApp.Files] = DockEntryKind.Files,
        [OwnApp.Settings] = DockEntryKind.Settings,
        [OwnApp.Trash] = DockEntryKind.RecycleBin
    };

    private static readonly IReadOnlyDictionary<DockEntryKind, OwnApp> Apps = Kinds.ToDictionary(item => item.Value, item => item.Key);

    public static DockEntryKind? FindKind(OwnApp app) => Kinds.TryGetValue(app, out var kind) ? kind : null;

    public static OwnApp? FindApp(DockEntryKind kind) => Apps.TryGetValue(kind, out var app) ? app : null;
}

using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Launcher;

// The windows of Aura Dock, listed beside the installed apps.
public static class OwnApps
{
    public static IReadOnlyList<InstalledApp> All { get; } =
    [
        Create(OwnApp.Terminal, "Terminal"),
        Create(OwnApp.TaskManager, T("Task Manager")),
        Create(OwnApp.Files, T("Files")),
        Create(OwnApp.Settings, T("Settings")),
        Create(OwnApp.DockSettings, T("Aura Dock Preferences")),
        Create(OwnApp.Wallpapers, T("Wallpapers")),
        Create(OwnApp.Trash, T("Trash")),
        Create(OwnApp.About, T("About this PC")),
        Create(OwnApp.Welcome, T("Welcome"))
    ];

    public static string GetName(OwnApp app) => All.First(own => own.Target == OwnAppTarget.Get(app)).Name;

    private static InstalledApp Create(OwnApp app, string name) => new(name, OwnAppTarget.Get(app));
}

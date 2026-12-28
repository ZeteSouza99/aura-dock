using AuraDock.Desktop.Features.ThemeEditing;

namespace AuraDock.Desktop.Features.Preferences;

internal sealed record PreferenceNavigation(Action ShowAbout, Action ShowTaskManager, Action ShowWelcome, Action<SettingsPage> ShowAuraDockSettings, Action<string> OpenFolder);

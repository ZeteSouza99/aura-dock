using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.Desktop.Features.ThemeEditing;

namespace AuraDock.Desktop.Features.Welcome;

internal sealed class WelcomeRows(WelcomeServices services, Action<SettingsPage> showSettings)
{
    private const string VersionsPage = "https://github.com/lucascodev/aura-dock/releases";

    public IReadOnlyList<PreferenceRow> CreateFirstSteps() =>
    [
        new HeadingRow(T("First steps")),
        ActionRow.Open(T("Choose the style and the theme"), () => showSettings(SettingsPage.Theme), T("macOS, Linux (GNOME) or Linux (KDE). Each style keeps its own adjustments.")),
        ActionRow.Open(T("Choose the apps of the dock"), () => showSettings(SettingsPage.Apps), T("A right-click on an open app also keeps it in the dock.")),
        new InformationRow(T("Open the files"), "Win+E"),
        new InformationRow(T("Open the settings"), "Win+I"),
        new InformationRow(T("Close Aura Dock"), T("Right-click the dock > Close the dock")),
        // The guide has one address for each language, so the address is in the dictionary.
        CreateLink(T("Read the user guide"), T("https://github.com/lucascodev/aura-dock/blob/main/docs/en/user-guide.md"), T("The keys of each style, the files, the terminal and everything else."))
    ];

    public IReadOnlyList<PreferenceRow> CreateOptions() =>
    [
        new HeadingRow(T("Options to turn on if you want")),
        SwitchRow.Create(T("Open with Windows"), () => services.Startup.StartsAuraDock, value => services.Startup.StartsAuraDock = value, T("Aura Dock opens when you sign in to Windows.")),
        SwitchRow.Create(T("Tell me when there is a new version"), () => services.Notice.IsOn, value => services.Notice.IsOn = value, T("Checks GitHub once a day, and when you open Settings > Aura Dock. Without it, Aura Dock never uses the internet by itself."))
    ];

    public IReadOnlyList<PreferenceRow> CreateNews()
    {
        var rows = new List<PreferenceRow> { new HeadingRow(T($"New in version {services.Version}")) };
        if (services.Notes.Read() is { } notes) rows.Add(new ViewRow(T("New in this version"), () => new ReleaseNotesCard(notes)));
        rows.Add(CreateLink(T("See all the versions"), VersionsPage, T("The page of the project on GitHub.")));
        return rows;
    }

    private ActionRow CreateLink(string label, string address, string note) =>
        new(label, T("Open ↗"), () => RowActions.Run(() => services.System.OpenAddress(address)), note);
}

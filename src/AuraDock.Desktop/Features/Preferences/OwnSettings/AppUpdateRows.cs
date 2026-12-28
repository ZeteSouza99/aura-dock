using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Features.Preferences.Rows;
using AuraDock.UseCases.AppUpdates;

namespace AuraDock.Desktop.Features.Preferences.OwnSettings;

internal sealed class AppUpdateRows(AppUpdateServices services, PageContext page)
{
    private string? failure;

    public IReadOnlyList<PreferenceRow> Create() =>
    [
        new HeadingRow(T("Update")),
        new LiveRows(T("Look for a new version"), ReadAsync)
    ];

    // The rows do not wait for GitHub: without internet the answer takes long, and the switch must be there.
    private Task<IReadOnlyList<PreferenceRow>> ReadAsync(Action refresh)
    {
        _ = RenewAsync(refresh);
        return Task.FromResult(CreateRows(refresh));
    }

    private async Task RenewAsync(Action refresh)
    {
        if (await services.Notice.RenewAsync()) refresh();
    }

    private IReadOnlyList<PreferenceRow> CreateRows(Action refresh)
    {
        var newer = services.Search.Newer;
        var rows = new List<PreferenceRow>();
        if (newer is not null)
        {
            rows.Add(CreateUpdate(newer, refresh));
            rows.Add(ActionRow.Open(T("What changed"), () => page.System.OpenAddress(newer.Page)));
        }
        else
        {
            rows.Add(new ActionRow(T("Look for a new version"), T("Check"), () => SearchAsync(refresh), T("Checks the page of the project on GitHub.")));
        }
        if (failure is not null) rows.Add(new InformationRow(T("It did not work"), failure));
        else if (newer is null && services.Search.HasRecentAnswer) rows.Add(new InformationRow(T("You already have the newest version"), ""));
        rows.Add(SwitchRow.Create(T("Tell me when there is a new version"), () => services.Notice.IsOn, value => services.Notice.IsOn = value, T("Checks GitHub once a day, and when this page opens. Nothing is installed without you asking.")));
        return rows;
    }

    private ActionRow CreateUpdate(AppRelease release, Action refresh)
    {
        var label = T($"Version {release.Version} available");
        return release.Installer is { } installer && services.Installer.CanInstall
            ? new ActionRow(label, T("Update", "action"), () => InstallAsync(release, installer, refresh), T("Your settings are kept."))
            : new ActionRow(label, T("Download ↗"), () => RowActions.Run(() => page.System.OpenAddress(release.Page)), T("Download it from the page of the project."));
    }

    private Task SearchAsync(Action refresh) => TryAsync(() => services.Search.FindNewerAsync(), refresh);

    private async Task InstallAsync(AppRelease release, ReleaseFile installer, Action refresh)
    {
        var question = T($"Aura Dock will download version {release.Version}, close and open again. Whatever is open in its terminal will be ended.\n\nUpdate now?");
        if (!Confirmation.Ask(page.Owner, question, "Aura Dock")) return;
        await TryAsync(() => services.Installer.InstallAsync(installer), refresh);
    }

    // The usual message of this window blames Windows, which has nothing to do with this.
    private async Task TryAsync(Func<Task> action, Action refresh)
    {
        failure = null;
        try
        {
            await action();
        }
        catch (UpdateFailedException exception)
        {
            failure = exception.Message;
            PreferenceGuard.Report?.Invoke($"Update: {exception}");
        }
        refresh();
    }
}

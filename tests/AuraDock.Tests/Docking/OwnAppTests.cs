using AuraDock.Domain.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.Tests.Common;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Launcher;

namespace AuraDock.Tests.Docking;

public sealed class OwnAppTests
{
    private const string OwnPath = @"C:\Aura Dock\AuraDock.exe";

    private static readonly DockEntry Files = new(DockEntryKind.Files, "Files");
    private static readonly DockEntry Bin = new(DockEntryKind.RecycleBin, "Trash", "", "shell:RecycleBinFolder", true, false);

    private readonly ManualClock clock = new(new DateTime(2026, 12, 27, 9, 0, 0));

    [Fact]
    public void EachAppKeepsOnlyItsWindows()
    {
        Assert.True(Files.BelongsTo(Open(1, OwnApp.Files)));
        Assert.False(Files.BelongsTo(Open(1, OwnApp.TaskManager)));
        Assert.False(Files.BelongsTo(Open(1, null)));
        Assert.True(Bin.BelongsTo(Open(1, OwnApp.Trash)));
        Assert.True(new DockEntry(DockEntryKind.Settings).BelongsTo(Open(1, OwnApp.Settings)));
        Assert.True(new DockEntry(DockEntryKind.Terminal).BelongsTo(Open(1, OwnApp.Terminal)));
    }

    [Fact]
    public void AnOpenAppThatCannotStayInTheDockAppearsInIt()
    {
        var entry = Assert.Single(Run(Open(1, OwnApp.TaskManager)));

        Assert.Equal(DockEntryKind.App, entry.Kind);
        Assert.Equal(OwnApp.TaskManager, entry.Own);
        Assert.Equal("Task Manager", entry.Name);
        Assert.True(entry.BelongsTo(Open(2, OwnApp.TaskManager)));
        Assert.False(entry.BelongsTo(Open(2, OwnApp.About)));
    }

    [Fact]
    public void AnOpenAppThatCanStayInTheDockKeepsItsKind() =>
        Assert.Equal(DockEntryKind.Terminal, Assert.Single(Run(Open(1, OwnApp.Terminal))).Kind);

    [Fact]
    public void ThePinnedOneIsNotRepeated()
    {
        var running = Run(Open(1, OwnApp.Files), Open(2, OwnApp.Trash), Open(3, OwnApp.About));

        var entries = DockEntryList.Compose([Files, Bin], running, []);

        Assert.Equal([DockEntryKind.Files, DockEntryKind.Separator, DockEntryKind.App, DockEntryKind.Separator, DockEntryKind.RecycleBin], entries.Select(entry => entry.Kind));
    }

    [Fact]
    public void TheWindowsOfTheDockItselfStayOut() => Assert.Empty(Run(Open(1, null)));

    [Fact]
    public void EveryAppHasANameAndATarget() => Assert.All(Enum.GetValues<OwnApp>(), app =>
    {
        Assert.True(OwnApps.GetName(app).Length > 0);
        Assert.Equal(app, OwnAppTarget.Find(OwnAppTarget.Get(app)));
    });

    private IReadOnlyList<DockEntry> Run(params AppWindow[] windows)
    {
        var apps = new RunningApps(new TitleStub(), clock);
        apps.Update(windows);
        clock.Advance(TimeSpan.FromSeconds(1));
        apps.Update(windows);
        return apps.Entries;
    }

    private static AppWindow Open(nint handle, OwnApp? own) => new(handle, "AuraDock", OwnPath, false, false, false, default) { Own = own };

    private sealed class TitleStub : IAppTitleResolver
    {
        public string Resolve(string path) => "Aura Dock";
    }
}

using AuraDock.Desktop.Common.Dialogs;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Files.Trash;

namespace AuraDock.Desktop.Features.Files.Trash;

internal sealed class TrashWindow : GlassWindow
{
    private readonly TrashView view;

    public TrashWindow(ITrash trash, ShellTheme theme) : base(T("Trash"), theme, true)
    {
        WindowIdentity.Set(this, OwnApp.Trash);
        Width = 820;
        Height = 520;
        MinWidth = 600;
        MinHeight = 320;
        view = new TrashView(trash, theme);
        SetBody(view);
        Activated += (_, _) => view.Render();
    }

    protected override void OnThemeChanged(ShellTheme theme) => view.Apply(theme);
}

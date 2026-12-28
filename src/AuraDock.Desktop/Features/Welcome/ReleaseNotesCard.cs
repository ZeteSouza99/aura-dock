using System.Windows;
using System.Windows.Controls;
using AuraDock.Desktop.Features.Preferences.Layout;
using AuraDock.UseCases.Welcome;

namespace AuraDock.Desktop.Features.Welcome;

internal sealed class ReleaseNotesCard : CardSurface
{
    private const string Bullet = "\u2022";

    public ReleaseNotesCard(ReleaseNotes notes)
    {
        var lines = new StackPanel { Margin = new Thickness(16, 14, 16, 8) };
        if (notes.Summary.Length > 0) lines.Children.Add(CreateSummary(notes.Summary));
        foreach (var group in notes.Groups)
        {
            lines.Children.Add(new TextBlock { Text = group.Title, FontSize = 12, FontWeight = FontWeights.SemiBold, Opacity = 0.65, Margin = new Thickness(0, 0, 0, 6) });
            foreach (var item in group.Items) lines.Children.Add(CreateItem(item));
        }
        Child = lines;
    }

    private static TextBlock CreateSummary(string summary)
    {
        var text = MarkedText.Create(summary);
        text.Margin = new Thickness(0, 0, 0, 12);
        return text;
    }

    private static DockPanel CreateItem(string item)
    {
        var mark = new TextBlock { Text = Bullet, Opacity = 0.65, Margin = new Thickness(0, 0, 8, 0) };
        DockPanel.SetDock(mark, System.Windows.Controls.Dock.Left);
        var line = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        line.Children.Add(mark);
        line.Children.Add(MarkedText.Create(item));
        return line;
    }
}

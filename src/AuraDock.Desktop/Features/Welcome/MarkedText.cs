using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace AuraDock.Desktop.Features.Welcome;

// The changelog marks the names with ** and the code with `, and nothing else.
internal static class MarkedText
{
    private const string StrongMark = "**";
    private const string CodeMark = "`";

    public static TextBlock Create(string text)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap };
        var parts = text.Replace(CodeMark, "").Split(StrongMark);
        // The text between two marks is at the odd positions.
        for (var i = 0; i < parts.Length; i++) block.Inlines.Add(new Run(parts[i]) { FontWeight = i % 2 == 1 ? FontWeights.SemiBold : FontWeights.Normal });
        return block;
    }
}

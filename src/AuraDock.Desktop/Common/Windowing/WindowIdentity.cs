using System.Windows;
using System.Windows.Interop;
using AuraDock.Domain.Windowing;

namespace AuraDock.Desktop.Common.Windowing;

internal static class WindowIdentity
{
    // Called by the constructor, because the dock looks for the app as soon as the window appears.
    public static void Set(Window window, OwnApp app) =>
        window.SourceInitialized += (_, _) => WindowPlatform.Surfaces.Identify(new WindowInteropHelper(window).Handle, app);
}

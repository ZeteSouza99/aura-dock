using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Libraries;

namespace AuraDock.Infrastructure.Windowing.Surfaces;

// Written on the window itself, so it ends with the window and can be read from any thread.
internal static class OwnWindowMark
{
    private const string Name = "AuraDock.OwnApp";
    // Windows answers zero when there is no mark, and zero is also the first app.
    private const int Offset = 1;

    public static void Set(nint window, OwnApp app) => User32.SetPropW(window, Name, (nint)app + Offset);

    public static OwnApp? Find(nint window) => User32.GetPropW(window, Name) is var mark and not 0 ? (OwnApp)(mark - Offset) : null;
}

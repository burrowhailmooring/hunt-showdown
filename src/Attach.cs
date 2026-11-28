using System.Diagnostics;

namespace HuntShowdownCheat.Loader;

internal static class Attach
{
    private const string Process = "hunt";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}

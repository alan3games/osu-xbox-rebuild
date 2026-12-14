using System;
using System.IO;
using Windows.Storage;

namespace UwpOsu;

internal static class BootDiagnostics
{
    private static readonly object Sync = new();

    public static void Write(string message)
    {
        try
        {
            lock (Sync)
            {
                string path = Path.Combine(
                    ApplicationData.Current.LocalFolder.Path,
                    "boot.log");

                osu.Framework.Logging.XboxLogRotation.Append(path,
                    $"{DateTime.Now:HH:mm:ss.fff} {message}\n");
            }
        }
        catch
        {
        }
    }
}

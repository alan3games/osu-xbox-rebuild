using System;
using System.IO;
using System.Linq;
using Windows.Storage;
using osu.Framework.Input.Handlers;
using osu.Framework.Input.Handlers.Joystick;
using osu.Framework.Input.Handlers.Mouse;
using osu.Game;
using osu.Game.Overlays.Settings;

namespace UwpOsu;

/// <summary>
/// The osu! game for the Xbox UWP host. For now a plain <see cref="OsuGame"/>; console-specific overrides go here.
/// </summary>
public partial class XboxOsuGame : OsuGame
{
    private readonly Action<string> log;

    public XboxOsuGame(Action<string> log)
        : base(GetStartupImports(log))
    {
        this.log = log;

        // Native AOT cannot create mod-setting enum dropdowns by MakeGenericType; instantiate them statically (generated file).
        XboxEnumDropdowns.Register();
    }

    private static string[] GetStartupImports(Action<string> log)
    {
        try
        {
            string folder = Path.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "Import");

            Directory.CreateDirectory(folder);

            string[] files = Directory
                .EnumerateFiles(folder)
                .Where(path =>
                    string.Equals(Path.GetExtension(path),
                        ".osz", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(Path.GetExtension(path),
                        ".osk", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            log($"V12: Import directory: {folder}");
            log($"V12: Found {files.Length} import files");

            foreach (string file in files)
                log($"V12: Queued import: {Path.GetFileName(file)}");

            return files;
        }
        catch (Exception e)
        {
            log($"V12: Import scan failed: {e}");
            return Array.Empty<string>();
        }
    }

    public override SettingsSubsection CreateSettingsSubsectionFor(InputHandler handler)
    {
        switch (handler)
        {
            case UwpGamepadHandler pad:
                return new XboxPadSettings(pad);

            case UwpMouseHandler mouse:
                return new XboxMouseSettings(mouse);

            default:
                return base.CreateSettingsSubsectionFor(handler);
        }
    }

    protected override void LoadComplete()
    {
        base.LoadComplete();
        log("osu.Game LoadComplete");
    }
}

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.IO.Compression;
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
        : base()
    {
        this.log = log;

        // Native AOT cannot create mod-setting enum dropdowns by MakeGenericType; instantiate them statically (generated file).
        XboxEnumDropdowns.Register();
    }

    private readonly CancellationTokenSource importCancellation = new();

    private async Task WatchImports(CancellationToken token)
    {
        string folder = Path.Combine(
            ApplicationData.Current.LocalFolder.Path,
            "Import");

        var observed = new Dictionary<string, (long Size, long Stamp)>();
        var processed = new Dictionary<string, (long Size, long Stamp)>();

        Directory.CreateDirectory(folder);

        log($"V13: Live import directory: {folder}");

        while (!token.IsCancellationRequested)
        {
            try
            {
                foreach (string path in Directory.GetFiles(folder))
                {
                    token.ThrowIfCancellationRequested();

                    string ext = Path.GetExtension(path);

                    if (!ext.Equals(".osz", StringComparison.OrdinalIgnoreCase) &&
                        !ext.Equals(".osk", StringComparison.OrdinalIgnoreCase))
                        continue;

                    try
                    {
                        var info = new FileInfo(path);
                        var signature = (info.Length, info.LastWriteTimeUtc.Ticks);

                        if (info.Length == 0)
                            continue;

                        if (processed.TryGetValue(path, out var done) &&
                            done == signature)
                            continue;

                        if (!observed.TryGetValue(path, out var previous) ||
                            previous != signature)
                        {
                            observed[path] = signature;
                            continue;
                        }

                        using (var stream = File.Open(
                            path, FileMode.Open,
                            FileAccess.Read, FileShare.None))
                        using (var archive = new ZipArchive(
                            stream, ZipArchiveMode.Read))
                        {
                            if (archive.Entries.Count == 0)
                                continue;
                        }

                        token.ThrowIfCancellationRequested();

                        log($"V13: Importing {Path.GetFileName(path)}");

                        await Import(new string[] { path })
                            .ConfigureAwait(false);

                        processed[path] = signature;

                        log($"V13: Import task completed: {Path.GetFileName(path)}");
                    }
                    catch (IOException)
                    {
                        // File may still be uploading.
                    }
                    catch (InvalidDataException)
                    {
                        // ZIP archive may be incomplete.
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception e)
                    {
                        log($"V13: Import error: {e}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception e)
            {
                log($"V13: Import scan error: {e}");
            }

            try
            {
                await Task.Delay(2000, token)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    protected override void Dispose(bool isDisposing)
    {
        if (isDisposing)
            importCancellation.Cancel();

        base.Dispose(isDisposing);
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

        var token = importCancellation.Token;
        _ = Task.Run(() => WatchImports(token), token);

        log("V13: Live import service started");
    }
}

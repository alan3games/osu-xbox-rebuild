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

    private string diagnosticScene = "";
    private ulong diagnosticPeakMemory;
    private long diagnosticNextSample;

    protected override void Update()
    {
        base.Update();

        long now = Environment.TickCount64;

        string scene = ScreenStack?.CurrentScreen?.GetType().Name ?? "Loading";

        bool changed = scene != diagnosticScene;

        if (!changed && now < diagnosticNextSample)
            return;

        diagnosticNextSample = now + 2000;

        try
        {
            ulong memory =
                Windows.System.MemoryManager.AppMemoryUsage;

            ulong limit =
                Windows.System.MemoryManager.AppMemoryUsageLimit;

            if (changed)
            {
                diagnosticScene = scene;
                diagnosticPeakMemory = 0;
            }

            diagnosticPeakMemory =
                Math.Max(diagnosticPeakMemory, memory);

            log($"V16 SCENE: {scene}, " +
                $"RAM={memory / 1048576} MB, " +
                $"Peak={diagnosticPeakMemory / 1048576} MB, " +
                $"Limit={limit / 1048576} MB");
        }
        catch (Exception e)
        {
            log($"V16 scene diagnostics error: {e.Message}");
        }
    }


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

        log($"V15: Live import directory: {folder}");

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

                        log($"V15: Importing {Path.GetFileName(path)}");

                        await Import(new string[] { path })
                            .ConfigureAwait(false);

                        processed[path] = signature;

                        log($"V15: Import task completed: {Path.GetFileName(path)}");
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
                        log($"V15: Import error: {e}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception e)
            {
                log($"V15: Import scan error: {e}");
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

        log("V15: Live import service started");
    }
}

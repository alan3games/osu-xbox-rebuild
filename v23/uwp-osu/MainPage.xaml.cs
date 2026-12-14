using System;
using System.IO;
using System.Threading;
using osu.Framework;
using osu.Framework.Platform;
using osu.Framework.Platform.Xbox;
using Windows.Gaming.Input;
using Windows.Graphics.Display;
using Windows.Storage;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Input;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;

namespace UwpOsu;

public sealed partial class MainPage : Page
{
    private readonly UwpHostBridge bridge = new UwpHostBridge();
    private readonly string statusPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "status.txt");
    // V21-3E.1A: ACTX monitor.
    private DispatcherTimer? actxTimer;
    private long actxLastFrames;
    private long actxLastTick;
    private double actxFps;

    // V21-3F.3B: Monitor activation diagnostics.
    private long actxLastToggleTick = -1000;

    private void requestActxToggle(string source)
    {
        long now = Environment.TickCount64;

        log($"ACTX F10: Source={source}, Active={windowActive}, Suspended={appSuspended}");

        if (!windowActive || appSuspended)
            return;

        if (now - actxLastToggleTick < 150)
        {
            log("ACTX F10: Duplicate suppressed");
            return;
        }

        actxLastToggleTick = now;

        try
        {
            toggleActxMonitor();
        }
        catch (Exception ex)
        {
            log("ACTX toggle failed: " + ex);
        }
    }


    // V21-3E.1C: Input activity diagnostics.
    private long actxRawPrevious;
    private long actxKeyPrevious;
    private long actxPadPrevious;
    private long actxCorePrevious;

    private long actxMouseTick;
    private long actxKeyboardTick;
    private long actxGamepadTick;
    private long actxPointerTick;

    private string actxLastInput = "None";

    private void resetActxInput()
    {
        actxRawPrevious = Interlocked.Read(ref rawMouse);
        actxKeyPrevious = Interlocked.Read(ref keyCount);
        actxPadPrevious = Interlocked.Read(ref diagnosticPadSamples);
        actxCorePrevious = Interlocked.Read(ref coreMoves);

        actxMouseTick = 0;
        actxKeyboardTick = 0;
        actxGamepadTick = 0;
        actxPointerTick = 0;

        actxLastInput = "None";
    }

    private static bool actxRecent(long now, long tick)
    {
        return tick > 0 && now - tick <= 1000;
    }

    private string sampleActxInput(long now)
    {
        long raw = Interlocked.Read(ref rawMouse);
        long keys = Interlocked.Read(ref keyCount);
        long pads = Interlocked.Read(ref diagnosticPadSamples);
        long core = Interlocked.Read(ref coreMoves);

        bool mouseChanged = raw > actxRawPrevious;
        bool keyboardChanged = keys > actxKeyPrevious;
        bool padChanged = pads > actxPadPrevious;
        bool pointerChanged = core > actxCorePrevious;

        actxRawPrevious = raw;
        actxKeyPrevious = keys;
        actxPadPrevious = pads;
        actxCorePrevious = core;

        if (mouseChanged)
            actxMouseTick = now;

        if (keyboardChanged)
            actxKeyboardTick = now;

        if (padChanged)
            actxGamepadTick = now;

        if (pointerChanged)
            actxPointerTick = now;

        int changed =
            (mouseChanged ? 1 : 0) +
            (keyboardChanged ? 1 : 0) +
            (padChanged ? 1 : 0);

        if (changed > 1)
            actxLastInput = "Mixed signals";
        else if (keyboardChanged)
            actxLastInput = "Keyboard signal";
        else if (padChanged)
            actxLastInput = "Gamepad signal";
        else if (mouseChanged)
            actxLastInput = "Raw mouse signal";
        else if (pointerChanged)
            actxLastInput = "System pointer";

        bool mouseActive = actxRecent(now, actxMouseTick);
        bool keyboardActive = actxRecent(now, actxKeyboardTick);
        bool padActive = actxRecent(now, actxGamepadTick);
        bool pointerActive = actxRecent(now, actxPointerTick);

        string current =
            mouseActive || keyboardActive ||
            padActive || pointerActive
                ? actxLastInput
                : "Idle";

        return
            $"Raw mouse: {(mouseActive ? "Active" : "Idle")}\n" +
            $"Keyboard: {(keyboardActive ? "Active" : "Idle")}\n" +
            $"Gamepad: {(padActive ? "Active" : "Idle")}\n" +
            $"System pointer: {(pointerActive ? "Active" : "Idle")}\n" +
            $"Active input: {current}\n" +
            $"Last input: {actxLastInput}";
    }


    private void toggleActxMonitor()
    {
        bool show =
            ActxMonitor.Visibility != Visibility.Visible;

        ActxMonitor.Visibility = show
            ? Visibility.Visible
            : Visibility.Collapsed;

        log($"INPUT MONITOR: Visible={show}");

        if (!show)
        {
            actxTimer?.Stop();
            return;
        }

        if (actxTimer == null)
        {
            actxTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };

            actxTimer.Tick += (_, _) =>
                refreshActxMonitor();
        }

        actxLastFrames = Interlocked.Read(
            ref Veldrid.D3D11.UwpDiagnostics.PresentCount);

        actxLastTick = Environment.TickCount64;
        actxFps = 0;
        resetActxInput();

        refreshActxMonitor();

        if (!appSuspended && windowActive)
            actxTimer.Start();
    }

    private void refreshActxMonitor()
    {
        if (appSuspended || !windowActive ||
            ActxMonitor.Visibility != Visibility.Visible)
            return;

        try
        {
            long now = Environment.TickCount64;
            long frames = Interlocked.Read(
                ref Veldrid.D3D11.UwpDiagnostics.PresentCount);

            long elapsed = now - actxLastTick;

            if (elapsed >= 200)
            {
                actxFps =
                    (frames - actxLastFrames) * 1000.0
                    / elapsed;

                actxLastFrames = frames;
                actxLastTick = now;
            }

            string frameTime = actxFps > 0
                ? $"{1000.0 / actxFps:F2} ms"
                : "N/A";

            string mouse = "Unknown";
            string keyboard = "Unknown";
            int pads = Gamepad.Gamepads.Count;

            try
            {
                mouse = new Windows.Devices.Input
                    .MouseCapabilities().MousePresent > 0
                    ? "Available" : "Not reported";

                keyboard = new Windows.Devices.Input
                    .KeyboardCapabilities().KeyboardPresent > 0
                    ? "Available" : "Not reported";
            }
            catch { }

            string inputActivity = sampleActxInput(now);

            ActxMonitorText.Text =
                $"FPS: {actxFps:F1}\n" +
                $"Frame time: {frameTime}\n" +
                "API: Direct3D 11\n" +
                $"RAM: {mb(MemoryManager.AppMemoryUsage)} / " +
                $"{mb(MemoryManager.AppMemoryUsageLimit)} MB\n" +
                $"Input mode: {App.PointerMode}\n" +
                $"Mouse: {mouse}\n" +
                $"Keyboard: {keyboard}\n" +
                $"Gamepads: {pads}\n" +
                inputActivity + "\n" +
                GameInputDevices.MonitorSnapshot();
        }
        catch (Exception ex)
        {
            ActxMonitorText.Text =
                "Monitor unavailable: " + ex.Message;
        }
    }

    private void updateActxLifecycle()
    {
        if (actxTimer == null)
            return;

        actxTimer.Stop();

        if (windowActive && !appSuspended &&
            ActxMonitor.Visibility == Visibility.Visible)
        {
            actxLastFrames = Interlocked.Read(
                ref Veldrid.D3D11.UwpDiagnostics.PresentCount);

            actxLastTick = Environment.TickCount64;
            resetActxInput();
            actxTimer.Start();
        }
    }

    private int nativeProbeStarted;
    private bool started;
    private bool windowActive = true;
    private bool appSuspended;
    private long diagnosticLastFrameCount;
    private long diagnosticLastFrameSample;
    private int pointerLogs;
    private int pressLogs;
    private long panelMoves, panelPresses, coreMoves, corePresses, panelStamp, keyCount, rawMouse, rawFallback, moveStamp;
    private double rawX, rawY;
    private int rawLogs;

    // V18: Native mouse diagnostics.
    private Windows.Devices.Input.MouseDevice? nativeMouse;
    private int diagnosticPointerEvents;
    private long diagnosticRawPrevious;
    private long diagnosticCorePrevious;
    private long diagnosticPadSamples;
    private long diagnosticPadPrevious;

    // Select the experimental backend by our own edition label, not by publisher identity.
    private readonly bool experimentalEdition =
        Windows.ApplicationModel.Package.Current.DisplayName == "osu! Xbox V23 Experimental";

    private bool experimentalMouse => experimentalEdition && App.PointerMode == "auto";
    private bool experimentalNativeMouse => experimentalEdition && App.PointerMode == "usb-raw-native";
    private long experimentalCoreMoveStamp;

    private bool visibleUsb =>
        App.PointerMode == "usb-native" ||
        App.PointerMode == "usb-visible";

    private void inspectNativeInput()
    {
        try
        {
            string flag = Path.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "gameinput-probe.txt");

            if (!experimentalNativeMouse && (!File.Exists(flag) ||
                File.ReadAllText(flag).Trim() != "1"))
            {
                log("V22 GAMEINPUT: Diagnostics disabled");
                return;
            }
        }
        catch (Exception ex)
        {
            log("V22 GAMEINPUT: Flag error: " + ex.Message);
            return;
        }


        try
        {
            var controllers = RawGameController.RawGameControllers;

            log($"V22 RAW CONTROLLERS: Count={controllers.Count}");

            foreach (var device in controllers)
            {
                log($"V22 RAW CONTROLLER: VID={device.HardwareVendorId:X4}, PID={device.HardwareProductId:X4}, Buttons={device.ButtonCount}, Axes={device.AxisCount}, Switches={device.SwitchCount}");
            }
        }
        catch (Exception ex)
        {
            log("V22 RAW CONTROLLER FAILED: " + ex);
        }

        if (Interlocked.Exchange(ref nativeProbeStarted, 1) != 0)
            return;

        var worker = new Thread(runGameInputProbe)
        {
            IsBackground = true,
            Name = "GameInput Diagnostics"
        };

        worker.Start();
    }

    private void runGameInputProbe()
    {
        try
        {
            if (!System.Runtime.InteropServices.NativeLibrary.TryLoad(
                "GameInput.dll",
                typeof(MainPage).Assembly,
                System.Runtime.InteropServices.DllImportSearchPath.System32,
                out IntPtr library))
            {
                log("V22 GAMEINPUT: Library unavailable");
                return;
            }

            bool safeToUnload = true;

            try
            {
                log("V22 GAMEINPUT: Library loaded");

                bool available =
                    System.Runtime.InteropServices.NativeLibrary.TryGetExport(
                        library, "GameInputCreate", out IntPtr entry);

                log($"V22 GAMEINPUT: GameInputCreate={available}");

                if (available)
                {
                    safeToUnload = false;
                    safeToUnload = initializeGameInput(library, entry);
                }
            }
            finally
            {
                if (safeToUnload)
                {
                    System.Runtime.InteropServices.NativeLibrary.Free(library);
                    log("V22 GAMEINPUT: Library reference released");
                }
                else
                {
                    log("V22 GAMEINPUT: Library retained for process lifetime");
                }
            }
        }
        catch (Exception ex)
        {
            log("V22 GAMEINPUT FAILED: " + ex);
        }
    }

    // V21: Temporary native GameInput diagnostic instance.
    private unsafe bool initializeGameInput(
        IntPtr library, IntPtr entry)
    {
        IntPtr instance = IntPtr.Zero;

        var create =
            (delegate* unmanaged[Stdcall]<IntPtr*, int>)entry;

        log("V22 GAMEINPUT: Calling GameInputCreate");

        int hr = create(&instance);

        log($"V22 GAMEINPUT: HRESULT=0x{unchecked((uint)hr):X8}");
        log($"V22 GAMEINPUT: InstanceValid={instance != IntPtr.Zero}");

        if (hr < 0 || instance == IntPtr.Zero)
        {
            log("V22 GAMEINPUT: Initialization failed");
            return true;
        }

        bool safeToRelease = true;

        try
        {
            log("V22 GAMEINPUT: Initialization successful");

            string probePath = Path.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "gameinput-probe.txt");

            if (experimentalNativeMouse)
            {
                runExperimentalNativeMouse(instance);
            }
            else if (File.Exists(probePath) &&
                File.ReadAllText(probePath).Trim() == "1")
            {
                safeToRelease = false;
                safeToRelease = GameInputNative.VerifyInterface(instance);
            }
        }
        finally
        {
            IntPtr* table = *(IntPtr**)instance;

            var release =
                (delegate* unmanaged[Stdcall]
                    <IntPtr, uint>)table[2];

            if (safeToRelease)
            {
                release(instance);
                log("V22 GAMEINPUT: Diagnostic instance released");
            }
            else
            {
                log("V22 GAMEINPUT: Instance retained for process lifetime");
            }
        }

        return safeToRelease;
    }

    // Dedicated experimental route: the worker owns the native references until it exits.
    // Do not combine polling with the diagnostic callback or other mouse input sources.
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit, Size = 40)]
    private struct ExperimentalNativeMouseState
    {
        [System.Runtime.InteropServices.FieldOffset(0)] public uint Buttons;
        [System.Runtime.InteropServices.FieldOffset(8)] public long X;
        [System.Runtime.InteropServices.FieldOffset(16)] public long Y;
        [System.Runtime.InteropServices.FieldOffset(24)] public long WheelX;
        [System.Runtime.InteropServices.FieldOffset(32)] public long WheelY;
    }

    private static unsafe void releaseExperimentalReference(IntPtr reference)
    {
        if (reference == IntPtr.Zero) return;
        IntPtr* table = *(IntPtr**)reference;
        ((delegate* unmanaged[Stdcall]<IntPtr, uint>)table[2])(reference);
    }

    private unsafe void runExperimentalNativeMouse(IntPtr instance)
    {
        const int mouseKind = 0x20;
        IntPtr input = IntPtr.Zero;
        Guid inputId = new Guid("11BE2A7E-4254-445A-9C09-FFC40F006918");
        Guid readingId = new Guid("2156947A-E1FA-4DE0-A30B-D812931DBD8D");
        string path = Path.Combine(ApplicationData.Current.LocalFolder.Path, "native-mouse.log");

        void nativeLog(string message)
        {
            try { osu.Framework.Logging.XboxLogRotation.Append(path, $"{DateTime.Now:HH:mm:ss.fff} V22 NATIVE ROUTE {message}\n"); }
            catch { }
        }

        ExperimentalNativeMouseState previous = default;
        bool baseline = false;
        long delivered = 0, samples = 0, failures = 0;
        long summary = Environment.TickCount64;
        try
        {
            IntPtr* initialTable = *(IntPtr**)instance;
            int qhr = ((delegate* unmanaged[Stdcall]<IntPtr, Guid*, IntPtr*, int>)initialTable[0])(instance, &inputId, &input);
            nativeLog($"Interface HR=0x{unchecked((uint)qhr):X8}");
            if (qhr < 0 || input == IntPtr.Zero) return;

            IntPtr* table = *(IntPtr**)input;
            var current = (delegate* unmanaged[Stdcall]<IntPtr, int, IntPtr, IntPtr*, int>)table[4];
            nativeLog("START exclusive GameInput polling; UWP forwarding disabled");
            while (true)
            {
                if (!bridge.IsActive)
                {
                    baseline = false;
                    Thread.Sleep(50);
                    continue;
                }

                IntPtr reading = IntPtr.Zero;
                IntPtr verified = IntPtr.Zero;
                bool valid = false;
                try
                {
                    int hr = current(input, mouseKind, IntPtr.Zero, &reading);
                    if (hr >= 0 && reading != IntPtr.Zero)
                    {
                        IntPtr* rt = *(IntPtr**)reading;
                        int rh = ((delegate* unmanaged[Stdcall]<IntPtr, Guid*, IntPtr*, int>)rt[0])(reading, &readingId, &verified);
                        if (rh >= 0 && verified != IntPtr.Zero)
                        {
                            IntPtr* vt = *(IntPtr**)verified;
                            ExperimentalNativeMouseState state = default;
                            if (((delegate* unmanaged[Stdcall]<IntPtr, ExperimentalNativeMouseState*, byte>)vt[16])(verified, &state) != 0)
                            {
                                valid = true;
                                samples++;
                                if (baseline && bridge.IsActive)
                                {
                                    long dx = state.X - previous.X, dy = state.Y - previous.Y;
                                    long wx = state.WheelX - previous.WheelX, wy = state.WheelY - previous.WheelY;
                                    if (dx != 0 || dy != 0 || wx != 0 || wy != 0 || state.Buttons != previous.Buttons)
                                    {
                                        // Guard against discontinuities after device changes.
                                        if (Math.Abs((double)dx) <= 32768 && Math.Abs((double)dy) <= 32768 &&
                                            Math.Abs((double)wx) <= 32768 && Math.Abs((double)wy) <= 32768)
                                        {
                                            bridge.MoveUsbPointerRelative(dx * bridge.RawMouseSensitivity, dy * bridge.RawMouseSensitivity);
                                            // GameInput L/R/M bits -> bridge L/M/R bits.
                                            int buttons = (int)((state.Buttons & 25u) | ((state.Buttons & 2u) << 1) | ((state.Buttons & 4u) >> 1));
                                            bridge.SynchronizeMouseButtons(buttons);
                                            if ((wx != 0 || wy != 0) && bridge.IsActive)
                                                bridge.PostPointerWheel(wx / 120f, wy / 120f, true);
                                            delivered++;
                                            if (delivered <= 30 || delivered % 250 == 0 || state.Buttons != previous.Buttons)
                                                nativeLog($"DELIVERED #{delivered} DX={dx} DY={dy} Buttons={buttons} Wheel={wx},{wy}");
                                        }
                                        else
                                            bridge.ReleaseMouseButtons();
                                    }
                                }
                                previous = state;
                                baseline = bridge.IsActive;
                            }
                        }
                    }
                    if (!valid)
                    {
                        failures++;
                        if (baseline) bridge.ReleaseMouseButtons();
                        baseline = false;
                    }
                }
                finally
                {
                    releaseExperimentalReference(verified);
                    releaseExperimentalReference(reading);
                }

                long now = Environment.TickCount64;
                if (now - summary >= 2000)
                {
                    nativeLog($"SUMMARY Samples={samples} Delivered={delivered} Failures={failures}");
                    summary = now;
                }
                Thread.Sleep(4);
            }
        }
        catch (Exception ex) { nativeLog("STOP " + ex); }
        finally
        {
            bridge.ReleaseMouseButtons();
            releaseExperimentalReference(input);
        }
    }

    private void inspectMouseDevices()
    {
        try
        {
            var caps = new Windows.Devices.Input.MouseCapabilities();

            log($"V18 MOUSE CAPS: Present={caps.MousePresent}, Buttons={caps.NumberOfButtons}");

            foreach (var device in Windows.Devices.Input.PointerDevice.GetPointerDevices())
                log($"V18 DEVICES: Type={device.PointerDeviceType}, Integrated={device.IsIntegrated}");
        }
        catch (Exception ex)
        {
            log("V18 DEVICE QUERY FAILED: " + ex);
        }
    }

    private void inspectPointer(string source, PointerPoint pt)
    {
        int count = ++diagnosticPointerEvents;

        if (count <= 30 || count % 1000 == 0)
            log($"V18 POINTER: Source={source}, ID={pt.PointerId}, Type={pt.PointerDevice.PointerDeviceType}, Position={pt.Position}, Buttons={mouseButtonMask(pt.Properties)}");
    }


    public MainPage()
    {
        BootDiagnostics.Write("06 MainPage constructor");
        InitializeComponent();
        BootDiagnostics.Write("07 MainPage XAML ready");
        Info.Text = "osu! Xbox V23 Preview 1 - Initializing";

        osu.Framework.Logging.XboxLogRotation.Append(statusPath, "\n--- New session ---\n");
        bridge.AutomaticInput = App.PointerMode == "auto";
        bridge.PadPointerEnabled =
            App.PointerMode == "auto" ||
            App.PointerMode == "hybrid" ||
            App.PointerMode == "pad";
        osu.Framework.Logging.XboxLogRotation.Append(statusPath, $"pointer mode: {App.PointerMode}\n");
        bridge.PadPointerMoved += (x, y) => { rawX = x; rawY = y; moveStamp = Environment.TickCount64; };

        Loaded += (_, _) => start();
        Panel.SizeChanged += (_, _) => publishSize();

        // The scale can change without the panel resizing (display scale setting, moving between displays), and positions depend on it.
        DisplayInformation.GetForCurrentView().DpiChanged += (_, _) => publishSize();

        Window.Current.CoreWindow.Activated += (_, e) =>
        {
            windowActive =
                e.WindowActivationState !=
                CoreWindowActivationState.Deactivated;

            updateInputActivity();
        };

        Windows.UI.Xaml.Application.Current.Suspending += (_, _) =>
        {
            appSuspended = true;
            updateInputActivity();
            bridge.NotifySuspending();
            log("V17 LIFECYCLE: Suspended");
        };

        Windows.UI.Xaml.Application.Current.Resuming += (_, _) =>
        {
            appSuspended = false;
            bridge.NotifyResumed();
            updateInputActivity();
            log("V17 LIFECYCLE: Resumed");
        };

        log($"V16: Pointer mode={App.PointerMode}, PadPointerEnabled={bridge.PadPointerEnabled}");

        log($"V18 EMULATION: Mode={App.PointerMode}, Policy={Application.Current.RequiresPointerMode}");
        inspectMouseDevices();
        inspectNativeInput();
        wireInput();
    }

    private void updateInputActivity()
    {
        updateActxLifecycle();

        bool active = windowActive && !appSuspended;

        if (bridge.IsActive == active)
            return;

        bridge.SetActive(active);

        if (!active)
        {
            try
            {
                Window.Current.CoreWindow.ReleasePointerCapture();
            }
            catch (Exception ex)
            {
                if (captureErrors++ < 3)
                    log("V17 capture release failed: " + ex.Message);
            }
        }

        log($"V17 INPUT ACTIVE: {active}");
    }

    private void wireInput()
    {
        var core = Window.Current.CoreWindow;

        // Opt-in diagnostic only; no change to gameplay input routing.
        if (experimentalEdition)
        {
            string diagnosticPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "mouse-diagnostics.log");
            long events = 0;
            void record(string message)
            {
                long n = System.Threading.Interlocked.Increment(ref events);
                if ((message.StartsWith("Core move ") || message.StartsWith("Raw delta ")) && n > 30 && n % 250 != 0) return;
                try { osu.Framework.Logging.XboxLogRotation.Append(diagnosticPath, DateTime.UtcNow.ToString("O") + " " + message + Environment.NewLine); }
                catch (Exception ex) { if (n == 1) log("Mouse diagnostic write failed: " + ex.Message); }
            }
            record("START cursor=" + (core.PointerCursor != null));
            core.PointerMoved += (_, e) => record("Core move " + e.CurrentPoint.Position);
            core.PointerPressed += (_, e) => record("Core press " + e.CurrentPoint.Properties.PointerUpdateKind);
            core.PointerReleased += (_, e) => record("Core release " + e.CurrentPoint.Properties.PointerUpdateKind);
            core.PointerWheelChanged += (_, e) => record("Core wheel " + e.CurrentPoint.Properties.MouseWheelDelta);
            try
            {
                var diagnosticMouse = Windows.Devices.Input.MouseDevice.GetForCurrentView();
                if (diagnosticMouse != null)
                    diagnosticMouse.MouseMoved += (_, e) => record("Raw delta " + e.MouseDelta.X + "," + e.MouseDelta.Y);
            }
            catch (Exception ex) { record("Raw unavailable " + ex.Message); }
            core.KeyDown += (_, e) =>
            {
                if (e.VirtualKey != VirtualKey.F8 || e.KeyStatus.WasKeyDown) return;
                try
                {
                    core.PointerCursor = core.PointerCursor == null ? new CoreCursor(CoreCursorType.Arrow, 0) : null;
                    record("Cursor visible=" + (core.PointerCursor != null));
                }
                catch (Exception ex) { record("Cursor error " + ex.Message); }
            };
        }


        // B is the system "back" on Xbox and closes the app unless the request is handled. The framework reads B straight from the pad,
        // so osu! still sees the press and decides what back means (leaving the app is then only possible through the Guide button).
        try { SystemNavigationManager.GetForCurrentView().BackRequested += (_, e) => e.Handled = true; } catch (Exception ex) { log("back handler failed: " + ex.Message); }

        try
        {
            core.Dispatcher.AcceleratorKeyActivated += (_, e) =>
            {
                if (e.VirtualKey != VirtualKey.F10)
                    return;

                if (e.EventType == CoreAcceleratorKeyEventType.KeyDown ||
                    e.EventType == CoreAcceleratorKeyEventType.SystemKeyDown)
                {
                    if (!e.KeyStatus.WasKeyDown)
                        requestActxToggle("Accelerator");
                }

                e.Handled = true;
            };

            log("ACTX: Accelerator route registered");
        }
        catch (Exception ex)
        {
            log("ACTX: Accelerator registration failed: " + ex.Message);
        }

        // Optional visual test, disabled by default.
        try
        {
            string monitorFlag = Path.Combine(
                ApplicationData.Current.LocalFolder.Path,
                "actx-monitor.txt");

            if (File.Exists(monitorFlag) &&
                File.ReadAllText(monitorFlag).Trim() == "1")
            {
                Loaded += (_, _) =>
                {
                    if (ActxMonitor.Visibility != Visibility.Visible)
                        requestActxToggle("Startup flag");
                };

                log("ACTX: Startup visibility test enabled");
            }
        }
        catch (Exception ex)
        {
            log("ACTX startup flag failed: " + ex.Message);
        }

        core.KeyDown += (_, e) =>
        {
            if (e.VirtualKey == VirtualKey.F10)
            {
                if (!e.KeyStatus.WasKeyDown)
                    requestActxToggle("CoreWindow");

                e.Handled = true;
                return;
            }

            // Auto-repeat is generated by the framework itself.
            keyCount++;
            if (!e.KeyStatus.WasKeyDown)
            {
                int key = resolveKey(e);

                if (key >= 195 && key <= 218)
                    return;

                // V17: Keyboard input is independent of pointer ownership.
                bridge.PostKey(key, true);
            }
        };
        core.KeyUp += (_, e) =>
        {
            if (e.VirtualKey == VirtualKey.F10)
            {
                e.Handled = true;
                return;
            }

            int key = resolveKey(e);

            if (key >= 195 && key <= 218)
                return;

            bridge.PostKey(key, false);
        };

        Panel.PointerMoved += (_, e) =>
        {
            var p = e.GetCurrentPoint(Panel).Position;
            panelMoves++;
            inspectPointer("panel-move", e.GetCurrentPoint(Panel));

            // Experimental absolute events have a single owner: CoreWindow.
            if (experimentalMouse || (App.PointerMode != "system" && !visibleUsb))
                return;
            panelStamp = Environment.TickCount64;
            moveStamp = panelStamp;
            rawX = p.X;
            rawY = p.Y;
            if (pointerLogs++ < 3) log($"ui pointer moved {p} device {e.Pointer.PointerDeviceType}");
            bridge.PostPointerMove((float)p.X, (float)p.Y);
        };

        Panel.PointerPressed += (_, e) =>
        {
            panelPresses++;
            panelStamp = Environment.TickCount64;

            var pt = e.GetCurrentPoint(Panel);
            logPress("panel", e.Pointer.PointerDeviceType.ToString(),
                pt.Properties.PointerUpdateKind);

            // V17: Diagnostic only.
            // CoreWindow owns mouse button delivery.
        };


        // Diagnostics + fallback: if the XAML panel gets no pointer events (hit testing / Xbox pointer mode), the CoreWindow may still get them.
        // They are only forwarded when the panel has been silent for a moment, so nothing is posted twice.
        // Raw mouse deltas: if a physical mouse only shows up here (no pointer events), integrate the deltas into a cursor position.
        // Only used when no pointer move event arrived for a moment, so the pad-driven system pointer is not affected.
        try
        {
            nativeMouse = Windows.Devices.Input.MouseDevice.GetForCurrentView();
            log($"V18 RAW DEVICE: Available={nativeMouse != null}");

            if (nativeMouse == null)
                throw new InvalidOperationException("MouseDevice unavailable");

            nativeMouse.MouseMoved += (_, e) =>
            {
                rawMouse++;

                if (rawMouse <= 30 || rawMouse % 1000 == 0)
                    log($"V18 RAW: Count={rawMouse}, DX={e.MouseDelta.X}, DY={e.MouseDelta.Y}, PadSamples={Interlocked.Read(ref diagnosticPadSamples)}");

                if (experimentalNativeMouse)
                    return;

                // Only prefer absolute input while it is actually delivering movement.
                // The legacy controller edition keeps its existing routing.
                if (experimentalMouse &&
                    (!bridge.IsActive || Environment.TickCount64 - experimentalCoreMoveStamp < 100))
                    return;

                // Visible experimental modes use absolute input.
                if (visibleUsb)
                    return;
                if (++rawLogs <= 5 || rawLogs % 5000 == 0)
                    log($"V17 RAW: #{rawLogs}, DX={e.MouseDelta.X}, DY={e.MouseDelta.Y}, sensitivity={bridge.RawMouseSensitivity}");
                if (App.PointerMode == "pad")
                    return;

                if (App.PointerMode == "system" &&
                    Environment.TickCount64 - moveStamp < 100)
                    return;

                rawFallback++;

                bridge.MoveUsbPointerRelative(
                    e.MouseDelta.X * bridge.RawMouseSensitivity,
                    e.MouseDelta.Y * bridge.RawMouseSensitivity);
            };
        }
        catch (Exception ex) { log("raw mouse unavailable: " + ex.Message); }
        var coreWin = Window.Current.CoreWindow;

        // Hiding the system pointer (PointerCursor = null) stops its move events on Xbox (build 16: moves 0) but presses and raw mouse movement
        // still arrive, so in "hybrid" mode the raw deltas below drive the osu! cursor.
        if (experimentalNativeMouse)
        {
            try { coreWin.PointerCursor = null; }
            catch (Exception ex) { log("Native route cursor setup failed: " + ex.Message); }
            log("V22 Experimental: exclusive GameInput route selected");
        }
        else if (experimentalMouse)
        {
            try { coreWin.PointerCursor = new CoreCursor(CoreCursorType.Arrow, 0); }
            catch (Exception ex) { log("Experimental cursor setup failed: " + ex.Message); }
            log("V22 Experimental: CoreWindow absolute + relative fallback enabled");
        }
        else if (App.PointerMode == "auto" ||
            App.PointerMode == "hybrid" ||
            App.PointerMode == "usb")
        {
            try { coreWin.PointerCursor = null; } catch (Exception ex) { log("hide system pointer failed: " + ex.Message); }
        }
        coreWin.PointerMoved += (_, e) =>
        {
            coreMoves++;
            inspectPointer("core-move", e.CurrentPoint);

            if (!experimentalMouse && App.PointerMode != "system" && !visibleUsb)
                return;
            if (experimentalMouse && !bridge.IsActive)
                return;
            moveStamp = Environment.TickCount64;
            if (experimentalMouse)
                experimentalCoreMoveStamp = moveStamp;
            rawX = e.CurrentPoint.Position.X;
            rawY = e.CurrentPoint.Position.Y;
            if (!experimentalMouse && Environment.TickCount64 - panelStamp < 500) return;
            var pt = e.CurrentPoint;
            bridge.PostPointerMove((float)pt.Position.X, (float)pt.Position.Y);
        };
        coreWin.PointerPressed += (_, e) =>
        {
            corePresses++;
            var pt = e.CurrentPoint;
            inspectPointer("core-press", pt);

            logPress("core",
                pt.PointerDevice.PointerDeviceType.ToString(),
                pt.Properties.PointerUpdateKind);

            if (experimentalNativeMouse || App.PointerMode == "pad" || !bridge.IsActive)
                return;

            if (!bridge.NotifySystemPointerActivity())
                return;

            syncMousePoint(pt);

            if (App.PointerMode != "system")
            {
                try
                {
                    coreWin.SetPointerCapture();
                }
                catch (Exception ex)
                {
                    if (captureErrors++ < 3)
                        log("V17 capture failed: " + ex.Message);
                }
            }
        };

        coreWin.PointerReleased += (_, e) =>
        {
            if (experimentalNativeMouse || App.PointerMode == "pad" || !bridge.IsActive)
                return;

            var pt = e.CurrentPoint;
            syncMousePoint(pt);

            if (mouseButtonMask(pt.Properties) == 0 &&
                App.PointerMode != "system")
            {
                try { coreWin.ReleasePointerCapture(); }
                catch { }
            }
        };

        coreWin.PointerCaptureLost += (_, _) =>
        {
            if (!experimentalNativeMouse) bridge.ReleaseMouseButtons();
        };

        coreWin.PointerWheelChanged += (_, e) =>
        {
            if (experimentalNativeMouse || App.PointerMode == "pad")
                return;

            if (!bridge.NotifySystemPointerActivity())
                return;

            var props = e.CurrentPoint.Properties;
            float notches = props.MouseWheelDelta / 120f;

            if (props.IsHorizontalMouseWheel)
                bridge.PostPointerWheel(notches, 0, true);
            else
                bridge.PostPointerWheel(0, notches, true);
        };

        wireText();

        bridge.LaunchUri = url =>
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return false;

            // Launcher must be called on the UI thread. This is fire and forget: the framework only needs to know the request was made.
            _ = Dispatcher.RunAsync(CoreDispatcherPriority.Normal, async () =>
            {
                try
                {
                    await Windows.System.Launcher.LaunchUriAsync(uri);
                }
                catch (Exception e)
                {
                    log("launch uri failed: " + e.Message);
                }
            });

            return true;
        };

        // Gamepad.GetCurrentReading is safe to call from any thread, so the framework polls it directly.
        bridge.PollGamepad = () =>
        {
            var pads = Gamepad.Gamepads;
            if (pads.Count == 0) return null;

            var r = pads[0].GetCurrentReading();

            if (Math.Abs(r.LeftThumbstickX) > 0.15 ||
                Math.Abs(r.LeftThumbstickY) > 0.15 ||
                Math.Abs(r.RightThumbstickX) > 0.15 ||
                Math.Abs(r.RightThumbstickY) > 0.15 ||
                r.LeftTrigger > 0.20 ||
                r.RightTrigger > 0.20 ||
                r.Buttons != GamepadButtons.None)
                Interlocked.Increment(ref diagnosticPadSamples);

            bool view = (r.Buttons & GamepadButtons.View) != 0;
            if (view && !lastView && textActive)
                _ = Dispatcher.RunAsync(CoreDispatcherPriority.Normal, showKeyboard);
            lastView = view;
            return new UwpGamepadReading((UwpGamepadButtons)(uint)r.Buttons,
                (float)r.LeftThumbstickX, (float)r.LeftThumbstickY,
                (float)r.RightThumbstickX, (float)r.RightThumbstickY,
                (float)r.LeftTrigger, (float)r.RightTrigger);
        };
    }

    private bool textActive;
    private bool clearingSink;

    // Text arrives through a hidden, always-empty TextBox. Focusing it is what makes the Xbox bring up the on-screen keyboard, and it also
    // receives hardware typing. Because the box is emptied after every change, a Backspace in it never has anything to delete,
    // so the delete only happens once, through the key event the framework handles.
    private void wireText()
    {
        bridge.SetTextInputActive = active => _ = Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () => setTextActive(active));

        TextSink.TextChanged += (_, _) =>
        {
            if (clearingSink || TextSink.Text.Length == 0)
                return;

            string text = TextSink.Text;

            clearingSink = true;
            TextSink.Text = string.Empty;
            clearingSink = false;

            bridge.PostText(text);
        };

        // Fallback for when the box could not take focus: characters then arrive here instead.
        Window.Current.CoreWindow.CharacterReceived += (_, e) =>
        {
            if (textActive && FocusManager.GetFocusedElement() != TextSink)
                bridge.PostChar((char)e.KeyCode);
        };
    }

    private bool lastView;

    private void showKeyboard()
    {
        try
        {
            TextSink.Focus(FocusState.Programmatic);
            InputPane.GetForCurrentView().TryShow();
        }
        catch (Exception e)
        {
            log("show keyboard failed: " + e.Message);
        }
    }

    private void setTextActive(bool active)
    {
        // Can be called repeatedly for the same session.
        if (active == textActive && (!active || FocusManager.GetFocusedElement() == TextSink))
            return;

        textActive = active;

        try
        {
            if (active)
            {
                // Do not focus the hidden box here: that makes the console pop up the on-screen keyboard every time osu! focuses a text box
                // (e.g. the song select search box when a map is clicked). Hardware typing still arrives through CharacterReceived;
                // the on-screen keyboard is opened on request with the View button (see showKeyboard).
            }
            else
            {
                InputPane.GetForCurrentView().TryHide();
                Focus(FocusState.Programmatic);
            }
        }
        catch (Exception e)
        {
            log("text input toggle failed: " + e.Message);
        }
    }

    // CoreWindow reports generic Shift/Control/Menu; use the scan code / extended flag to tell left from right.
    private static int resolveKey(KeyEventArgs e)
    {
        int vk = (int)e.VirtualKey;

        return vk switch
        {
            16 => e.KeyStatus.ScanCode == 54 ? 161 : 160,
            17 => e.KeyStatus.IsExtendedKey ? 163 : 162,
            18 => e.KeyStatus.IsExtendedKey ? 165 : 164,
            _ => vk
        };
    }

    private void logPress(string source, string device, PointerUpdateKind kind)
    {
        if (pressLogs++ < 20)
            log($"pointer press via {source}: device {device}, kind {kind}");
    }

    private int captureErrors;

    private static int mouseButtonMask(PointerPointProperties props)
    {
        int mask = 0;

        if (props.IsLeftButtonPressed)   mask |= 1;
        if (props.IsMiddleButtonPressed) mask |= 2;
        if (props.IsRightButtonPressed)  mask |= 4;
        if (props.IsXButton1Pressed)     mask |= 8;
        if (props.IsXButton2Pressed)     mask |= 16;

        return mask;
    }

    private void syncMousePoint(PointerPoint pt)
    {
        if (experimentalMouse || App.PointerMode == "system" || visibleUsb)
            bridge.PostPointerMove(
                (float)pt.Position.X,
                (float)pt.Position.Y);

        bridge.SynchronizeMouseButtons(
            mouseButtonMask(pt.Properties));
    }

    private void log(string line)
    {
        try
        {
            osu.Framework.Logging.XboxLogRotation.Append(statusPath, $"{DateTime.Now:HH:mm:ss.fff} {line}\n");
        }
        catch
        {
        }
    }

    private static long mb(ulong bytes) => (long)(bytes / (1024 * 1024));

    private void logMemory(string when)
    {
        try
        {
            log($"memory ({when}): usage {mb(MemoryManager.AppMemoryUsage)} MB, limit {mb(MemoryManager.AppMemoryUsageLimit)} MB, " +
                $"expected limit {mb(MemoryManager.ExpectedAppMemoryUsageLimit)} MB, level {MemoryManager.AppMemoryUsageLevel}");
        }
        catch (Exception e)
        {
            log("memory query failed: " + e.Message);
        }
    }

    private void publishSize()
    {
        float dpi = DisplayInformation.GetForCurrentView().LogicalDpi;
        float scale = dpi / 96f;
        bridge.SetSize((int)(Panel.ActualWidth * scale), (int)(Panel.ActualHeight * scale), dpi);
    }

    private void start()
    {
        if (started) return;
        started = true;
        BootDiagnostics.Write("08 MainPage Loaded");
        Info.Text = "Initializing Direct3D11 host";

        Veldrid.D3D11.UwpDiagnostics.Log = log;

        try
        {
            publishSize();

            var dispatcher = Dispatcher;
            bridge.RunOnUiThread = action =>
            {
                if (dispatcher.HasThreadAccess)
                {
                    action();
                    return;
                }

                using var done = new ManualResetEventSlim();
                Exception? error = null;

                _ = dispatcher.RunAsync(CoreDispatcherPriority.Normal, () =>
                {
                    try
                    {
                        action();
                    }
                    catch (Exception e)
                    {
                        error = e;
                    }
                    finally
                    {
                        done.Set();
                    }
                });

                done.Wait();
                if (error != null) throw error;
            };
            BootDiagnostics.Write("09 Creating panel pointer");
        bridge.SwapChainPanelPointer = WinRT.MarshalInspectable<SwapChainPanel>.FromManaged(Panel);
            bridge.StoragePath = Path.Combine(ApplicationData.Current.LocalFolder.Path, "osu-framework");
            log($"panel ready {bridge.PixelSize} dpi {bridge.LogicalDpi}");
            logMemory("startup");

            // The limit decides what is possible (1 GB for apps vs 5 GB for games), so keep watching it while the app runs.
            MemoryManager.AppMemoryUsageLimitChanging += (_, e) => log($"memory: limit changing {mb(e.OldLimit)} -> {mb(e.NewLimit)} MB");
            var memoryTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            memoryTimer.Tick += (_, _) =>
        {
            logMemory("tick");

            long padSamples = Interlocked.Read(ref diagnosticPadSamples);

            log($"V18 INPUT WINDOW: Raw={rawMouse - diagnosticRawPrevious}, Core={coreMoves - diagnosticCorePrevious}, PadSamples={padSamples - diagnosticPadPrevious}");

            diagnosticRawPrevious = rawMouse;
            diagnosticCorePrevious = coreMoves;
            diagnosticPadPrevious = padSamples;

            long frameNow = Environment.TickCount64;
            long frameCount = Interlocked.Read(
                ref Veldrid.D3D11.UwpDiagnostics.PresentCount);

            long elapsed = frameNow - diagnosticLastFrameSample;
            long frames = frameCount - diagnosticLastFrameCount;

            if (diagnosticLastFrameSample != 0 && elapsed > 0)
            {
                double fps = frames * 1000.0 / elapsed;

                string frameTime = frames > 0
                    ? $"{(double)elapsed / frames:F2} ms"
                    : "N/A";

                osu.Framework.Logging.Logger.Log(
                    $"V16 FPS={fps:F2}, AverageFrameTime={frameTime}, " +
                    $"Frames={frames}, Active={bridge.IsActive}",
                    osu.Framework.Logging.LoggingTarget.Performance);
            }

            diagnosticLastFrameCount = frameCount;
            diagnosticLastFrameSample = frameNow;


            long lastPresent = Interlocked.Read(
                ref Veldrid.D3D11.UwpDiagnostics.LastPresentTick);

            long presentAge = lastPresent == 0
                ? -1
                : Environment.TickCount64 - lastPresent;

            if (bridge.IsActive && presentAge >= 5000)
                log($"V16 FREEZE WARNING: No Present for {presentAge} ms");

            if (MemoryManager.AppMemoryUsageLimit > 0 &&
                MemoryManager.AppMemoryUsage >=
                MemoryManager.AppMemoryUsageLimit * 0.9)
                log("V16 MEMORY WARNING: Above 90% of limit");

            log($"V16: Last present age: {(lastPresent == 0 ? -1 : Environment.TickCount64 - lastPresent)} ms");
            log($"V16: Active={bridge.IsActive}, Size={bridge.PixelSize}, DPI={bridge.LogicalDpi}");
            log($"input counts: panel moves {panelMoves}, panel presses {panelPresses}, core moves {coreMoves}, core presses {corePresses}, keys {keyCount}, raw mouse {rawMouse}, raw fallback {rawFallback}");
        };
            memoryTimer.Start();

            var presentTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };

            presentTimer.Tick += (_, _) =>
            {
                if (Interlocked.Read(ref Veldrid.D3D11.UwpDiagnostics.LastPresentTick) == 0)
                    return;

                Info.Visibility = Visibility.Collapsed;
                log("V16: Startup overlay hidden");
                presentTimer.Stop();
            };

            presentTimer.Start();
        }
        catch (Exception e)
        {
            BootDiagnostics.Write("SETUP FAILED: " + e);
        log("setup failed: " + e);
        Info.Text = "Setup failed: " + e.Message;
            return;
        }

        var thread = new Thread(() =>
        {
            try
            {
                BootDiagnostics.Write("10 Framework host starting");
        log("host starting");

                using var host = Host.GetUwpHost(bridge, "osu");
                BootDiagnostics.Write("11 Host created");
        host.Run(new XboxOsuGame(log));
        BootDiagnostics.Write("12 Host returned");

                log("host exited normally");
            }
            catch (Exception e)
            {
                BootDiagnostics.Write("HOST CRASH: " + e);
        log("host crashed: " + e);

                    _ = Dispatcher.RunAsync(
                        CoreDispatcherPriority.Normal,
                        () =>
                        {
                            Info.Visibility = Visibility.Visible;
                            Info.Text = "osu! Xbox V23 Preview 1 - Host error:\n"
                                + e.ToString();
                        });
            }
        }) { Name = "Framework host", IsBackground = true };

        thread.Start();
    }
}

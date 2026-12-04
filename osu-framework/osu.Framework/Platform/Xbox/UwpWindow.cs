#if XBOX

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Drawing;
using System.IO;
using System.Threading;
using osu.Framework.Bindables;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using RectangleF = osu.Framework.Graphics.Primitives.RectangleF;

namespace osu.Framework.Platform.Xbox
{
    internal sealed class UwpWindow : IWindow
    {
        private readonly UwpHostBridge bridge;
        private readonly UwpGraphicsSurface surface;

        private volatile bool running;
        private volatile bool closing;
        private int resizePending;
        private int suspendPending;
        private int resumePending;

        private readonly Bindable<bool> active = new Bindable<bool>(true);
        private readonly Bindable<bool> cursor = new Bindable<bool>(true);

        public UwpWindow(UwpHostBridge bridge)
        {
            this.bridge = bridge;
            surface = new UwpGraphicsSurface(bridge);

            bridge.SizeChanged += onResize;
            bridge.Suspending += onSuspend;
            bridge.Resumed += onResume;
        }

        IGraphicsSurface IWindow.GraphicsSurface => surface;

        public event Action? Update;
        public event Action? ExitRequested;
        public event Action? Exited;
        public event Action? Suspended;
        public event Action? Resumed;
        public event Action? LowOnMemory;
        public event Action? Resized;
        public event Action? KeymapChanged;
        public event Action<string>? DragDrop;
        public event Action<WindowState>? WindowStateChanged;
        public event Action<IEnumerable<Display>>? DisplaysChanged;

        public IBindable<bool> CursorInWindow => cursor;
        public IBindable<bool> IsActive => active;

        public CursorState CursorState { get; set; }

        public RectangleF? CursorConfineRect { get; set; }

        public BindableSafeArea SafeAreaPadding { get; }
            = new BindableSafeArea();

        public IBindable<MarginPadding> BorderSize { get; }
            = new Bindable<MarginPadding>();

        public WindowState WindowState { get; set; }
            = WindowState.Fullscreen;

        public WindowMode DefaultWindowMode
            => global::osu.Framework.Configuration.WindowMode.Fullscreen;

        public IEnumerable<WindowMode> SupportedWindowModes
            => new[] { global::osu.Framework.Configuration.WindowMode.Fullscreen };

        public Bindable<WindowMode> WindowMode { get; }
            = new Bindable<WindowMode>(
                global::osu.Framework.Configuration.WindowMode.Fullscreen);

        public ImmutableArray<Display> Displays { get; private set; }
            = ImmutableArray<Display>.Empty;

        public Display PrimaryDisplay
            => CurrentDisplayBindable.Value;

        public Bindable<Display> CurrentDisplayBindable { get; }
            = new Bindable<Display>();

        private readonly Bindable<DisplayMode> displayMode
            = new Bindable<DisplayMode>();

        public IBindable<DisplayMode> CurrentDisplayMode
            => displayMode;

        public Size ClientSize => bridge.PixelSize;

        public float Scale => bridge.LogicalDpi / 96f;

        public Size Size => new Size(
            Math.Max(1, (int)(ClientSize.Width / Scale)),
            Math.Max(1, (int)(ClientSize.Height / Scale)));

        public Point Position => Point.Empty;

        public bool PositionAccurate => false;

        public Size MinSize { get; set; } = new Size(1, 1);

        public Size MaxSize { get; set; }
            = new Size(16384, 16384);

        public bool Resizable { get; set; }

        public string Title { get; set; } = "osu!";

        public bool Focused => active.Value;

        public void SetupWindow(FrameworkConfigManager config)
        {
        }

        public void Create()
        {
            surface.Initialise();
            updateDisplay();
        }

        public void Run()
        {
            running = true;

            try
            {
                while (running && !closing)
                {
                    active.Value = bridge.IsActive;

                    if (Interlocked.Exchange(ref resizePending, 0) != 0)
                        {
                        updateDisplay();
                        Resized?.Invoke();
                    }

                    if (Interlocked.Exchange(ref suspendPending, 0) != 0)
                        Suspended?.Invoke();

                    if (Interlocked.Exchange(ref resumePending, 0) != 0)
                        Resumed?.Invoke();

                    Update?.Invoke();

                    Thread.Sleep(1);
                }
            }
            finally
            {
                running = false;
                Exited?.Invoke();
            }
        }


        private void updateDisplay()
        {
            var mode = new DisplayMode(
                "BGRA8",
                ClientSize,
                32,
                60f,
                0);

            var bounds = new Rectangle(
                Point.Empty,
                ClientSize);

            var display = new Display(
                0,
                "Xbox UWP Display",
                bounds,
                bounds,
                new[] { mode });

            Displays = ImmutableArray.Create(display);
            displayMode.Value = mode;
            CurrentDisplayBindable.Value = display;
            DisplaysChanged?.Invoke(Displays);
        }

        public void Close()
        {
            closing = true;
            running = false;
        }

        private void onResize()
            => Interlocked.Exchange(ref resizePending, 1);

        private void onSuspend()
            => Interlocked.Exchange(ref suspendPending, 1);

        private void onResume()
            => Interlocked.Exchange(ref resumePending, 1);

        public void CycleMode() { }

        public void OnDraw() { }

        public void Raise() { }

        public void Hide() { }

        public void Show() { }

        public void Flash(bool flashUntilFocused = false) { }

        public void CancelFlash() { }

        public void EnableScreenSuspension() { }

        public void DisableScreenSuspension() { }

        public void SetIconFromStream(Stream imageStream) { }

        public Point PointToClient(Point point) => point;

        public Point PointToScreen(Point point) => point;

        public void Dispose()
        {
            Close();

            bridge.SizeChanged -= onResize;
            bridge.Suspending -= onSuspend;
            bridge.Resumed -= onResume;
        }
    }
}

#endif

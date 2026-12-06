#if XBOX

using System;
using System.Drawing;

namespace osu.Framework.Platform.Xbox
{
    public sealed class UwpHostBridge
    {
        private readonly object sizeLock = new object();

        private Size pixelSize = new Size(1280, 720);
        private float logicalDpi = 96f;
        private char pendingHighSurrogate;

        private readonly object pointerLock = new object();
        private float pointerX, pointerY;
        private bool pointerReady;
        private long lastUsbMovement = -1000;
        private long lastPadActivity = -1000;
        private bool padSelected;
        private int mouseButtons;
        private int padButtons;

        private void updateButton(int button, bool pressed, bool controller)
        {
            if ((uint)button >= 5)
                return;

            int mask = 1 << button;
            int before = mouseButtons | padButtons;

            if (controller)
                padButtons = pressed
                    ? padButtons | mask
                    : padButtons & ~mask;
            else
                mouseButtons = pressed
                    ? mouseButtons | mask
                    : mouseButtons & ~mask;

            int after = mouseButtons | padButtons;

            if ((before & mask) != (after & mask))
                PointerButtonChanged?.Invoke(button, (after & mask) != 0);
        }

        public bool AutomaticInput { get; set; }

        public bool PadSelected
        {
            get
            {
                lock (pointerLock)
                    return !AutomaticInput || padSelected;
            }
        }

        private void selectInput(bool controller)
        {
            if (!AutomaticInput || padSelected == controller)
                return;

            // V17: Ownership changes must not release physical buttons.
            padSelected = controller;

            osu.Framework.Logging.Logger.Log(
                controller
                    ? "V16 INPUT: Mouse -> Controller"
                    : "V16 INPUT: Controller -> Mouse",
                osu.Framework.Logging.LoggingTarget.Input);
        }

        public void NotifyPadActivity()
        {
            if (!IsActive || !AutomaticInput)
                return;

            lock (pointerLock)
            {
                lastPadActivity = Environment.TickCount64;
                selectInput(true);
            }
        }

        public void NotifyKeyboardActivity()
        {
            if (!IsActive || !AutomaticInput)
                return;

            lock (pointerLock)
                selectInput(false);
        }

        public bool AcceptSystemPointerButton
        {
            get
            {
                lock (pointerLock)
                    return !AutomaticInput || !padSelected;
            }
        }

        public void MoveUsbPointerRelative(float dx, float dy)
        {
            if (!IsActive || (dx == 0 && dy == 0))
                return;

            lock (pointerLock)
            {
                long now = Environment.TickCount64;

                if (AutomaticInput)
                {
                    if (padSelected && now - lastPadActivity < 100)
                        return;

                    selectInput(false);
                }

                lastUsbMovement = now;
                MovePointerRelative(dx, dy);
            }
        }

        public void MovePadPointerRelative(float dx, float dy)
        {
            if (!IsActive || !PadPointerEnabled)
                return;

            lock (pointerLock)
            {
                if (AutomaticInput)
                {
                    if (!padSelected)
                        return;
                }
                // V17: Independent relative pointer movement.
                MovePointerRelative(dx, dy);
            }
        }

        public void MovePointerRelative(float dx, float dy)
        {
            lock (pointerLock)
            {
                var size = PixelSize;
                float scale = LogicalDpi / 96f;

                if (!pointerReady)
                {
                    pointerX = size.Width / 2f;
                    pointerY = size.Height / 2f;
                    pointerReady = true;
                }

                pointerX = Math.Clamp(pointerX + dx,
                    0f, Math.Max(0, size.Width - 1));

                pointerY = Math.Clamp(pointerY + dy,
                    0f, Math.Max(0, size.Height - 1));

                PointerMoved?.Invoke(
                    pointerX / scale,
                    pointerY / scale);
            }
        }

        public IntPtr SwapChainPanelPointer { get; set; }

        public string StoragePath { get; set; } = string.Empty;

        public bool PadPointerEnabled { get; set; } = true;

        public float RawMouseSensitivity { get; set; } = 1f;

        private volatile bool isActive = true;

        public bool IsActive => isActive;

        public Size PixelSize
        {
            get
            {
                lock (sizeLock)
                    return pixelSize;
            }
        }

        public float LogicalDpi
        {
            get
            {
                lock (sizeLock)
                    return logicalDpi;
            }
        }

        public Action<Action>? RunOnUiThread { get; set; }

        public Action<bool>? SetTextInputActive { get; set; }

        public Func<string, bool>? LaunchUri { get; set; }

        public Func<UwpGamepadReading?>? PollGamepad { get; set; }

        public event Action<float, float>? PadPointerMoved;
        public event Action<float, float>? PointerMoved;
        public event Action<int, bool>? PointerButtonChanged;
        public event Action<float, float, bool>? PointerWheelChanged;
        public event Action<int, bool>? KeyChanged;
        public event Action<string>? TextReceived;
        public event Action<bool>? ActiveChanged;
        public event Action? SizeChanged;
        public event Action? Suspending;
        public event Action? Resumed;

        public void SetSize(int width, int height, float dpi)
        {
            lock (sizeLock)
            {
                pixelSize = new Size(
                    Math.Max(1, width),
                    Math.Max(1, height));

                logicalDpi = dpi > 0 ? dpi : 96f;
            }

            SizeChanged?.Invoke();
        }

        public void SetActive(bool active)
        {
            lock (pointerLock)
            {
                if (isActive == active)
                    return;

                isActive = active;

                if (!active)
                {
                    lastUsbMovement = -1000;
                    lastPadActivity = -1000;
                    padSelected = false;
                    pendingHighSurrogate = (char)0;

                    int held = mouseButtons | padButtons;
                    mouseButtons = 0;
                    padButtons = 0;

                    for (int i = 0; i < 5; i++)
                    {
                        if ((held & (1 << i)) != 0)
                            PointerButtonChanged?.Invoke(i, false);
                    }
                }
            }

            ActiveChanged?.Invoke(active);
        }

        public void NotifySuspending()
            => Suspending?.Invoke();

        public void NotifyResumed()
            => Resumed?.Invoke();

        public void PostKey(int key, bool pressed)
            => KeyChanged?.Invoke(key, pressed);

        public void PostPointerMove(float x, float y)
        {
            lock (pointerLock)
            {
                if (!IsActive)
                    return;

                var size = PixelSize;
                float scale = LogicalDpi / 96f;

                pointerX = Math.Clamp(
                    x * scale, 0f,
                    Math.Max(0, size.Width - 1));

                pointerY = Math.Clamp(
                    y * scale, 0f,
                    Math.Max(0, size.Height - 1));

                pointerReady = true;

                PointerMoved?.Invoke(
                    pointerX / scale,
                    pointerY / scale);
            }
        }

        public void PostPointerButton(int button, bool pressed)
        {
            lock (pointerLock)
            {
                if (!IsActive)
                    return;

                if (pressed && AutomaticInput && padSelected)
                    return;

                updateButton(button, pressed, false);
            }
        }

        public void SynchronizeMouseButtons(int buttons)
        {
            lock (pointerLock)
            {
                if (!IsActive)
                    return;

                buttons &= 31;

                if (AutomaticInput && padSelected)
                    buttons &= mouseButtons;

                for (int i = 0; i < 5; i++)
                    updateButton(i, (buttons & (1 << i)) != 0, false);
            }
        }

        public void ReleaseMouseButtons()
        {
            lock (pointerLock)
            {
                for (int i = 0; i < 5; i++)
                    updateButton(i, false, false);
            }
        }

        public void PostPadPointerButton(int button, bool pressed)
        {
            lock (pointerLock)
            {
                if (!IsActive || !PadPointerEnabled)
                    return;

                updateButton(button, pressed, true);
            }
        }

        public bool NotifySystemPointerActivity()
        {
            lock (pointerLock)
            {
                if (!IsActive)
                    return false;

                if (!AutomaticInput)
                    return true;

                if (padSelected &&
                    Environment.TickCount64 - lastPadActivity < 100)
                    return false;

                selectInput(false);
                return true;
            }
        }

        public void PostPointerWheel(float x, float y, bool precise)
            => PointerWheelChanged?.Invoke(x, y, precise);

        public void NotifyPadPointerMoved(float x, float y)
            => PadPointerMoved?.Invoke(x, y);

        public void PostText(string text)
        {
            if (!string.IsNullOrEmpty(text))
                TextReceived?.Invoke(text);
        }

        public void PostChar(char c)
        {
            if (char.IsControl(c))
                return;

            if (char.IsHighSurrogate(c))
            {
                pendingHighSurrogate = c;
                return;
            }

            if (char.IsLowSurrogate(c))
            {
                if (pendingHighSurrogate == 0)
                    return;

                string pair = new string(
                    new[] { pendingHighSurrogate, c });

                pendingHighSurrogate = (char)0;
                PostText(pair);
                return;
            }

            pendingHighSurrogate = (char)0;
            PostText(c.ToString());
        }
    }
}

#endif

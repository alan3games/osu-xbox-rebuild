#if XBOX

using System;
using System.Collections.Generic;
using System.Diagnostics;
using osu.Framework.Bindables;
using osu.Framework.Input.StateChanges;
using osu.Framework.Platform;
using osu.Framework.Platform.Xbox;
using osuTK;
using osuTK.Input;

namespace osu.Framework.Input.Handlers.Joystick
{
    public class UwpGamepadHandler : InputHandler
    {
        private readonly UwpHostBridge bridge;

        private UwpGamepadButtons previous;
        private readonly Stopwatch clock = Stopwatch.StartNew();

        private Vector2 position;
        private bool positionReady;
        private bool connected;
        private bool leftPressed;
        private bool rightPressed;
        private bool menuPressed;

        public BindableFloat PointerSpeed { get; }
            = new BindableFloat(1200f)
            {
                MinValue = 100,
                MaxValue = 3000,
                Precision = 10
            };

        public BindableFloat PointerCurve { get; }
            = new BindableFloat(1.5f)
            {
                MinValue = 0.5f,
                MaxValue = 3f,
                Precision = 0.05f
            };

        public BindableFloat PrecisionSpeed { get; }
            = new BindableFloat(0.35f)
            {
                MinValue = 0.05f,
                MaxValue = 1f,
                Precision = 0.05f
            };

        public BindableBool MenuButtonPauses { get; }
            = new BindableBool(true);

        public BindableFloat ScrollSpeed { get; }
            = new BindableFloat(12f)
            {
                MinValue = 1f,
                MaxValue = 40f
            };

        public BindableFloat DeadzoneThreshold { get; }
            = new BindableFloat(0.15f)
            {
                MinValue = 0,
                MaxValue = 0.95f,
                Precision = 0.005f
            };

        private static readonly
            (UwpGamepadButtons Source, JoystickButton Target)[] mappings =
        {
            (UwpGamepadButtons.A, JoystickButton.GamePadA),
            (UwpGamepadButtons.B, JoystickButton.GamePadB),
            (UwpGamepadButtons.X, JoystickButton.GamePadX),
            (UwpGamepadButtons.Y, JoystickButton.GamePadY),
            (UwpGamepadButtons.Menu, JoystickButton.GamePadStart),
            (UwpGamepadButtons.View, JoystickButton.GamePadBack),
            (UwpGamepadButtons.LeftShoulder, JoystickButton.GamePadLeftShoulder),
            (UwpGamepadButtons.RightShoulder, JoystickButton.GamePadRightShoulder),
            (UwpGamepadButtons.LeftThumbstick, JoystickButton.GamePadLeftStick),
            (UwpGamepadButtons.RightThumbstick, JoystickButton.GamePadRightStick),
            (UwpGamepadButtons.DPadUp, JoystickButton.GamePadDPadUp),
            (UwpGamepadButtons.DPadDown, JoystickButton.GamePadDPadDown),
            (UwpGamepadButtons.DPadLeft, JoystickButton.GamePadDPadLeft),
            (UwpGamepadButtons.DPadRight, JoystickButton.GamePadDPadRight)
        };

        public UwpGamepadHandler(UwpHostBridge bridge)
        {
            this.bridge = bridge;
        }

        public override string Description => "Xbox Gamepad";

        public override bool IsActive
            => Enabled.Value && connected;

        public override bool Initialize(GameHost host)
            => base.Initialize(host);

        public override void CollectPendingInputs(List<IInput> inputs)
        {
            poll();
            base.CollectPendingInputs(inputs);
        }

        private void poll()
        {
            float dt = Math.Clamp(
                (float)clock.Elapsed.TotalSeconds,
                0f, 0.05f);

            clock.Restart();

            var reading = Enabled.Value && bridge.IsActive
                ? bridge.PollGamepad?.Invoke()
                : null;

            if (!reading.HasValue)
            {
                if (connected)
                    releaseAll();

                connected = false;
                return;
            }

            connected = true;

            var r = reading.Value;

            foreach (var mapping in mappings)
            {
                bool before = (previous & mapping.Source) != 0;
                bool after = (r.Buttons & mapping.Source) != 0;

                if (before != after)
                    PendingInputs.Enqueue(
                        new JoystickButtonInput(
                            mapping.Target, after));
            }

            previous = r.Buttons;

            axis(JoystickAxisSource.GamePadLeftStickX,
                deadzone(r.LeftThumbstickX));

            axis(JoystickAxisSource.GamePadLeftStickY,
                -deadzone(r.LeftThumbstickY));

            axis(JoystickAxisSource.GamePadRightStickX,
                deadzone(r.RightThumbstickX));

            axis(JoystickAxisSource.GamePadRightStickY,
                -deadzone(r.RightThumbstickY));

            axis(JoystickAxisSource.GamePadLeftTrigger,
                r.LeftTrigger);

            axis(JoystickAxisSource.GamePadRightTrigger,
                r.RightTrigger);

            bool menu = MenuButtonPauses.Value &&
                (r.Buttons & UwpGamepadButtons.Menu) != 0;

            if (menu != menuPressed)
            {
                menuPressed = menu;

                PendingInputs.Enqueue(
                    new KeyboardKeyInput(Key.Escape, menu));
            }

            if (!bridge.PadPointerEnabled)
            {
                mouseButton(MouseButton.Left, false, ref leftPressed);
                mouseButton(MouseButton.Right, false, ref rightPressed);
                positionReady = false;
                return;
            }

            var size = bridge.PixelSize;

            if (!positionReady)
            {
                position = new Vector2(
                    size.Width / 2f,
                    size.Height / 2f);

                positionReady = true;
            }

            float speed = PointerSpeed.Value;

            if (r.LeftTrigger > 0.5f)
                speed *= PrecisionSpeed.Value;

            float dx = curve(deadzone(r.LeftThumbstickX));
            float dy = -curve(deadzone(r.LeftThumbstickY));

            if (dx != 0 || dy != 0)
            {
                position.X = Math.Clamp(
                    position.X + dx * speed * dt,
                    0, Math.Max(0, size.Width - 1));

                position.Y = Math.Clamp(
                    position.Y + dy * speed * dt,
                    0, Math.Max(0, size.Height - 1));

                PendingInputs.Enqueue(
                    new MousePositionAbsoluteInput
                    {
                        Position = position
                    });

                float scale = bridge.LogicalDpi / 96f;

                bridge.NotifyPadPointerMoved(
                    position.X / scale,
                    position.Y / scale);
            }

            mouseButton(
                MouseButton.Left,
                (r.Buttons & UwpGamepadButtons.A) != 0,
                ref leftPressed);

            mouseButton(
                MouseButton.Right,
                (r.Buttons & UwpGamepadButtons.B) != 0,
                ref rightPressed);

            float scroll = deadzone(r.RightThumbstickY);

            if (scroll != 0)
                PendingInputs.Enqueue(
                    new MouseScrollRelativeInput
                    {
                        Delta = new Vector2(
                            0, scroll * ScrollSpeed.Value * dt),
                        IsPrecise = true
                    });
        }

        private float deadzone(float value)
        {
            float d = DeadzoneThreshold.Value;
            float a = Math.Abs(value);

            if (a <= d)
                return 0;

            return Math.Sign(value) *
                Math.Clamp((a - d) / (1f - d), 0f, 1f);
        }

        private float curve(float value)
            => Math.Sign(value) *
                MathF.Pow(Math.Abs(value), PointerCurve.Value);

        private void axis(JoystickAxisSource source, float value)
        {
            PendingInputs.Enqueue(
                new JoystickAxisInput(
                    new JoystickAxis(source, value)));
        }

        private void mouseButton(
            MouseButton button, bool down, ref bool old)
        {
            if (old == down)
                return;

            old = down;

            PendingInputs.Enqueue(
                new MouseButtonInput(button, down));
        }

        private void releaseAll()
        {
            foreach (var mapping in mappings)
            {
                if ((previous & mapping.Source) != 0)
                    PendingInputs.Enqueue(
                        new JoystickButtonInput(
                            mapping.Target, false));
            }

            previous = UwpGamepadButtons.None;

            for (int i = 0; i < 6; i++)
                axis((JoystickAxisSource)i, 0);

            mouseButton(MouseButton.Left, false, ref leftPressed);
            mouseButton(MouseButton.Right, false, ref rightPressed);

            if (menuPressed)
                PendingInputs.Enqueue(
                    new KeyboardKeyInput(Key.Escape, false));

            menuPressed = false;
            positionReady = false;
        }

        public override void Reset()
        {
            PointerSpeed.SetDefault();
            PointerCurve.SetDefault();
            PrecisionSpeed.SetDefault();
            MenuButtonPauses.SetDefault();
            ScrollSpeed.SetDefault();
            DeadzoneThreshold.SetDefault();

            base.Reset();
        }
    }
}

#endif

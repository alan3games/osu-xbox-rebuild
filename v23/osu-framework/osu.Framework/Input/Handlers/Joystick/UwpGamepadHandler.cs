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
        private bool previousAnalogActivity;
        private readonly Stopwatch clock = Stopwatch.StartNew();

        private Vector2 position;
        private bool positionReady;
        private bool connected;
        private bool leftPressed;
        private bool rightPressed;
        private bool menuPressed;

        // V17: Independent trigger hysteresis.
        private bool leftTriggerActive;
        private bool rightTriggerActive;

        private const float triggerPress = 0.20f;
        private const float triggerRelease = 0.10f;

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
            => Enabled.Value;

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

            float activationThreshold =
                Math.Max(0.15f, DeadzoneThreshold.Value);

            bool analogActivity =
                Math.Abs(r.LeftThumbstickX) > activationThreshold ||
                Math.Abs(r.LeftThumbstickY) > activationThreshold ||
                Math.Abs(r.RightThumbstickX) > activationThreshold ||
                Math.Abs(r.RightThumbstickY) > activationThreshold ||
                r.LeftTrigger > 0.2f ||
                r.RightTrigger > 0.2f;

            bool newButton =
                (r.Buttons & ~previous) != UwpGamepadButtons.None;

            if (newButton ||
                (analogActivity && !previousAnalogActivity))
            {
                bridge.NotifyPadActivity();
            }

            previousAnalogActivity = analogActivity;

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
                filterTrigger(r.LeftTrigger,
                    ref leftTriggerActive));

            axis(JoystickAxisSource.GamePadRightTrigger,
                filterTrigger(r.RightTrigger,
                    ref rightTriggerActive));

            bool menu = MenuButtonPauses.Value &&
                (r.Buttons & UwpGamepadButtons.Menu) != 0;

            if (menu != menuPressed)
            {
                menuPressed = menu;

                PendingInputs.Enqueue(
                    new KeyboardKeyInput(Key.Escape, menu));
            }

            // V17: Preserve physical button state across pointer changes.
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
                bridge.MovePadPointerRelative(
                    dx * speed * dt,
                    dy * speed * dt);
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

        private static float filterTrigger(
            float value, ref bool active)
        {
            if (!float.IsFinite(value))
                value = 0;

            value = Math.Clamp(value, 0f, 1f);

            active = active
                ? value > triggerRelease
                : value >= triggerPress;

            return active ? value : 0f;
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

        // V17: Avoid redundant analog input events.
        private readonly Dictionary<JoystickAxisSource, float>
            previousAxes = new();

        private void axis(JoystickAxisSource source, float value)
        {
            if (previousAxes.TryGetValue(source, out float previousValue)
                && previousValue == value)
                return;

            previousAxes[source] = value;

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

            bridge.PostPadPointerButton(
                button == MouseButton.Left ? 0 : 2,
                down);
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
            previousAnalogActivity = false;

            axis(JoystickAxisSource.GamePadLeftStickX, 0);
            axis(JoystickAxisSource.GamePadLeftStickY, 0);
            axis(JoystickAxisSource.GamePadRightStickX, 0);
            axis(JoystickAxisSource.GamePadRightStickY, 0);
            axis(JoystickAxisSource.GamePadLeftTrigger, 0);
            axis(JoystickAxisSource.GamePadRightTrigger, 0);

            previousAxes.Clear();

            leftTriggerActive = false;
            rightTriggerActive = false;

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

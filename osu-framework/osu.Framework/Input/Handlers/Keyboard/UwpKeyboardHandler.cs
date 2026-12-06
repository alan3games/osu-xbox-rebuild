#if XBOX

using System;
using System.Collections.Generic;
using System.Diagnostics;
using osu.Framework.Input.StateChanges;
using osu.Framework.Platform;
using osu.Framework.Platform.Xbox;
using osuTK.Input;

namespace osu.Framework.Input.Handlers.Keyboard
{
    public class UwpKeyboardHandler : InputHandler
    {
        private readonly UwpHostBridge bridge;
        private readonly HashSet<Key> pressed = new();
        private readonly object sync = new();

        private int latencySamples;
        private double latencyTotal;
        private double latencyMaximum;
        private int latencyOver8;
        private int latencyOver16;

        private sealed class TimedKeyInput : KeyboardKeyInput
        {
            public readonly long QueuedAt =
                Stopwatch.GetTimestamp();

            public TimedKeyInput(Key key, bool down)
                : base(key, down)
            {
            }
        }

        public override void CollectPendingInputs(List<IInput> inputs)
        {
            int start = inputs.Count;

            base.CollectPendingInputs(inputs);

            long now = Stopwatch.GetTimestamp();

            for (int i = start; i < inputs.Count; i++)
            {
                if (inputs[i] is not TimedKeyInput timed)
                    continue;

                double ms = (now - timed.QueuedAt)
                    * 1000.0 / Stopwatch.Frequency;

                latencySamples++;
                latencyTotal += ms;
                latencyMaximum = Math.Max(latencyMaximum, ms);

                if (ms > 8)
                    latencyOver8++;

                if (ms > 16)
                    latencyOver16++;

                if (latencySamples >= 256)
                {
                    Log($"V17 KEYBOARD QUEUE: " +
                        $"Samples={latencySamples}, " +
                        $"Average={latencyTotal / latencySamples:F3} ms, " +
                        $"Max={latencyMaximum:F3} ms, " +
                        $"Over8ms={latencyOver8}, " +
                        $"Over16ms={latencyOver16}");

                    latencySamples = 0;
                    latencyTotal = 0;
                    latencyMaximum = 0;
                    latencyOver8 = 0;
                    latencyOver16 = 0;
                }
            }
        }

        public UwpKeyboardHandler(UwpHostBridge bridge)
        {
            this.bridge = bridge;
        }

        public override string Description => "Xbox Keyboard";

        public override bool IsActive => Enabled.Value;

        public override bool Initialize(GameHost host)
        {
            if (!base.Initialize(host))
                return false;

            bridge.KeyChanged += onKey;
            bridge.ActiveChanged += onActive;

            Enabled.BindValueChanged(e =>
            {
                if (!e.NewValue)
                    releaseAll();
            });

            return true;
        }

        private void onKey(int vk, bool down)
        {
            lock (sync)
            {
                if (!Enabled.Value || !bridge.IsActive)
                    return;

                Key key = convertKey(vk);

                if (key == Key.Unknown)
                    return;

                bool changed = down
                    ? pressed.Add(key)
                    : pressed.Remove(key);

                if (changed)
                    PendingInputs.Enqueue(
                        new TimedKeyInput(key, down));
            }
        }

        private void onActive(bool active)
        {
            if (!active)
                releaseAll();
        }

        private void releaseAll()
        {
            lock (sync)
            {
                foreach (var key in pressed)
                    PendingInputs.Enqueue(
                        new KeyboardKeyInput(key, false));

                pressed.Clear();
            }
        }

        private static Key convertKey(int vk)
        {
            if (vk >= 65 && vk <= 90)
                return (Key)((int)Key.A + vk - 65);

            if (vk >= 48 && vk <= 57)
                return (Key)((int)Key.Number0 + vk - 48);

            if (vk >= 112 && vk <= 123)
                return (Key)((int)Key.F1 + vk - 112);

            return vk switch
            {
                8 => Key.BackSpace,
                9 => Key.Tab,
                13 => Key.Enter,
                27 => Key.Escape,
                32 => Key.Space,
                33 => Key.PageUp,
                34 => Key.PageDown,
                35 => Key.End,
                36 => Key.Home,
                37 => Key.Left,
                38 => Key.Up,
                39 => Key.Right,
                40 => Key.Down,
                45 => Key.Insert,
                46 => Key.Delete,
                160 => Key.ShiftLeft,
                161 => Key.ShiftRight,
                162 => Key.ControlLeft,
                163 => Key.ControlRight,
                164 => Key.AltLeft,
                165 => Key.AltRight,
                _ => Key.Unknown
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                bridge.KeyChanged -= onKey;
                bridge.ActiveChanged -= onActive;
                releaseAll();
            }

            base.Dispose(disposing);
        }
    }
}

#endif

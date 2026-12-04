#if XBOX

using System;
using System.Collections.Generic;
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
                        new KeyboardKeyInput(key, down));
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

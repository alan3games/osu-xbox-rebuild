#if XBOX

using System.Collections.Generic;
using osu.Framework.Bindables;
using osu.Framework.Input.StateChanges;
using osu.Framework.Platform;
using osu.Framework.Platform.Xbox;
using osuTK;
using osuTK.Input;

namespace osu.Framework.Input.Handlers.Mouse
{
    public class UwpMouseHandler : InputHandler
    {
        private readonly UwpHostBridge bridge;
        private readonly HashSet<MouseButton> pressed = new();
        private readonly object sync = new();
        private int receivedMoves;
        private int receivedButtons;

        public BindableFloat MouseSpeed { get; }
            = new BindableFloat(1f)
            {
                MinValue = 0.01f,
                MaxValue = 10f,
                Precision = 0.001f
            };

        public BindableInt MouseDpi { get; }
            = new BindableInt(800)
            {
                MinValue = 1,
                MaxValue = 12000
            };

        public BindableBool AutoDetectDpi { get; }
            = new BindableBool(false);

        public UwpMouseHandler(UwpHostBridge bridge)
        {
            this.bridge = bridge;
        }

        public override string Description => "Xbox Mouse";

        public override bool IsActive => Enabled.Value;

        public override bool Initialize(GameHost host)
        {
            if (!base.Initialize(host))
                return false;

            Log($"V15: Mouse initialized. Enabled={Enabled.Value}");
            bridge.PointerMoved += onMove;
            bridge.PointerButtonChanged += onButton;
            bridge.PointerWheelChanged += onWheel;
            bridge.ActiveChanged += onActive;

            MouseSpeed.BindValueChanged(e =>
            {
                bridge.RawMouseSensitivity = e.NewValue;
            }, true);

            Enabled.BindValueChanged(e =>
            {
                if (!e.NewValue)
                    releaseAll();
            });

            return true;
        }

        private void onMove(float x, float y)
        {
            int count = System.Threading.Interlocked.Increment(ref receivedMoves);

            if (count <= 5 || count % 1000 == 0)
                Log($"V15: Mouse move #{count}, X={x}, Y={y}, Enabled={Enabled.Value}, Active={bridge.IsActive}");

            if (!Enabled.Value || !bridge.IsActive)
                return;

            float scale = bridge.LogicalDpi / 96f;

            PendingInputs.Enqueue(
                new MousePositionAbsoluteInput
                {
                    Position = new Vector2(
                        x * scale,
                        y * scale)
                });
        }

        private void onButton(int button, bool down)
        {
            lock (sync)
            {
                if (!Enabled.Value || !bridge.IsActive)
                    return;

                MouseButton mapped;

                switch (button)
                {
                    case 0:
                        mapped = MouseButton.Left;
                        break;
                    case 1:
                        mapped = MouseButton.Middle;
                        break;
                    case 2:
                        mapped = MouseButton.Right;
                        break;
                    case 3:
                        mapped = MouseButton.Button1;
                        break;
                    case 4:
                        mapped = MouseButton.Button2;
                        break;
                    default:
                        return;
                }

                bool changed = down
                    ? pressed.Add(mapped)
                    : pressed.Remove(mapped);

                if (changed)
                {
                    int count = System.Threading.Interlocked.Increment(
                        ref receivedButtons);

                    if (count <= 100 || count % 1000 == 0)
                        Log($"V15 BUTTON #{count}: {mapped}, Down={down}");

                    PendingInputs.Enqueue(
                        new MouseButtonInput(mapped, down));
                }
            }
        }

        private void onWheel(float x, float y, bool precise)
        {
            if (!Enabled.Value || !bridge.IsActive)
                return;

            PendingInputs.Enqueue(
                new MouseScrollRelativeInput
                {
                    Delta = new Vector2(x, y),
                    IsPrecise = precise
                });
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
                foreach (var button in pressed)
                    PendingInputs.Enqueue(
                        new MouseButtonInput(button, false));

                pressed.Clear();
            }
        }

        public override void Reset()
        {
            MouseSpeed.SetDefault();
            MouseDpi.SetDefault();
            AutoDetectDpi.SetDefault();
            base.Reset();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                bridge.PointerMoved -= onMove;
                bridge.PointerButtonChanged -= onButton;
                bridge.PointerWheelChanged -= onWheel;
                bridge.ActiveChanged -= onActive;
                releaseAll();
            }

            base.Dispose(disposing);
        }
    }
}

#endif

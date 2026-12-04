#if XBOX

using osu.Framework.Input;

namespace osu.Framework.Platform.Xbox
{
    internal class UwpTextInput : TextInputSource
    {
        private readonly UwpHostBridge bridge;
        private bool listening;

        public UwpTextInput(UwpHostBridge bridge)
        {
            this.bridge = bridge;
        }

        protected override void ActivateTextInput(
            TextInputProperties properties)
        {
            if (!listening)
            {
                bridge.TextReceived += TriggerTextInput;
                listening = true;
            }

            bridge.SetTextInputActive?.Invoke(true);
        }

        protected override void EnsureTextInputActivated(
            TextInputProperties properties)
        {
            bridge.SetTextInputActive?.Invoke(true);
        }

        protected override void DeactivateTextInput()
        {
            if (listening)
            {
                bridge.TextReceived -= TriggerTextInput;
                listening = false;
            }

            bridge.SetTextInputActive?.Invoke(false);
        }
    }
}

#endif

#if XBOX

using System;
using System.Collections.Generic;
using osu.Framework.Extensions;
using osu.Framework.Extensions.IEnumerableExtensions;
using osu.Framework.Input;
using osu.Framework.Input.Handlers;
using osu.Framework.Input.Handlers.Keyboard;
using osu.Framework.Input.Handlers.Mouse;
using osu.Framework.Input.Handlers.Joystick;
using osu.Framework.Logging;

namespace osu.Framework.Platform.Xbox
{
    public class UwpGameHost : GameHost
    {
        private readonly UwpHostBridge bridge;

        internal UwpGameHost(
            UwpHostBridge bridge,
            string gameName,
            HostOptions? options = null)
            : base(gameName, options)
        {
            this.bridge = bridge;
        }

        protected override void ChooseAndSetupRenderer()
        {
            Veldrid.D3D11.UwpDiagnostics.RunOnUiThread =
                bridge.RunOnUiThread;

            SetupRendererAndWindow(
                "veldrid",
                GraphicsSurfaceType.Direct3D11);
        }

        protected override IWindow CreateWindow(
            GraphicsSurfaceType preferredSurface)
        {
            if (preferredSurface != GraphicsSurfaceType.Direct3D11)
                throw new NotSupportedException(
                    "Xbox UWP requires Direct3D11.");

            return new UwpWindow(bridge);
        }

        protected override Clipboard CreateClipboard()
            => new HeadlessClipboard();

        protected override TextInputSource CreateTextInput()
            => new UwpTextInput(bridge);

        protected override IEnumerable<InputHandler>
            CreateAvailableInputHandlers()
        {
            yield return new UwpMouseHandler(bridge);
            yield return new UwpKeyboardHandler(bridge);
            yield return new UwpGamepadHandler(bridge);
        }

        public override IEnumerable<string> UserStoragePaths
            => bridge.StoragePath.Yield();

        public override Storage GetStorage(string path)
            => new NativeStorage(path, this);

        public override bool OpenFileExternally(string filename)
            => false;

        public override bool PresentFileExternally(string filename)
            => false;

        public override void OpenUrlExternally(string url)
        {
            if (!url.CheckIsValidUrl())
                throw new ArgumentException("Invalid URL.");

            if (bridge.LaunchUri?.Invoke(url) == true)
                return;

            Logger.Log(
                $"Unable to launch URL: {url}",
                LoggingTarget.Runtime,
                LogLevel.Important);
        }
    }
}

#endif

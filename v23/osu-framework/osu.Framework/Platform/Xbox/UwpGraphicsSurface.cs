#if XBOX

using System;
using System.Drawing;

namespace osu.Framework.Platform.Xbox
{
    internal sealed class UwpGraphicsSurface : IUwpGraphicsSurface
    {
        private readonly UwpHostBridge bridge;

        public UwpGraphicsSurface(UwpHostBridge bridge)
        {
            this.bridge = bridge;
        }

        public IntPtr WindowHandle
            => bridge.SwapChainPanelPointer;

        public object SwapChainPanelNative
            => bridge.SwapChainPanelPointer;

        public float LogicalDpi
            => bridge.LogicalDpi;

        public GraphicsSurfaceType Type
            => GraphicsSurfaceType.Direct3D11;

        public void Initialise()
        {
            if (WindowHandle == IntPtr.Zero)
                throw new InvalidOperationException(
                    "UWP SwapChainPanel is not ready.");
        }

        public Size GetDrawableSize()
            => bridge.PixelSize;
    }
}

#endif

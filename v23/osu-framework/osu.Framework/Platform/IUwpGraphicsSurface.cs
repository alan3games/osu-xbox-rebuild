#if XBOX
namespace osu.Framework.Platform
{
    internal interface IUwpGraphicsSurface : IGraphicsSurface
    {
        object SwapChainPanelNative { get; }

        float LogicalDpi { get; }
    }
}
#endif

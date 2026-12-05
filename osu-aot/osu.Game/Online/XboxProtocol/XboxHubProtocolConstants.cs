#if XBOX
namespace osu.Game.Online.XboxProtocol;

internal static class XboxHubProtocolConstants
{
    public const int InvocationMessageType = 1;
    public const int StreamItemMessageType = 2;
    public const int CompletionMessageType = 3;
    public const int StreamInvocationMessageType = 4;
    public const int CancelInvocationMessageType = 5;
    public const int PingMessageType = 6;
    public const int CloseMessageType = 7;
    public const int AckMessageType = 8;
    public const int SequenceMessageType = 9;
}
#endif

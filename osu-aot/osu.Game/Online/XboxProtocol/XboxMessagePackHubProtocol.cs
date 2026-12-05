#if XBOX
#nullable enable

using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using MessagePack;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Protocol;

namespace osu.Game.Online.XboxProtocol;

internal sealed class XboxMessagePackHubProtocol : IHubProtocol
{
    private readonly XboxDefaultMessagePackHubProtocolWorker worker;

    public XboxMessagePackHubProtocol(
        MessagePackSerializerOptions options)
    {
        worker = new XboxDefaultMessagePackHubProtocolWorker(
            options ?? throw new ArgumentNullException(nameof(options)));
    }

    public string Name => "messagepack";

    public int Version => 2;

    public TransferFormat TransferFormat => TransferFormat.Binary;

    public bool IsVersionSupported(int version)
        => version <= Version;

    public bool TryParseMessage(
        ref ReadOnlySequence<byte> input,
        IInvocationBinder binder,
        [NotNullWhen(true)] out HubMessage? message)
        => worker.TryParseMessage(ref input, binder, out message);

    public void WriteMessage(
        HubMessage message, IBufferWriter<byte> output)
        => worker.WriteMessage(message, output);

    public ReadOnlyMemory<byte> GetMessageBytes(HubMessage message)
        => worker.GetMessageBytes(message);
}
#endif

using System;
using System.Buffers;
using System.Runtime.Serialization;
using Aki.Protocol;
using Google.Protobuf;

namespace CSharpScript.Core.Net;

public readonly struct MessageSerializationBuffer : IDisposable
{
	private readonly byte[] Buffer;

	private readonly int MessageSize;

	public Span<byte> MessageSpan => new Span<byte>(Buffer, 0, MessageSize);

	public int Length => MessageSize;

	private MessageSerializationBuffer(int messageSize)
	{
		Buffer = Array.Empty<byte>();
		MessageSize = 0;
		Buffer = ArrayPool<byte>.Shared.Rent(messageSize);
		MessageSize = messageSize;
	}

	public void Dispose()
	{
		if (Buffer != null)
		{
			ArrayPool<byte>.Shared.Return(Buffer);
		}
	}

	public static MessageSerializationBuffer GetBuffer(EMessageId msgId, IMessage message)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		int messageSize = message.CalculateSize();
		MessageSerializationBuffer result = new MessageSerializationBuffer(messageSize);
		try
		{
			MessageExtensions.WriteTo(message, result.MessageSpan);
			return result;
		}
		catch (Exception ex)
		{
			result.Dispose();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ex:", ex);
			buffer[1] = ("msgId:", msgId);
			instance.Error((ELogModule)18, (ELogAuthor)64, "消息写入失败!", buffer);
			throw new SerializationException($"消息 {msgId} 序列化失败", ex);
		}
	}
}

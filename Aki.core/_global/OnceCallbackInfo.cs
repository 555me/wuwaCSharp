using Google.Protobuf;

public readonly struct OnceCallbackInfo(int messageId, IMessage? message)
{
	public readonly int MessageId = messageId;

	public readonly IMessage? Message = message;
}

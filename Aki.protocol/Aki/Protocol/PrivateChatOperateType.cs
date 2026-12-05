using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PrivateChatOperateType
{
	[OriginalName("CloseChat")]
	CloseChat,
	[OriginalName("OpenChat")]
	OpenChat,
	[OriginalName("ReadMsg")]
	ReadMsg
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActionType
{
	[OriginalName("GetItem")]
	GetItem,
	[OriginalName("SendNpcMail")]
	SendNpcMail
}

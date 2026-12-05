using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum QuestFocusReason
{
	[OriginalName("Request")]
	Request,
	[OriginalName("Inherit")]
	Inherit
}

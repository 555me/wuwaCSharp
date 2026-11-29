using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GiantResponseType
{
	[OriginalName("PlayAnimation")]
	PlayAnimation,
	[OriginalName("PlayFlow")]
	PlayFlow
}

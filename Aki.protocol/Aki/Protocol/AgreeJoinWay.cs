using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AgreeJoinWay
{
	[OriginalName("ClientActive")]
	ClientActive,
	[OriginalName("ClientTimeOut")]
	ClientTimeOut
}

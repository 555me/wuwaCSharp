using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GiantIdleNetType
{
	[OriginalName("Common")]
	Common,
	[OriginalName("Watch")]
	Watch,
	[OriginalName("Akimbo")]
	Akimbo,
	[OriginalName("Rest")]
	Rest
}

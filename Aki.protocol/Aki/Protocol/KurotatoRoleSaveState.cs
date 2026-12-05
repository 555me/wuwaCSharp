using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum KurotatoRoleSaveState
{
	[OriginalName("Undefine")]
	Undefine,
	[OriginalName("NotSaved")]
	NotSaved,
	[OriginalName("ClientSaved")]
	ClientSaved,
	[OriginalName("ServerSaved")]
	ServerSaved
}

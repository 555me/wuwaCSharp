using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SwitchRoleType
{
	[OriginalName("SignleWorld")]
	SignleWorld,
	[OriginalName("MultiWorld")]
	MultiWorld,
	[OriginalName("FbInstance")]
	FbInstance
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ShowViewType
{
	[OriginalName("None")]
	None,
	[OriginalName("GridTake")]
	GridTake,
	[OriginalName("RogueResAddRole")]
	RogueResAddRole,
	[OriginalName("PhantomEntryUnlock")]
	PhantomEntryUnlock,
	[OriginalName("RoleBuffUnlock")]
	RoleBuffUnlock,
	[OriginalName("InstResult")]
	InstResult,
	[OriginalName("RoleBond")]
	RoleBond,
	[OriginalName("AddToken")]
	AddToken
}

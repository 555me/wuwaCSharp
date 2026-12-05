using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RoguelikeGainDataType
{
	[OriginalName("Unkonw")]
	Unkonw,
	[OriginalName("Phantom")]
	Phantom,
	[OriginalName("Shop")]
	Shop,
	[OriginalName("Role")]
	Role,
	[OriginalName("CommonBuff")]
	CommonBuff,
	[OriginalName("RoleBuff")]
	RoleBuff,
	[OriginalName("Event")]
	Event,
	[OriginalName("BranchBuff")]
	BranchBuff,
	[OriginalName("Miraclecreation")]
	Miraclecreation
}

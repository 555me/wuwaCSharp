using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EShieldUpdateType
{
	[OriginalName("EShieldUpdateTypeAdd")]
	Add,
	[OriginalName("EShieldUpdateTypeDel")]
	Del,
	[OriginalName("EShieldUpdateTypeModify")]
	Modify
}

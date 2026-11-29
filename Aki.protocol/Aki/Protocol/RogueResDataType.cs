using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueResDataType
{
	[OriginalName("NoGain")]
	NoGain,
	[OriginalName("Token")]
	Token,
	[OriginalName("TokenShop")]
	TokenShop,
	[OriginalName("Phantom")]
	Phantom,
	[OriginalName("Role")]
	Role,
	[OriginalName("RoleBuff")]
	RoleBuff,
	[OriginalName("Event")]
	Event,
	[OriginalName("EventGrid")]
	EventGrid,
	[OriginalName("MiracleCreation")]
	MiracleCreation,
	[OriginalName("Effect")]
	Effect,
	[OriginalName("Complex")]
	Complex
}

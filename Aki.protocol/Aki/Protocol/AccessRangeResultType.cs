using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AccessRangeResultType
{
	[OriginalName("Trigger")]
	Trigger,
	[OriginalName("Trample")]
	Trample,
	[OriginalName("DynamicPortal")]
	DynamicPortal,
	[OriginalName("EffectArea")]
	EffectArea,
	[OriginalName("AirPassage")]
	AirPassage,
	[OriginalName("Range")]
	Range,
	[OriginalName("GravityFlip")]
	GravityFlip,
	[OriginalName("RollBlock")]
	RollBlock
}

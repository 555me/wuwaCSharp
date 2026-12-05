using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SolarSchoolBehaviorType
{
	[OriginalName("SolarSchoolBehaviorUnknown")]
	SolarSchoolBehaviorUnknown,
	[OriginalName("SolarSchoolBehaviorFixed")]
	SolarSchoolBehaviorFixed,
	[OriginalName("SolarSchoolBehaviorLow")]
	SolarSchoolBehaviorLow,
	[OriginalName("SolarSchoolBehaviorNormal")]
	SolarSchoolBehaviorNormal,
	[OriginalName("SolarSchoolBehaviorSpecial")]
	SolarSchoolBehaviorSpecial
}

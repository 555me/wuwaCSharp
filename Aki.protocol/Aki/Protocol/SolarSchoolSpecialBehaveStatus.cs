using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SolarSchoolSpecialBehaveStatus
{
	[OriginalName("SolarSchoolSpecialBehaveNone")]
	SolarSchoolSpecialBehaveNone,
	[OriginalName("SolarSchoolSpecialBehaveAppeared")]
	SolarSchoolSpecialBehaveAppeared,
	[OriginalName("SolarSchoolSpecialBehaveAccepted")]
	SolarSchoolSpecialBehaveAccepted,
	[OriginalName("SolarSchoolSpecialBehaveCompleted")]
	SolarSchoolSpecialBehaveCompleted,
	[OriginalName("SolarSchoolSpecialBehaveFailed")]
	SolarSchoolSpecialBehaveFailed
}

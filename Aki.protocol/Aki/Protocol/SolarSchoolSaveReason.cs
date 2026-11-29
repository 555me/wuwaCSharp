using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SolarSchoolSaveReason
{
	[OriginalName("SolarSchoolReasonManual")]
	SolarSchoolReasonManual,
	[OriginalName("SolarSchoolReasonNewWeek")]
	SolarSchoolReasonNewWeek,
	[OriginalName("SolarSchoolReasonNewCycle")]
	SolarSchoolReasonNewCycle,
	[OriginalName("SolarSchoolReasonLoad")]
	SolarSchoolReasonLoad
}

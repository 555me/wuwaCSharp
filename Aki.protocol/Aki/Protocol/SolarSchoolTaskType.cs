using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SolarSchoolTaskType
{
	[OriginalName("SolarSchoolResident")]
	SolarSchoolResident,
	[OriginalName("SolarSchoolLimited")]
	SolarSchoolLimited
}

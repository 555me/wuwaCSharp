using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SolarSchoolAttrType
{
	[OriginalName("SolarSchoolAttrUnknown")]
	SolarSchoolAttrUnknown,
	[OriginalName("SolarSchoolAttrKnowledge")]
	SolarSchoolAttrKnowledge,
	[OriginalName("SolarSchoolAttrThinking")]
	SolarSchoolAttrThinking,
	[OriginalName("SolarSchoolAttrArt")]
	SolarSchoolAttrArt,
	[OriginalName("SolarSchoolAttrPhysical")]
	SolarSchoolAttrPhysical,
	[OriginalName("SolarSchoolAttrEmotion")]
	SolarSchoolAttrEmotion,
	[OriginalName("SolarSchoolAttrPopularity")]
	SolarSchoolAttrPopularity,
	[OriginalName("SolarSchoolAttrFatigue")]
	SolarSchoolAttrFatigue,
	[OriginalName("SolarSchoolAttrCurrency")]
	SolarSchoolAttrCurrency
}

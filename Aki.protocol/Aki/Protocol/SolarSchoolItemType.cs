using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SolarSchoolItemType
{
	[OriginalName("SolarSchoolItemNormal")]
	SolarSchoolItemNormal,
	[OriginalName("SolarSchoolItemGift")]
	SolarSchoolItemGift,
	[OriginalName("SolarSchoolItemSpecial")]
	SolarSchoolItemSpecial
}

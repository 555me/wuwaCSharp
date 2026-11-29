using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DangoBrawlDamageType
{
	[OriginalName("DangoBrawlDamageWeapon")]
	DangoBrawlDamageWeapon,
	[OriginalName("DangoBrawlDamageEffect")]
	DangoBrawlDamageEffect
}

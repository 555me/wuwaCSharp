using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EBuffSourceType
{
	[OriginalName("NoneSource")]
	NoneSource,
	[OriginalName("DarkTidePhantom")]
	DarkTidePhantom,
	[OriginalName("DarkTideWeapon")]
	DarkTideWeapon
}

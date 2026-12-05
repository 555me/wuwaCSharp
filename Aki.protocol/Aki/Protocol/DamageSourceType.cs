using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DamageSourceType
{
	[OriginalName("FromBullet")]
	FromBullet,
	[OriginalName("FromEffect")]
	FromEffect
}

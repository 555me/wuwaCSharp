using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EBulletCreateSource
{
	[OriginalName("NormalSource")]
	NormalSource,
	[OriginalName("ReboundSource")]
	ReboundSource,
	[OriginalName("CollisionSpawnSource")]
	CollisionSpawnSource
}

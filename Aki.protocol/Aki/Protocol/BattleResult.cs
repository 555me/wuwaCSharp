using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BattleResult
{
	[OriginalName("AllKill")]
	AllKill,
	[OriginalName("Death")]
	Death,
	[OriginalName("Run")]
	Run,
	[OriginalName("Kill")]
	Kill
}

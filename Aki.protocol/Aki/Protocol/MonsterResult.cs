using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MonsterResult
{
	[OriginalName("MonsterResultDeath")]
	Death,
	[OriginalName("MonsterResultRun")]
	Run
}

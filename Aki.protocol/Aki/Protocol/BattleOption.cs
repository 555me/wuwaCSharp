using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BattleOption
{
	[OriginalName("LoadLevelPlayFail")]
	LoadLevelPlayFail,
	[OriginalName("LoadLevelPlaySucc")]
	LoadLevelPlaySucc,
	[OriginalName("SkipBattle")]
	SkipBattle
}

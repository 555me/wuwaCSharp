using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BattleModule
{
	[OriginalName("Damage")]
	Damage,
	[OriginalName("GameplayEffect")]
	GameplayEffect,
	[OriginalName("Log")]
	Log
}

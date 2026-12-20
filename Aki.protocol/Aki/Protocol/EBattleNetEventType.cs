using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EBattleNetEventType
{
	[OriginalName("EBNTNone")]
	Ebntnone,
	[OriginalName("CustomBattle")]
	CustomBattle
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EMsgFunction
{
	[OriginalName("FunctionNone")]
	FunctionNone,
	[OriginalName("BattleInfo")]
	BattleInfo
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BattlePassType
{
	[OriginalName("Free")]
	Free,
	[OriginalName("Pay")]
	Pay
}

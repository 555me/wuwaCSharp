using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomBattleBoardSettleType
{
	[OriginalName("CommonSettle")]
	CommonSettle,
	[OriginalName("RoundSettle")]
	RoundSettle,
	[OriginalName("LimitSettle")]
	LimitSettle,
	[OriginalName("Skip")]
	Skip
}

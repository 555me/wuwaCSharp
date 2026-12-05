using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BattlePassPayStatus
{
	[OriginalName("NoPaid")]
	NoPaid,
	[OriginalName("Paid")]
	Paid,
	[OriginalName("Advanced")]
	Advanced
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TrapDefenseGainingUpdateReason
{
	[OriginalName("GMAddGroup")]
	GmaddGroup,
	[OriginalName("ShopProduct")]
	ShopProduct,
	[OriginalName("RewardSelect")]
	RewardSelect
}

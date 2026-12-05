using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FloroRanchPlayShopBuyType
{
	[OriginalName("BuyCard")]
	BuyCard,
	[OriginalName("BuyGardGroup")]
	BuyGardGroup,
	[OriginalName("BuyToy")]
	BuyToy
}

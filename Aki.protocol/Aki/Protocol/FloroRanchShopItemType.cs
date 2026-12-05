using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FloroRanchShopItemType
{
	[OriginalName("Card")]
	Card,
	[OriginalName("CardGroup")]
	CardGroup,
	[OriginalName("ShopToy")]
	ShopToy
}

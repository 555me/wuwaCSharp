using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PayShopItemType
{
	[OriginalName("Normal")]
	Normal,
	[OriginalName("Direct")]
	Direct
}

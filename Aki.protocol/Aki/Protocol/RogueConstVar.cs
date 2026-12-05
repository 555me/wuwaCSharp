using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RogueConstVar
{
	[OriginalName("Zero")]
	Zero = 0,
	[OriginalName("ShopBindId")]
	ShopBindId = -1,
	[OriginalName("EventBindId")]
	EventBindId = -2,
	[OriginalName("EventRoleBuffBindId")]
	EventRoleBuffBindId = -3
}

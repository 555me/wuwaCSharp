using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FavorItemType
{
	[OriginalName("Word")]
	Word,
	[OriginalName("Story")]
	Story,
	[OriginalName("Goods")]
	Goods
}

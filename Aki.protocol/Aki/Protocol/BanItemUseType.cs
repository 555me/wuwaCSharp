using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BanItemUseType
{
	[OriginalName("BanItemUseNone")]
	BanItemUseNone,
	[OriginalName("BanItemUseAll")]
	BanItemUseAll,
	[OriginalName("BanItemUseZither")]
	BanItemUseZither
}

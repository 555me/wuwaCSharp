using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FavorItemStatus
{
	[OriginalName("ItemLocked")]
	ItemLocked,
	[OriginalName("ItemCanUnLock")]
	ItemCanUnLock,
	[OriginalName("ItemUnLocked")]
	ItemUnLocked
}

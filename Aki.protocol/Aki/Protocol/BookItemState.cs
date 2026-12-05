using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BookItemState
{
	[OriginalName("BookItemLock")]
	BookItemLock,
	[OriginalName("BookItemUnlock")]
	BookItemUnlock,
	[OriginalName("BookItemRewarded")]
	BookItemRewarded
}

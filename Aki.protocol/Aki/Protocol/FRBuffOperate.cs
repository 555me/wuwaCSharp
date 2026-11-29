using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum FRBuffOperate
{
	[OriginalName("BuffOpAdd")]
	BuffOpAdd,
	[OriginalName("BuffOpRemove")]
	BuffOpRemove,
	[OriginalName("BuffOpUpdate")]
	BuffOpUpdate
}

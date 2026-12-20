using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum LimitResourceOpType
{
	[OriginalName("LROpAdd")]
	LropAdd,
	[OriginalName("LROpRemove")]
	LropRemove
}

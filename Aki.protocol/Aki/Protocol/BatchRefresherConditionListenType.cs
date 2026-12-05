using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum BatchRefresherConditionListenType
{
	[OriginalName("BatchCreate")]
	BatchCreate,
	[OriginalName("BatchClear")]
	BatchClear
}

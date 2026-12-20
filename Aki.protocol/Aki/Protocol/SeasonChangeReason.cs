using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SeasonChangeReason
{
	[OriginalName("TimeChange")]
	TimeChange,
	[OriginalName("MapControl")]
	MapControl
}

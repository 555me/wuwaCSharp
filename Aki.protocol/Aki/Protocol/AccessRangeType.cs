using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AccessRangeType
{
	[OriginalName("RangeEnter")]
	RangeEnter,
	[OriginalName("RangeLeave")]
	RangeLeave,
	[OriginalName("RangeInit")]
	RangeInit,
	[OriginalName("RangeInitOut")]
	RangeInitOut
}

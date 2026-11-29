using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GridPbDirection
{
	[OriginalName("GridForward")]
	GridForward,
	[OriginalName("GridBackward")]
	GridBackward,
	[OriginalName("GridLeft")]
	GridLeft,
	[OriginalName("GridRight")]
	GridRight
}

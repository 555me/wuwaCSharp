using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RbGridDirection
{
	[OriginalName("RbForward")]
	RbForward,
	[OriginalName("RbBackward")]
	RbBackward,
	[OriginalName("RbRight")]
	RbRight,
	[OriginalName("RbLeft")]
	RbLeft
}

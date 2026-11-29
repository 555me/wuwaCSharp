using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DestroyType
{
	[OriginalName("NotDelay")]
	NotDelay,
	[OriginalName("Delay")]
	Delay
}

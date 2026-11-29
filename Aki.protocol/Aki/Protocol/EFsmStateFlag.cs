using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EFsmStateFlag
{
	[OriginalName("Changed")]
	Changed,
	[OriginalName("Confirmed")]
	Confirmed
}

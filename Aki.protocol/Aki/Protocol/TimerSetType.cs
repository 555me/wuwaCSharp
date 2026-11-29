using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TimerSetType
{
	[OriginalName("Add")]
	Add,
	[OriginalName("Sub")]
	Sub,
	[OriginalName("Set")]
	Set
}

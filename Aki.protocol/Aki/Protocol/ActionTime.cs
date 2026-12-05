using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActionTime
{
	[OriginalName("Enter")]
	Enter,
	[OriginalName("Complete")]
	Complete
}

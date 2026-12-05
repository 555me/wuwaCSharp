using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActionScreenOperationType
{
	[OriginalName("Close")]
	Close,
	[OriginalName("Open")]
	Open
}

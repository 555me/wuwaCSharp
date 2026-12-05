using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ConsumptiveTaskType
{
	[OriginalName("Unknown")]
	Unknown,
	[OriginalName("Single")]
	Single,
	[OriginalName("Cycle")]
	Cycle
}

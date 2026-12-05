using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MotorTaskTypePb
{
	[OriginalName("Unknown")]
	Unknown,
	[OriginalName("Single")]
	Single,
	[OriginalName("Limited")]
	Limited,
	[OriginalName("Cycle")]
	Cycle
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ClientStepState
{
	[OriginalName("NoStep")]
	NoStep,
	[OriginalName("SpecialEffect")]
	SpecialEffect,
	[OriginalName("EventPloting")]
	EventPloting
}

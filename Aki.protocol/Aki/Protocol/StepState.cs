using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum StepState
{
	[OriginalName("NotInit")]
	NotInit,
	[OriginalName("WaitConfirm")]
	WaitConfirm,
	[OriginalName("WaitEffect")]
	WaitEffect,
	[OriginalName("EffectInterrupt")]
	EffectInterrupt
}

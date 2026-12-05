using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PinballInGameStatePb
{
	[OriginalName("NotInitiated")]
	NotInitiated,
	[OriginalName("InProgress")]
	InProgress,
	[OriginalName("SettlePreSubmit")]
	SettlePreSubmit,
	[OriginalName("SettleFinish")]
	SettleFinish
}

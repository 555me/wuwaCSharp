using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SlientFirstAwardState
{
	[OriginalName("NotUnlock")]
	NotUnlock,
	[OriginalName("NotFinish")]
	NotFinish,
	[OriginalName("IsFinish")]
	IsFinish,
	[OriginalName("IsReceive")]
	IsReceive
}

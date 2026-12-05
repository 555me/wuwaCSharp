using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RecallState
{
	[OriginalName("RecallStateNotStart")]
	NotStart,
	[OriginalName("RecallStateProgress")]
	Progress,
	[OriginalName("RecallStateFinish")]
	Finish,
	[OriginalName("RecallStateDelete")]
	Delete
}

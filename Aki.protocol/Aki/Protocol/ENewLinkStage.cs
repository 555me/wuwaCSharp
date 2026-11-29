using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ENewLinkStage
{
	[OriginalName("NewLinkStageNone")]
	NewLinkStageNone,
	[OriginalName("NewLinkStageLock")]
	NewLinkStageLock,
	[OriginalName("Accumulate")]
	Accumulate,
	[OriginalName("Ready")]
	Ready,
	[OriginalName("Burst")]
	Burst
}

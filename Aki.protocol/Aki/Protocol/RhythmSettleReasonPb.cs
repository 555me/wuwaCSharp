using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum RhythmSettleReasonPb
{
	[OriginalName("Complete")]
	Complete,
	[OriginalName("Quit")]
	Quit
}

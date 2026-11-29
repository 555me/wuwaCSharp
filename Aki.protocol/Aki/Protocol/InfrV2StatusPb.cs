using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum InfrV2StatusPb
{
	[OriginalName("InfrV2StatusLock")]
	InfrV2StatusLock,
	[OriginalName("InfrV2StatusProgress")]
	InfrV2StatusProgress,
	[OriginalName("InfrV2StatusComplete")]
	InfrV2StatusComplete
}

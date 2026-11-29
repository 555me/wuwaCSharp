using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum InfrStatusPb
{
	[OriginalName("InfrStatusLock")]
	InfrStatusLock,
	[OriginalName("InfrStatusProgress")]
	InfrStatusProgress,
	[OriginalName("InfrStatusComplete")]
	InfrStatusComplete
}

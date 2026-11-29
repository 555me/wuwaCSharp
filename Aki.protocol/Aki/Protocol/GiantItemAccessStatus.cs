using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum GiantItemAccessStatus
{
	[OriginalName("AccessLock")]
	AccessLock,
	[OriginalName("AccessNoraml")]
	AccessNoraml,
	[OriginalName("AccessFinish")]
	AccessFinish
}

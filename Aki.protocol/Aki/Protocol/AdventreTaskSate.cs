using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum AdventreTaskSate
{
	[OriginalName("UnFinish")]
	UnFinish,
	[OriginalName("Finish")]
	Finish,
	[OriginalName("Received")]
	Received
}

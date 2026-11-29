using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ELinkExitReason
{
	[OriginalName("LinkExitNormal")]
	LinkExitNormal,
	[OriginalName("LinkExitTimeout")]
	LinkExitTimeout
}

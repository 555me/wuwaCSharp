using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ZitherOpState
{
	[OriginalName("OpEnter")]
	OpEnter,
	[OriginalName("OpExit")]
	OpExit
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum KeepMovementState
{
	[OriginalName("KeepMovementStateInvalid")]
	Invalid,
	[OriginalName("Kite")]
	Kite,
	[OriginalName("Soar")]
	Soar
}

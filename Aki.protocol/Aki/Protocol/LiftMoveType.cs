using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum LiftMoveType
{
	[OriginalName("Default")]
	Default,
	[OriginalName("Teleport")]
	Teleport,
	[OriginalName("CustomSpeed")]
	CustomSpeed,
	[OriginalName("Circular")]
	Circular
}

using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum StaticHookMoveType
{
	[OriginalName("Hook")]
	Hook,
	[OriginalName("Pull")]
	Pull
}

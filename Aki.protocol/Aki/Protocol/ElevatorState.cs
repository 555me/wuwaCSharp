using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ElevatorState
{
	[OriginalName("End")]
	End,
	[OriginalName("Forward")]
	Forward,
	[OriginalName("Reverse")]
	Reverse
}

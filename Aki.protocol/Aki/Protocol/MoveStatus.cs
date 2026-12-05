using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MoveStatus
{
	[OriginalName("MoveStatusStop")]
	Stop,
	[OriginalName("MoveStatusMoving")]
	Moving,
	[OriginalName("MoveStatusInterrupt")]
	Interrupt,
	[OriginalName("MoveStatusSwitch")]
	Switch
}

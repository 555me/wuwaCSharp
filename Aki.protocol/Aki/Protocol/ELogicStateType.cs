using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ELogicStateType
{
	[OriginalName("CharPositionState")]
	CharPositionState,
	[OriginalName("CharMoveState")]
	CharMoveState,
	[OriginalName("CharDirectionState")]
	CharDirectionState,
	[OriginalName("CharPositionSubState")]
	CharPositionSubState
}

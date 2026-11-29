using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMagicDice.EDiceGameFlowError")]
public enum EDiceGameFlowError : byte
{
	None,
	ManagerNotStarted,
	SessionInvalid,
	DiceCountLimitExceeded,
	ContractError,
	FlowRejected,
	OutOfBoardRange,
	ResourceLoadFailed,
	EDiceGameFlowError_MAX
}

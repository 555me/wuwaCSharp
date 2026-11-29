using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/AIModule.EBTNodeResult")]
public enum EBTNodeResult
{
	Succeeded,
	Failed,
	Aborted,
	InProgress,
	EBTNodeResult_MAX
}

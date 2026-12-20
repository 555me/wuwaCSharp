using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EKuroHoverPlaneMoveMode")]
public enum EKuroHoverPlaneMoveMode : byte
{
	InputDirection,
	ForwardOnly,
	EKuroHoverPlaneMoveMode_MAX
}

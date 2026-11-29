using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EKuroBudClimbingPhase")]
public enum EKuroBudClimbingPhase : byte
{
	None,
	Idle,
	Launch,
	Cruise,
	Arrive,
	ToggleToFloating,
	FloatingIdle,
	Floating,
	EKuroBudClimbingPhase_MAX
}

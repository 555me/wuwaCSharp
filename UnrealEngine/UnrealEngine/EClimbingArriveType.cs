using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EClimbingArriveType")]
public enum EClimbingArriveType
{
	None,
	ClimbOnTop,
	ClimbVault,
	ClimbDownArrive,
	ClimbBlockUp,
	EClimbingArriveType_MAX
}

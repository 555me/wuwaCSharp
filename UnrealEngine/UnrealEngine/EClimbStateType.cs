using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.EClimbStateType")]
public enum EClimbStateType : byte
{
	None,
	EnterClimb,
	Climbing,
	ExitClimb,
	EClimbStateType_MAX
}

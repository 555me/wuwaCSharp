using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroComponent.ESplineRunState")]
public enum ESplineRunState : byte
{
	None,
	Trip,
	ReturnTrip,
	ESplineRunState_MAX
}

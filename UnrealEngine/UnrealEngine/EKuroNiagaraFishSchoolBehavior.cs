using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroNiagaraFishSchoolBehavior")]
public enum EKuroNiagaraFishSchoolBehavior : byte
{
	Idle,
	FollowActor,
	FollowLocation,
	Orbit,
	EKuroNiagaraFishSchoolBehavior_MAX
}

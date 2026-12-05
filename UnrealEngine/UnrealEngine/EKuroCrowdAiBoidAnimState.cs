using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroCrowdAi.EKuroCrowdAiBoidAnimState")]
public enum EKuroCrowdAiBoidAnimState : byte
{
	Idle,
	Walking,
	Born,
	Destroy,
	Perform,
	EKuroCrowdAiBoidAnimState_MAX
}

using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EAnimInstanceUpdateState")]
public enum EAnimInstanceUpdateState : byte
{
	NotStart,
	Updating,
	Loading,
	Evaluating,
	Complete,
	EAnimInstanceUpdateState_MAX
}

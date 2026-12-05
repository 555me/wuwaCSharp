using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/TriggerEffect.ETriggerEffectSide")]
public enum ETriggerEffectSide : byte
{
	Left,
	Right,
	Both,
	TriggerEffectSide_Count,
	ETriggerEffectSide_MAX
}

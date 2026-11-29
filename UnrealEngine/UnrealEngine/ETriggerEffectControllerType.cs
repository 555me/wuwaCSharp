using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/TriggerEffect.ETriggerEffectControllerType")]
public enum ETriggerEffectControllerType : byte
{
	DualSense,
	Sense,
	BothControllerTypes,
	TriggerEffectControllerType_Count,
	ETriggerEffectControllerType_MAX
}

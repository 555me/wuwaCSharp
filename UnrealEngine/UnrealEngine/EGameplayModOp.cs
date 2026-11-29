using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/GameplayAbilities.EGameplayModOp")]
public enum EGameplayModOp
{
	Additive,
	Multiplicitive,
	AdvancedMultiply,
	Override,
	Max,
	EGameplayModOp_MAX
}

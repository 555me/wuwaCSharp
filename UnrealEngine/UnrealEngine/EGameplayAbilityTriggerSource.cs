using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/GameplayAbilities.EGameplayAbilityTriggerSource")]
public enum EGameplayAbilityTriggerSource
{
	GameplayEvent,
	OwnedTagAdded,
	OwnedTagPresent,
	EGameplayAbilityTriggerSource_MAX
}

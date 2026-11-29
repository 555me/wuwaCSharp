using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ECameraShakeDurationType")]
public enum ECameraShakeDurationType : byte
{
	Fixed,
	Infinite,
	Custom,
	ECameraShakeDurationType_MAX
}

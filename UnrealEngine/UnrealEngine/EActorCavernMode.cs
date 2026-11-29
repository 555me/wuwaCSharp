using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.EActorCavernMode")]
public enum EActorCavernMode : byte
{
	ActorCavernMode_None,
	ActorCavernMode_Outside,
	ActorCavernMode_Inside,
	ActorCavernMode_IntermediateZone,
	ActorCavernMode_MAX
}

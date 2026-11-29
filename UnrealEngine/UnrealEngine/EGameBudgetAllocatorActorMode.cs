using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.EGameBudgetAllocatorActorMode")]
public enum EGameBudgetAllocatorActorMode : byte
{
	GBA_ActorMode_Rendered,
	GBA_ActorMode_NotRendered,
	GBA_ActorMode_Fighting,
	GBA_ActorMode_Num,
	GBA_ActorMode_MAX
}

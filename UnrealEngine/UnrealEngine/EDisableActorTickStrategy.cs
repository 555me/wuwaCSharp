using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.EDisableActorTickStrategy")]
public enum EDisableActorTickStrategy : byte
{
	DisableActorTickStrategy_None,
	DisableActorTickStrategy_DistanceOnly,
	DisableActorTickStrategy_NotRenderedOnly,
	DisableActorTickStrategy_NotRenderedAndDistance,
	DisableActorTickStrategy_MaxInterval,
	DisableActorTickStrategy_MAX
}

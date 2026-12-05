using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.EGameBudgetBlueprintGroup")]
public enum EGameBudgetBlueprintGroup : byte
{
	None = 0,
	DisableTick = 1,
	Singleton = 2,
	SceneActor = 3,
	FarActor = 7,
	SuperFarActor = 4,
	DynamicPhysicsInteractionActor = 5,
	StaticPhysicInteractionActor = 6,
	HighPriorityPhysicInteractionActor = 8,
	SparseGridPhysicsInteractionActor = 10,
	SpecialBlueprintActor = 9,
	ScreenDecalActor = 11,
	Max = 12,
	EGameBudgetBlueprintGroup_MAX = 13
}

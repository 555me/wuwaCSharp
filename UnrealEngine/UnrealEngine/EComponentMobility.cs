using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EComponentMobility")]
public enum EComponentMobility
{
	Static,
	Stationary,
	Movable,
	EComponentMobility_MAX
}

using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.ECharPositionStateType")]
public enum ECharPositionStateType : byte
{
	Ground,
	Climb,
	Air,
	Water,
	Ski,
	Ride,
	RailSlide,
	Floating,
	MechAllTerrain,
	FlowerAllTerrain,
	BudClimbing,
	ECharPositionStateType_MAX
}

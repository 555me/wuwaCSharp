using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EKuroCustomMovementMode")]
public enum EKuroCustomMovementMode : byte
{
	Climb,
	Swim,
	Glide,
	Pendulum,
	Slide,
	UpToWalkOnWater,
	Leisure,
	Soar,
	Ski,
	Roll,
	Kite,
	Ride,
	RailSlide,
	SplineClimb,
	Swing,
	Floating,
	MechHover,
	MechJetFlight,
	Diving,
	FlowerFlying,
	BudClimbing,
	EKuroCustomMovementMode_MAX
}

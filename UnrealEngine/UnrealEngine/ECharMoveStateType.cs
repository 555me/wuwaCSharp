using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.ECharMoveStateType")]
public enum ECharMoveStateType : byte
{
	Other,
	Stand,
	Walk,
	WalkStop,
	Run,
	RunStop,
	Sprint,
	SprintStop,
	Dodge,
	LandRoll,
	KnockDown,
	Parry,
	SoftKnock,
	HeavyKnock,
	NormalClimb,
	FastClimb,
	Glide,
	KnockUp,
	FastSwim,
	NormalSwim,
	Swing,
	Captured,
	Slide,
	Flying,
	EnterClimb,
	ExitClimb,
	NormalSki,
	StandUp,
	Soar,
	Roll,
	Kite,
	Gongduola,
	NpcVehicle,
	WalkOnAir,
	BreakWeakness,
	Floating,
	Rise,
	Drop,
	FloatingGround,
	MechHover,
	MechJetFlight,
	Diving,
	FlowerFlying,
	BudClimbing,
	MechHoverMoving,
	MechHoverMoveStop,
	ECharMoveStateType_MAX
}

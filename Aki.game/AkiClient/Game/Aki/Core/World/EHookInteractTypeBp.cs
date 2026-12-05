using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.World;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/World/EHookInteractTypeBp.EHookInteractTypeBp")]
public enum EHookInteractTypeBp : byte
{
	FixedPointHook,
	SuiGuangHook,
	KiteHook,
	RagDollJumpingPoint,
	RagDollClimbingPoint,
	MovementPointHook,
	SlashHook,
	LightSlashHook,
	ChargeSlashHook,
	CableWayHook,
	FollowerShoot,
	MotorPullInteract,
	SpaceStationEnergyCore,
	MotorEject,
	EHookInteractTypeBp_MAX
}

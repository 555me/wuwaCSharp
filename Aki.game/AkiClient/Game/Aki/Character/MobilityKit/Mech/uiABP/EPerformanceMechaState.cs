using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/MobilityKit/Mech/uiABP/EPerformanceMechaState.EPerformanceMechaState")]
public enum EPerformanceMechaState : byte
{
	None,
	MechaIdle,
	MechaDiy,
	MechaPart_Head,
	MechaPart_UpperBody,
	MechaPart_LowerBody,
	MechaPart_Weapon,
	MechaPart_Propeller,
	EPerformanceMechaState_MAX
}

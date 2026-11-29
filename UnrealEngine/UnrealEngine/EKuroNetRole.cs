using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EKuroNetRole")]
public enum EKuroNetRole
{
	KURO_ROLE_None,
	KURO_ROLE_SimulatedProxy,
	KURO_ROLE_AutonomousProxy,
	KURO_ROLE_Authority,
	KURO_ROLE_MAX
}

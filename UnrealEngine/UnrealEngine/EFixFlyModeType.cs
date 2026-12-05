using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroVehicle.EFixFlyModeType")]
public enum EFixFlyModeType : byte
{
	FixHook,
	Catapult,
	EFixFlyModeType_MAX
}

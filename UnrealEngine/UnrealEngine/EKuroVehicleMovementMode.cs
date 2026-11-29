using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroVehicle.EKuroVehicleMovementMode")]
public enum EKuroVehicleMovementMode
{
	KURO_VEHICLE_MOVE_None,
	KURO_VEHICLE_MOVE_Falling,
	KURO_VEHICLE_MOVE_Shipping,
	KURO_VEHICLE_MOVE_Motorcycling,
	KURO_VEHICLE_MOVE_Custom,
	KURO_VEHICLE_MOVE_MAX
}

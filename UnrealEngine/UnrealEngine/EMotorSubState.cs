using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroVehicle.EMotorSubState")]
public enum EMotorSubState : byte
{
	Stop,
	TwoWheelMoving,
	OneWheelMoving,
	AirMoving,
	BrakingTurn,
	Soaring,
	EMotorSubState_MAX
}

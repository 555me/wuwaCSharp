using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroVehicle.EMotorPart")]
public enum EMotorPart : byte
{
	Body,
	FrontWheel,
	BackWheel,
	EMotorPart_MAX
}

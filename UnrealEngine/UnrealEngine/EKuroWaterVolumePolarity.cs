using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroWaterDetection.EKuroWaterVolumePolarity")]
public enum EKuroWaterVolumePolarity : byte
{
	Water,
	Air,
	None,
	EKuroWaterVolumePolarity_MAX
}

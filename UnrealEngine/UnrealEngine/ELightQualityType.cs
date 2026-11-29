using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ELightQualityType")]
public enum ELightQualityType
{
	LightQualityExtremelyHigh,
	LightQualityHigh,
	LightQualityMiddle,
	LightQualityLow,
	LightQualityExtremelyLow,
	ELightQualityType_MAX
}

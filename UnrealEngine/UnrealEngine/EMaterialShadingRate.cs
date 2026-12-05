using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EMaterialShadingRate")]
public enum EMaterialShadingRate
{
	MSR_1x1,
	MSR_2x1,
	MSR_1x2,
	MSR_2x2,
	MSR_4x2,
	MSR_2x4,
	MSR_4x4,
	MSR_Count,
	MSR_MAX
}

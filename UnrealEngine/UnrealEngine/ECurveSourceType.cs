using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.ECurveSourceType")]
public enum ECurveSourceType : byte
{
	Function,
	CurveFloat,
	ECurveSourceType_MAX
}

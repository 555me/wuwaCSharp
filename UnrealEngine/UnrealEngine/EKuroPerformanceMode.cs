using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroPerformanceMode")]
public enum EKuroPerformanceMode
{
	EPM_OutPerformanceMode,
	EPM_InPerformanceMode,
	EPM_MAX
}

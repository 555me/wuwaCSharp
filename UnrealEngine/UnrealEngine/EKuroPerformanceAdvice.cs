using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroPerformance.EKuroPerformanceAdvice")]
public enum EKuroPerformanceAdvice
{
	Pa_Error = -2,
	Pa_None,
	Pa_Free,
	Pa_CBound,
	Pa_GBound,
	Pa_CGBound,
	Pa_Downgrade,
	Pa_Upgrade,
	Pa_MAX
}

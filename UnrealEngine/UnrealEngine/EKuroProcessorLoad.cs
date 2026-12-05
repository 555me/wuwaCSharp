using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroPerformance.EKuroProcessorLoad")]
public enum EKuroProcessorLoad
{
	PL_UnKnown = -1,
	PL_Low,
	PL_Medium,
	PL_High,
	PL_Max,
	PL_MAX
}

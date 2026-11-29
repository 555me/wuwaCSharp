using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroPerformance.EKuroThermalStatus")]
public enum EKuroThermalStatus
{
	Ts_None,
	Ts_Light,
	Ts_Moderate,
	Ts_Severe,
	Ts_Critical,
	Ts_MAX
}

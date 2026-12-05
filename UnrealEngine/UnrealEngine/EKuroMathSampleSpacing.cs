using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMath.EKuroMathSampleSpacing")]
public enum EKuroMathSampleSpacing : byte
{
	UniformDistance,
	UniformTime,
	ErrorTolerance,
	OriginPoints,
	EKuroMathSampleSpacing_MAX
}

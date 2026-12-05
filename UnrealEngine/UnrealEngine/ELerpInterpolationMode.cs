using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ELerpInterpolationMode")]
public enum ELerpInterpolationMode
{
	QuatInterp,
	EulerInterp,
	DualQuatInterp,
	ELerpInterpolationMode_MAX
}

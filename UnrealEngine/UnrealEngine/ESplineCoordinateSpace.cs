using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ESplineCoordinateSpace")]
public enum ESplineCoordinateSpace
{
	Local,
	World,
	ESplineCoordinateSpace_MAX
}

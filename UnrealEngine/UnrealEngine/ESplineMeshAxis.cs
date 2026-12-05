using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ESplineMeshAxis")]
public enum ESplineMeshAxis
{
	X,
	Y,
	Z,
	ESplineMeshAxis_MAX
}

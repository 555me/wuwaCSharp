using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ECameraProjectionMode")]
public enum ECameraProjectionMode
{
	Perspective,
	Orthographic,
	ECameraProjectionMode_MAX
}

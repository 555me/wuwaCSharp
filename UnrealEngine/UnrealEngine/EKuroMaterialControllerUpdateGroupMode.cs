using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EKuroMaterialControllerUpdateGroupMode")]
public enum EKuroMaterialControllerUpdateGroupMode : byte
{
	Default,
	CharMesh,
	Custom,
	EKuroMaterialControllerUpdateGroupMode_MAX
}

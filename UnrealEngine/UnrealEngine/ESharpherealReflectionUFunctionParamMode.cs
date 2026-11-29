using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Sharphereal.ESharpherealReflectionUFunctionParamMode")]
public enum ESharpherealReflectionUFunctionParamMode : byte
{
	None,
	In,
	Ref,
	Out,
	ESharpherealReflectionUFunctionParamMode_MAX
}

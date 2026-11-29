using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.ECharacterControllerUVSwitch")]
public enum ECharacterControllerUVSwitch : byte
{
	UV1,
	UV2,
	UV3,
	UV4,
	ScreenUV,
	ECharacterControllerUVSwitch_Max,
	ECharacterControllerUVSwitch_MAX
}

using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroCharSlotSpecifiedType")]
public enum EKuroCharSlotSpecifiedType : byte
{
	All,
	BodyAndOutline,
	Body,
	Outline,
	ECharacterSlotSpecifiedType_Max,
	EKuroCharSlotSpecifiedType_MAX
}

using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EHorizTextAligment")]
public enum EHorizTextAligment
{
	EHTA_Left,
	EHTA_Center,
	EHTA_Right,
	EHTA_MAX
}

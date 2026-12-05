using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_ShapeBarSide")]
public enum EKSC_ShapeBarSide : byte
{
	Left,
	Right,
	EKSC_MAX
}

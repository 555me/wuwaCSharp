using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EToggleTransitionState")]
public enum EToggleTransitionState : byte
{
	ETT_UnCheckedUnHover,
	ETT_UnCheckedHover,
	ETT_UnCheckedPressed,
	ETT_CheckedUnHover,
	ETT_CheckedHover,
	ETT_CheckedPressed,
	ETT_UnDeterminedUnHover,
	ETT_UnDeterminedHover,
	ETT_UnDeterminedPressed,
	ETT_MAX
}

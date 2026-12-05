using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EToggleAudioTransitionState")]
public enum EToggleAudioTransitionState : byte
{
	ETT_None,
	ETT_NormalToHighLight,
	ETT_HighlightedPress,
	ETT_UncheckedClick,
	ETT_CheckedClick,
	ETT_DisabledPress,
	ETT_MAX
}

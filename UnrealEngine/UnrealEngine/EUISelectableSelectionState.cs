using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EUISelectableSelectionState")]
public enum EUISelectableSelectionState : byte
{
	Normal,
	Highlighted,
	Pressed,
	Disabled,
	Selected,
	EUISelectableSelectionState_MAX
}

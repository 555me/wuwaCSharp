using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.ELGUINavigationDirection")]
public enum ELGUINavigationDirection : byte
{
	None,
	Left,
	Right,
	Up,
	Down,
	Next,
	Prev,
	ELGUINavigationDirection_MAX
}

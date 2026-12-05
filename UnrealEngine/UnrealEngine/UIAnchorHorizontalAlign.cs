using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UIAnchorHorizontalAlign")]
public enum UIAnchorHorizontalAlign : byte
{
	None,
	Left,
	Center,
	Right,
	Stretch,
	UIAnchorHorizontalAlign_MAX
}

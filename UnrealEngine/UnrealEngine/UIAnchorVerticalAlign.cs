using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UIAnchorVerticalAlign")]
public enum UIAnchorVerticalAlign : byte
{
	None,
	Top,
	Middle,
	Bottom,
	Stretch,
	UIAnchorVerticalAlign_MAX
}

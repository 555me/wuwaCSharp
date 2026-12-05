using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UITextOverflowType")]
public enum UITextOverflowType : byte
{
	HorizontalOverflow,
	VerticalOverflow,
	ClampContent,
	HorizontalMinMax,
	MaxHeightWidth,
	BestFitClamp,
	UITextOverflowType_MAX
}

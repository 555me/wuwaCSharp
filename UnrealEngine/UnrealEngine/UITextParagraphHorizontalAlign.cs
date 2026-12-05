using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UITextParagraphHorizontalAlign")]
public enum UITextParagraphHorizontalAlign : byte
{
	Left,
	Center,
	Right,
	UITextParagraphHorizontalAlign_MAX
}

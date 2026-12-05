using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UINavigationWrapMode")]
public enum UINavigationWrapMode : byte
{
	None,
	Wrap,
	Next,
	UINavigationWrapMode_MAX
}

using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EUISelectableNavigationMode")]
public enum EUISelectableNavigationMode : byte
{
	None,
	Auto,
	Explicit,
	EUISelectableNavigationMode_MAX
}

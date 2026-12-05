using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EToggleStateSwitch")]
public enum EToggleStateSwitch : byte
{
	None,
	CheckedToUnChecked,
	UnCheckedToChecked,
	AnyToUnDetermined,
	UnDeterminedToChecked,
	UnDeterminedToUnChecked,
	EToggleStateSwitch_MAX
}

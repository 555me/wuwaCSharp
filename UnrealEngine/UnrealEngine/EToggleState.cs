using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EToggleState")]
public enum EToggleState : byte
{
	ETT_UnChecked,
	ETT_Checked,
	ETT_UnDetermined,
	ETT_MAX
}

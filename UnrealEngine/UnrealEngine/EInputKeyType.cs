using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EInputKeyType")]
public enum EInputKeyType : byte
{
	None,
	KeyboardOrMouse,
	Gamepad,
	Touch,
	EInputKeyType_MAX
}

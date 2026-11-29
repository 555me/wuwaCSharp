using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.ELGUIPointerInputType")]
public enum ELGUIPointerInputType : byte
{
	Pointer,
	Navigation,
	None,
	ELGUIPointerInputType_MAX
}

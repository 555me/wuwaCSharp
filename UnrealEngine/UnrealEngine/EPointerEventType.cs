using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EPointerEventType")]
public enum EPointerEventType : byte
{
	Click,
	Enter,
	Exit,
	Down,
	Up,
	BeginDrag,
	Drag,
	EndDrag,
	Scroll,
	DragEnter_DEPRECATED,
	DragExit_DEPRECATED,
	DragDrop,
	Select,
	Deselect,
	Navigate,
	Simulation,
	EPointerEventType_MAX
}

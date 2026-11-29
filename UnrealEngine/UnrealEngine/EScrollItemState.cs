using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EScrollItemState")]
public enum EScrollItemState : byte
{
	DeActive,
	Updating,
	Completed,
	EScrollItemState_MAX
}

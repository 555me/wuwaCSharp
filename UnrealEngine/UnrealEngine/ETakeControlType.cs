using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/SMSystem.ETakeControlType")]
public enum ETakeControlType
{
	TakeControl_Default,
	TakeControl_ReEnter,
	TakeControl_MAX
}

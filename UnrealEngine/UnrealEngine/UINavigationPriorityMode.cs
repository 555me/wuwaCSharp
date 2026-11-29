using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UINavigationPriorityMode")]
public enum UINavigationPriorityMode : byte
{
	Distance,
	Direction,
	DistanceDirection,
	DirectionAngle,
	DistanceOnlySameScroll,
	UINavigationPriorityMode_MAX
}

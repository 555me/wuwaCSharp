using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EMoveSlideType")]
public enum EMoveSlideType : byte
{
	Free,
	Planar,
	RemovePositive,
	NoSlide,
	EMoveSlideType_MAX
}

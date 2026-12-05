using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.KuroHumanIKMode")]
public enum KuroHumanIKMode : byte
{
	None,
	GroundMode,
	ClimbMode,
	SlideMode,
	RideMode,
	KuroHumanIKMode_MAX
}

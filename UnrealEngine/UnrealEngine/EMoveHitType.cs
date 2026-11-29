using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.EMoveHitType")]
public enum EMoveHitType : byte
{
	None,
	Wall,
	Floor,
	EMoveHitType_MAX
}

using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.SightLockMode")]
public enum SightLockMode : byte
{
	None,
	SightBoneFirst,
	Ratio,
	Shooting,
	SightLockMode_MAX
}

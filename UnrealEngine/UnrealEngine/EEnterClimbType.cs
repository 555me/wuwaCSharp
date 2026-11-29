using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.EEnterClimbType")]
public enum EEnterClimbType : byte
{
	Air,
	Water,
	Ground,
	Down,
	Skill,
	EEnterClimbType_MAX
}

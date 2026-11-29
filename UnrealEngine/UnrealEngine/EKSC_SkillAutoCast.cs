using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_SkillAutoCast")]
public enum EKSC_SkillAutoCast : byte
{
	Default,
	AutoCast,
	ManualCast,
	EKSC_MAX
}

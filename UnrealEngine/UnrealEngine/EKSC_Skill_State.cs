using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_Skill_State")]
public enum EKSC_Skill_State : byte
{
	Ready,
	BeginSkill,
	PreCast,
	BeginCast,
	EndCast,
	EndSkill,
	CoolDown,
	EKSC_Skill_MAX
}

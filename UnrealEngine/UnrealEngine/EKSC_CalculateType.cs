using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_CalculateType")]
public enum EKSC_CalculateType : byte
{
	Hurt,
	Heal,
	PercentageHurt,
	MotorFightHurt,
	MotorCollisionHurt,
	MotorFightHeal,
	HurtMultiRelated,
	Shield,
	HealMultiRelated,
	EKSC_MAX
}

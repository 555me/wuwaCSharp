using UnrealEngine;

public interface IBulletDamageParam
{
	long DamageDataId { get; set; }

	long? BulletId { get; set; }

	Entity Attacker { get; set; }

	Entity DirectTarget { get; set; }

	int SkillLevel { get; set; }

	FVectorDouble HitPosition { get; set; }

	float ExtraRate { get; set; }

	bool IsAddEnergy { get; set; }

	bool IsCounterAttack { get; set; }

	bool ForceCritical { get; set; }

	bool IsBlocked { get; set; }

	int PartId { get; set; }

	long? CounterSkillMessageId { get; set; }

	long? CounterSkillId { get; set; }

	ECounterAttackType? CounterType { get; set; }
}

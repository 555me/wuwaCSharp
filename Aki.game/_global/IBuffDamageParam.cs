using UnrealEngine;

public interface IBuffDamageParam
{
	long? BuffId { get; set; }

	long? BulletId { get; set; }

	long DamageDataId { get; set; }

	Entity Attacker { get; set; }

	int SkillLevel { get; set; }

	FVectorDouble HitPosition { get; set; }
}

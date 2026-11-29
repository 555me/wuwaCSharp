using System.Runtime.CompilerServices;
using UnrealEngine;

public class BulletDamageParams : IBulletDamageParam
{
	public long DamageDataId { get; set; }

	public long? BulletId { get; set; }

	public Entity Attacker { get; set; }

	public Entity DirectTarget { get; set; }

	public int SkillLevel { get; set; }

	public FVectorDouble HitPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float ExtraRate { get; set; }

	public bool IsAddEnergy { get; set; }

	public bool IsCounterAttack { get; set; }

	public bool ForceCritical { get; set; }

	public bool IsBlocked { get; set; }

	public int PartId { get; set; }

	public long? CounterSkillMessageId { get; set; }

	public long? CounterSkillId { get; set; }

	public ECounterAttackType? CounterType { get; set; }
}

using System.Runtime.CompilerServices;
using UnrealEngine;

public class BuffDamageParam : IBuffDamageParam
{
	public long? BuffId { get; set; }

	public long? BulletId { get; set; }

	public long DamageDataId { get; set; }

	public Entity Attacker { get; set; }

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

	public BuffDamageParam()
	{
	}

	public BuffDamageParam(IBuffDamageParam source)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		BuffId = source.BuffId;
		BulletId = source.BulletId;
		DamageDataId = source.DamageDataId;
		Attacker = source.Attacker;
		SkillLevel = source.SkillLevel;
		HitPosition = source.HitPosition;
	}

	public BuffDamageParam(IBuffDamageParam source, FVectorDouble hitPosition)
		: this(source)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		HitPosition = hitPosition;
	}
}

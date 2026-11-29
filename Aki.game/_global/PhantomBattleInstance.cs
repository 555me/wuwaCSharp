using System;
using System.Collections.Generic;
using Aki.Config;

public class PhantomBattleInstance
{
	private int Id;

	private Nullable Item;

	private List<PhantomSkill>? Skill;

	public int PhantomId
	{
		get
		{
			return Id;
		}
		set
		{
			Id = value;
		}
	}

	public Nullable PhantomItem
	{
		get
		{
			return Item;
		}
		set
		{
			Item = value;
		}
	}

	public List<PhantomSkill>? PhantomSkill
	{
		get
		{
			return Skill;
		}
		set
		{
			Skill = value;
		}
	}

	public PhantomBattleInstance(PhantomItem data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		PhantomId = data.MonsterId;
		PhantomItem = data;
		PhantomSkill = new List<PhantomSkill>(PhantomBattleConfig.Instance.GetPhantomSkillList(data.SkillId));
	}

	public int? GetPhantomSkillId()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		PhantomSkill val = Skill[0];
		return val.Id;
	}

	public Nullable GetPhantomSkillInfoByLevel()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomSkill.Count <= 0)
		{
			return null;
		}
		return PhantomSkill[0];
	}

	public float[] GetModelZoom()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = PhantomItem.Value;
		return value.Zoom();
	}

	public float[] GetModelLocation()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = PhantomItem.Value;
		return value.Location();
	}

	public float[] GetModelRotator()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = PhantomItem.Value;
		return value.Rotator();
	}

	public string GetStandAnim()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = PhantomItem.Value;
		return value.StandAnim;
	}
}

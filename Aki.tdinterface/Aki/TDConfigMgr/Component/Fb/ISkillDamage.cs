using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISkillDamage
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISkillDamage Instance;

	public virtual int DefaultValue => Instance.DefaultValue;

	public virtual int? NormalAttack
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.NormalAttack;
		}
	}

	public virtual int? AccumulatorAttack
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.AccumulatorAttack;
		}
	}

	public virtual int? SuperSkill
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.SuperSkill;
		}
	}

	public virtual int? QteAttack
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.QteAttack;
		}
	}

	public virtual int? NormalSkill
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.NormalSkill;
		}
	}

	public virtual int? FightVersion
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.FightVersion;
		}
	}

	public virtual int? ExploreVersion
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.ExploreVersion;
		}
	}

	public virtual int? GearOrEnvironment
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.GearOrEnvironment;
		}
	}

	public virtual int? DamageOverTime
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.DamageOverTime;
		}
	}

	public static ISkillDamage Create(Aki.UniverseEditor.Interface.Fbs.Component.ISkillDamage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISkillDamage
		{
			Instance = instance.Value
		};
	}
}

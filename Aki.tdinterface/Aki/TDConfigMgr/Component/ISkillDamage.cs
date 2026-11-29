using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISkillDamage
{
	protected Aki.TDConfigMgr.Component.Fb.ISkillDamage? FbInstance;

	protected ISkillDamage_SetValue? PocoInterface;

	public virtual int DefaultValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultValue;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DefaultValue;
		}
		set
		{
			GetOrCreatePoco().DefaultValue = value;
		}
	}

	public virtual int? NormalAttack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NormalAttack;
			}
			return PocoInterface?.NormalAttack;
		}
		set
		{
			GetOrCreatePoco().NormalAttack = value;
		}
	}

	public virtual int? AccumulatorAttack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AccumulatorAttack;
			}
			return PocoInterface?.AccumulatorAttack;
		}
		set
		{
			GetOrCreatePoco().AccumulatorAttack = value;
		}
	}

	public virtual int? SuperSkill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SuperSkill;
			}
			return PocoInterface?.SuperSkill;
		}
		set
		{
			GetOrCreatePoco().SuperSkill = value;
		}
	}

	public virtual int? QteAttack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QteAttack;
			}
			return PocoInterface?.QteAttack;
		}
		set
		{
			GetOrCreatePoco().QteAttack = value;
		}
	}

	public virtual int? NormalSkill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NormalSkill;
			}
			return PocoInterface?.NormalSkill;
		}
		set
		{
			GetOrCreatePoco().NormalSkill = value;
		}
	}

	public virtual int? FightVersion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FightVersion;
			}
			return PocoInterface?.FightVersion;
		}
		set
		{
			GetOrCreatePoco().FightVersion = value;
		}
	}

	public virtual int? ExploreVersion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExploreVersion;
			}
			return PocoInterface?.ExploreVersion;
		}
		set
		{
			GetOrCreatePoco().ExploreVersion = value;
		}
	}

	public virtual int? GearOrEnvironment
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GearOrEnvironment;
			}
			return PocoInterface?.GearOrEnvironment;
		}
		set
		{
			GetOrCreatePoco().GearOrEnvironment = value;
		}
	}

	public virtual int? DamageOverTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DamageOverTime;
			}
			return PocoInterface?.DamageOverTime;
		}
		set
		{
			GetOrCreatePoco().DamageOverTime = value;
		}
	}

	private ISkillDamage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISkillDamage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISkillDamage_SetValue());
	}

	public static ISkillDamage Create(Aki.TDConfigMgr.Component.Fb.ISkillDamage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISkillDamage
		{
			FbInstance = instance
		};
	}

	public static ISkillDamage CreateFromSetValue(ISkillDamage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISkillDamage
		{
			PocoInterface = value
		};
	}

	public ISkillDamage_SetValue ToSetValue()
	{
		return new ISkillDamage_SetValue
		{
			DefaultValue = DefaultValue,
			NormalAttack = NormalAttack,
			AccumulatorAttack = AccumulatorAttack,
			SuperSkill = SuperSkill,
			QteAttack = QteAttack,
			NormalSkill = NormalSkill,
			FightVersion = FightVersion,
			ExploreVersion = ExploreVersion,
			GearOrEnvironment = GearOrEnvironment,
			DamageOverTime = DamageOverTime
		};
	}
}

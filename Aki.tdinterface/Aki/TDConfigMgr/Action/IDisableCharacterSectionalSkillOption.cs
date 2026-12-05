using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableCharacterSectionalSkillOptionConverter))]
public class IDisableCharacterSectionalSkillOption
{
	protected Aki.TDConfigMgr.Action.Fb.IDisableCharacterSectionalSkillOption? FbInstance;

	protected IDisableCharacterSectionalSkillOption_SetValue? PocoInterface;

	public virtual bool? DisableJump
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableJump;
			}
			return PocoInterface?.DisableJump;
		}
		set
		{
			GetOrCreatePoco().DisableJump = value;
		}
	}

	public virtual bool? DisableShowClimb
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableShowClimb;
			}
			return PocoInterface?.DisableShowClimb;
		}
		set
		{
			GetOrCreatePoco().DisableShowClimb = value;
		}
	}

	public virtual bool? DisableAttack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableAttack;
			}
			return PocoInterface?.DisableAttack;
		}
		set
		{
			GetOrCreatePoco().DisableAttack = value;
		}
	}

	public virtual bool? DisableDodge
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableDodge;
			}
			return PocoInterface?.DisableDodge;
		}
		set
		{
			GetOrCreatePoco().DisableDodge = value;
		}
	}

	public virtual bool? DisableSkill1
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSkill1;
			}
			return PocoInterface?.DisableSkill1;
		}
		set
		{
			GetOrCreatePoco().DisableSkill1 = value;
		}
	}

	public virtual bool? DisableUltimateSkill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableUltimateSkill;
			}
			return PocoInterface?.DisableUltimateSkill;
		}
		set
		{
			GetOrCreatePoco().DisableUltimateSkill = value;
		}
	}

	public virtual bool? DisableExploreInput
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableExploreInput;
			}
			return PocoInterface?.DisableExploreInput;
		}
		set
		{
			GetOrCreatePoco().DisableExploreInput = value;
		}
	}

	public virtual bool? DisableSwitchRole1
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSwitchRole1;
			}
			return PocoInterface?.DisableSwitchRole1;
		}
		set
		{
			GetOrCreatePoco().DisableSwitchRole1 = value;
		}
	}

	public virtual bool? DisableSwitchRole2
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSwitchRole2;
			}
			return PocoInterface?.DisableSwitchRole2;
		}
		set
		{
			GetOrCreatePoco().DisableSwitchRole2 = value;
		}
	}

	public virtual bool? DisableSwitchRole3
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSwitchRole3;
			}
			return PocoInterface?.DisableSwitchRole3;
		}
		set
		{
			GetOrCreatePoco().DisableSwitchRole3 = value;
		}
	}

	public virtual bool? DisableLock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableLock;
			}
			return PocoInterface?.DisableLock;
		}
		set
		{
			GetOrCreatePoco().DisableLock = value;
		}
	}

	public virtual bool? DisableAim
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableAim;
			}
			return PocoInterface?.DisableAim;
		}
		set
		{
			GetOrCreatePoco().DisableAim = value;
		}
	}

	private IDisableCharacterSectionalSkillOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableCharacterSectionalSkillOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableCharacterSectionalSkillOption_SetValue());
	}

	public static IDisableCharacterSectionalSkillOption Create(Aki.TDConfigMgr.Action.Fb.IDisableCharacterSectionalSkillOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableCharacterSectionalSkillOption
		{
			FbInstance = instance
		};
	}

	public static IDisableCharacterSectionalSkillOption CreateFromSetValue(IDisableCharacterSectionalSkillOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableCharacterSectionalSkillOption
		{
			PocoInterface = value
		};
	}

	public IDisableCharacterSectionalSkillOption_SetValue ToSetValue()
	{
		return new IDisableCharacterSectionalSkillOption_SetValue
		{
			DisableJump = DisableJump,
			DisableShowClimb = DisableShowClimb,
			DisableAttack = DisableAttack,
			DisableDodge = DisableDodge,
			DisableSkill1 = DisableSkill1,
			DisableUltimateSkill = DisableUltimateSkill,
			DisableExploreInput = DisableExploreInput,
			DisableSwitchRole1 = DisableSwitchRole1,
			DisableSwitchRole2 = DisableSwitchRole2,
			DisableSwitchRole3 = DisableSwitchRole3,
			DisableLock = DisableLock,
			DisableAim = DisableAim
		};
	}
}

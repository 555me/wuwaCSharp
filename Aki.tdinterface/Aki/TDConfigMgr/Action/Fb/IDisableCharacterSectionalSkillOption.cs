using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableCharacterSectionalSkillOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableCharacterSectionalSkillOption Instance;

	public virtual bool? DisableJump
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DisableJump;
		}
	}

	public virtual bool? DisableShowClimb
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DisableShowClimb;
		}
	}

	public virtual bool? DisableAttack
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.DisableAttack;
		}
	}

	public virtual bool? DisableDodge
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.DisableDodge;
		}
	}

	public virtual bool? DisableSkill1
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.DisableSkill1;
		}
	}

	public virtual bool? DisableUltimateSkill
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.DisableUltimateSkill;
		}
	}

	public virtual bool? DisableExploreInput
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.DisableExploreInput;
		}
	}

	public virtual bool? DisableSwitchRole1
	{
		get
		{
			if ((Instance.NullMask & 0x80) == 0)
			{
				return null;
			}
			return Instance.DisableSwitchRole1;
		}
	}

	public virtual bool? DisableSwitchRole2
	{
		get
		{
			if ((Instance.NullMask & 0x100) == 0)
			{
				return null;
			}
			return Instance.DisableSwitchRole2;
		}
	}

	public virtual bool? DisableSwitchRole3
	{
		get
		{
			if ((Instance.NullMask & 0x200) == 0)
			{
				return null;
			}
			return Instance.DisableSwitchRole3;
		}
	}

	public virtual bool? DisableLock
	{
		get
		{
			if ((Instance.NullMask & 0x400) == 0)
			{
				return null;
			}
			return Instance.DisableLock;
		}
	}

	public virtual bool? DisableAim
	{
		get
		{
			if ((Instance.NullMask & 0x800) == 0)
			{
				return null;
			}
			return Instance.DisableAim;
		}
	}

	public static IDisableCharacterSectionalSkillOption Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableCharacterSectionalSkillOption? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableCharacterSectionalSkillOption
		{
			Instance = instance.Value
		};
	}
}

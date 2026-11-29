using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableBattleSkillOptions
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableBattleSkillOptions Instance;

	private IDisableCharacterSectionalSkillOption? _IsDisableCharacterSectionalSkillCache;

	private bool _IsDisableCharacterSectionalSkillInited;

	public virtual bool? IsDisablePhantomSkill
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsDisablePhantomSkill;
		}
	}

	public virtual bool? IsDisableCharacterSkill
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsDisableCharacterSkill;
		}
	}

	public virtual IDisableCharacterSectionalSkillOption? IsDisableCharacterSectionalSkill
	{
		get
		{
			if (_IsDisableCharacterSectionalSkillInited)
			{
				return _IsDisableCharacterSectionalSkillCache;
			}
			_IsDisableCharacterSectionalSkillInited = true;
			_IsDisableCharacterSectionalSkillCache = IDisableCharacterSectionalSkillOption.Create(Instance.IsDisableCharacterSectionalSkill);
			return _IsDisableCharacterSectionalSkillCache;
		}
	}

	public static IDisableBattleSkillOptions Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableBattleSkillOptions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableBattleSkillOptions
		{
			Instance = instance.Value
		};
	}
}

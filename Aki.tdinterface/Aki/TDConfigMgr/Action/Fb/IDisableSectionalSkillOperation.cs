using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDisableSectionalSkillOperation : ISkillOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDisableSectionalSkillOperation Instance;

	private IDisableExploreSkill? _DisableExploreSkillCache;

	private bool _DisableExploreSkillInited;

	private IDisableBattleSkillOptions? _DisableBattleSkillCache;

	private bool _DisableBattleSkillInited;

	public override ESkillOperationType Type => (ESkillOperationType)Instance.Type;

	public virtual EDisplayModeInSkillOp? DisplayMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EDisplayModeInSkillOp)Instance.DisplayMode;
		}
	}

	public virtual IDisableExploreSkill? DisableExploreSkill
	{
		get
		{
			if (_DisableExploreSkillInited)
			{
				return _DisableExploreSkillCache;
			}
			_DisableExploreSkillInited = true;
			_DisableExploreSkillCache = IDisableExploreSkill.Create(Instance.DisableExploreSkill);
			return _DisableExploreSkillCache;
		}
	}

	public virtual bool? DisableSkillWheel
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DisableSkillWheel;
		}
	}

	public virtual IDisableBattleSkillOptions? DisableBattleSkill
	{
		get
		{
			if (_DisableBattleSkillInited)
			{
				return _DisableBattleSkillCache;
			}
			_DisableBattleSkillInited = true;
			_DisableBattleSkillCache = IDisableBattleSkillOptions.Create(Instance.DisableBattleSkill);
			return _DisableBattleSkillCache;
		}
	}

	public virtual bool? DisableSwitchRole
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.DisableSwitchRole;
		}
	}

	public virtual ETeamDisplayModeInSkillOp? TeamDisplayMode
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return (ETeamDisplayModeInSkillOp)Instance.TeamDisplayMode;
		}
	}

	public static IDisableSectionalSkillOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IDisableSectionalSkillOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDisableSectionalSkillOperation
		{
			Instance = instance.Value
		};
	}
}

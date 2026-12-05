using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableSectionalSkillOperationConverter))]
public class IDisableSectionalSkillOperation : ISkillOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableSectionalSkillOperation? FbInstance;

	protected new IDisableSectionalSkillOperation_SetValue? PocoInterface;

	private IDisableExploreSkill _DisableExploreSkillCache;

	private bool _DisableExploreSkillInited;

	private IDisableBattleSkillOptions _DisableBattleSkillCache;

	private bool _DisableBattleSkillInited;

	public override ESkillOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESkillOperationType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EDisplayModeInSkillOp? DisplayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayMode;
			}
			return PocoInterface?.DisplayMode;
		}
		set
		{
			GetOrCreatePoco().DisplayMode = value;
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
			if (FbInstance != null)
			{
				_DisableExploreSkillCache = IDisableExploreSkill.Create(FbInstance.DisableExploreSkill);
			}
			else
			{
				_DisableExploreSkillCache = PocoInterface?.DisableExploreSkill;
			}
			return _DisableExploreSkillCache;
		}
		set
		{
			GetOrCreatePoco().DisableExploreSkill = value;
			_DisableExploreSkillInited = false;
		}
	}

	public virtual bool? DisableSkillWheel
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSkillWheel;
			}
			return PocoInterface?.DisableSkillWheel;
		}
		set
		{
			GetOrCreatePoco().DisableSkillWheel = value;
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
			if (FbInstance != null)
			{
				_DisableBattleSkillCache = IDisableBattleSkillOptions.Create(FbInstance.DisableBattleSkill);
			}
			else
			{
				_DisableBattleSkillCache = PocoInterface?.DisableBattleSkill;
			}
			return _DisableBattleSkillCache;
		}
		set
		{
			GetOrCreatePoco().DisableBattleSkill = value;
			_DisableBattleSkillInited = false;
		}
	}

	public virtual bool? DisableSwitchRole
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSwitchRole;
			}
			return PocoInterface?.DisableSwitchRole;
		}
		set
		{
			GetOrCreatePoco().DisableSwitchRole = value;
		}
	}

	public virtual ETeamDisplayModeInSkillOp? TeamDisplayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeamDisplayMode;
			}
			return PocoInterface?.TeamDisplayMode;
		}
		set
		{
			GetOrCreatePoco().TeamDisplayMode = value;
		}
	}

	private IDisableSectionalSkillOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableSectionalSkillOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableSectionalSkillOperation_SetValue());
	}

	public static IDisableSectionalSkillOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableSectionalSkillOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableSectionalSkillOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableSectionalSkillOperation CreateFromSetValue(IDisableSectionalSkillOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableSectionalSkillOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableSectionalSkillOperation_SetValue ToSetValue()
	{
		return new IDisableSectionalSkillOperation_SetValue
		{
			Type = Type,
			DisplayMode = DisplayMode,
			DisableExploreSkill = DisableExploreSkill,
			DisableSkillWheel = DisableSkillWheel,
			DisableBattleSkill = DisableBattleSkill,
			DisableSwitchRole = DisableSwitchRole,
			TeamDisplayMode = TeamDisplayMode
		};
	}
}

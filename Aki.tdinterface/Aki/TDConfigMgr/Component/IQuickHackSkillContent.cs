using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IQuickHackSkillContent
{
	protected Aki.TDConfigMgr.Component.Fb.IQuickHackSkillContent? FbInstance;

	protected IQuickHackSkillContent_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	private IQuickHackSkillContent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuickHackSkillContent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuickHackSkillContent_SetValue());
	}

	public static IQuickHackSkillContent Create(Aki.TDConfigMgr.Component.Fb.IQuickHackSkillContent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuickHackSkillContent
		{
			FbInstance = instance
		};
	}

	public static IQuickHackSkillContent CreateFromSetValue(IQuickHackSkillContent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuickHackSkillContent
		{
			PocoInterface = value
		};
	}

	public IQuickHackSkillContent_SetValue ToSetValue()
	{
		return new IQuickHackSkillContent_SetValue
		{
			EntityState = EntityState,
			Actions = Actions
		};
	}
}

using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggerActions
{
	protected Aki.TDConfigMgr.Action.Fb.ITriggerActions? FbInstance;

	protected ITriggerActions_SetValue? PocoInterface;

	private List<ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual List<ActionInfo> Actions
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
					_ActionsCache = new List<ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(ActionInfo.Create(actions[i]));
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

	private ITriggerActions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggerActions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggerActions_SetValue());
	}

	public static ITriggerActions Create(Aki.TDConfigMgr.Action.Fb.ITriggerActions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggerActions
		{
			FbInstance = instance
		};
	}

	public static ITriggerActions CreateFromSetValue(ITriggerActions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggerActions
		{
			PocoInterface = value
		};
	}

	public ITriggerActions_SetValue ToSetValue()
	{
		return new ITriggerActions_SetValue
		{
			Actions = Actions
		};
	}
}

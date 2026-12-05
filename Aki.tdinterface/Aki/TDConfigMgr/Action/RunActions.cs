using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RunActions : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RunActions? FbInstance;

	protected RunActions_SetValue? PocoInterface;

	private List<ActionInfo> _ActionListCache;

	private bool _ActionListInited;

	public virtual List<ActionInfo> ActionList
	{
		get
		{
			if (_ActionListInited)
			{
				return _ActionListCache;
			}
			_ActionListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actionList = FbInstance.ActionList;
				if (actionList != null)
				{
					_ActionListCache = new List<ActionInfo>(actionList.Count);
					for (int i = 0; i < actionList.Count; i++)
					{
						_ActionListCache.Add(ActionInfo.Create(actionList[i]));
					}
				}
			}
			else
			{
				_ActionListCache = PocoInterface?.ActionList;
			}
			return _ActionListCache;
		}
		set
		{
			GetOrCreatePoco().ActionList = value;
			_ActionListInited = false;
		}
	}

	private RunActions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RunActions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RunActions_SetValue());
	}

	public static RunActions Create(Aki.TDConfigMgr.Action.Fb.RunActions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RunActions
		{
			FbInstance = instance
		};
	}

	public static RunActions CreateFromSetValue(RunActions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RunActions
		{
			PocoInterface = value
		};
	}

	public RunActions_SetValue ToSetValue()
	{
		return new RunActions_SetValue
		{
			ActionList = ActionList
		};
	}
}

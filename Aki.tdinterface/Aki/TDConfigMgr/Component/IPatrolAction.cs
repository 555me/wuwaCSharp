using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrolAction
{
	protected Aki.TDConfigMgr.Component.Fb.IPatrolAction? FbInstance;

	protected IPatrolAction_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public virtual int Point
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Point;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Point;
		}
		set
		{
			GetOrCreatePoco().Point = value;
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

	private IPatrolAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrolAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrolAction_SetValue());
	}

	public static IPatrolAction Create(Aki.TDConfigMgr.Component.Fb.IPatrolAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrolAction
		{
			FbInstance = instance
		};
	}

	public static IPatrolAction CreateFromSetValue(IPatrolAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrolAction
		{
			PocoInterface = value
		};
	}

	public IPatrolAction_SetValue ToSetValue()
	{
		return new IPatrolAction_SetValue
		{
			Point = Point,
			Actions = Actions
		};
	}
}

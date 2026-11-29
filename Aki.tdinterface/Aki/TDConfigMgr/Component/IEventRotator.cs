using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEventRotator
{
	protected Aki.TDConfigMgr.Component.Fb.IEventRotator? FbInstance;

	protected IEventRotator_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _StartActionsCache;

	private bool _StartActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _EndActionsCache;

	private bool _EndActionsInited;

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> StartActions
	{
		get
		{
			if (_StartActionsInited)
			{
				return _StartActionsCache;
			}
			_StartActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> startActions = FbInstance.StartActions;
				if (startActions != null)
				{
					_StartActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(startActions.Count);
					for (int i = 0; i < startActions.Count; i++)
					{
						_StartActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(startActions[i]));
					}
				}
			}
			else
			{
				_StartActionsCache = PocoInterface?.StartActions;
			}
			return _StartActionsCache;
		}
		set
		{
			GetOrCreatePoco().StartActions = value;
			_StartActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> EndActions
	{
		get
		{
			if (_EndActionsInited)
			{
				return _EndActionsCache;
			}
			_EndActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> endActions = FbInstance.EndActions;
				if (endActions != null)
				{
					_EndActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(endActions.Count);
					for (int i = 0; i < endActions.Count; i++)
					{
						_EndActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(endActions[i]));
					}
				}
			}
			else
			{
				_EndActionsCache = PocoInterface?.EndActions;
			}
			return _EndActionsCache;
		}
		set
		{
			GetOrCreatePoco().EndActions = value;
			_EndActionsInited = false;
		}
	}

	private IEventRotator_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEventRotator 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEventRotator_SetValue());
	}

	public static IEventRotator Create(Aki.TDConfigMgr.Component.Fb.IEventRotator? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEventRotator
		{
			FbInstance = instance
		};
	}

	public static IEventRotator CreateFromSetValue(IEventRotator_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEventRotator
		{
			PocoInterface = value
		};
	}

	public IEventRotator_SetValue ToSetValue()
	{
		return new IEventRotator_SetValue
		{
			StartActions = StartActions,
			EndActions = EndActions
		};
	}
}

using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IQteCallback
{
	protected Aki.TDConfigMgr.Component.Fb.IQteCallback? FbInstance;

	protected IQteCallback_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionsCache;

	private bool _ActionsInited;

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

	public virtual string? SendSelfEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SendSelfEvent;
			}
			return PocoInterface?.SendSelfEvent;
		}
		set
		{
			GetOrCreatePoco().SendSelfEvent = value;
		}
	}

	private IQteCallback_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQteCallback 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQteCallback_SetValue());
	}

	public static IQteCallback Create(Aki.TDConfigMgr.Component.Fb.IQteCallback? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQteCallback
		{
			FbInstance = instance
		};
	}

	public static IQteCallback CreateFromSetValue(IQteCallback_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQteCallback
		{
			PocoInterface = value
		};
	}

	public IQteCallback_SetValue ToSetValue()
	{
		return new IQteCallback_SetValue
		{
			Actions = Actions,
			SendSelfEvent = SendSelfEvent
		};
	}
}

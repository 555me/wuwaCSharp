using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoInteractStateAction
{
	protected Aki.TDConfigMgr.Component.Fb.IWuWaGoInteractStateAction? FbInstance;

	protected IWuWaGoInteractStateAction_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionListCache;

	private bool _ActionListInited;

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

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> ActionList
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
					_ActionListCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actionList.Count);
					for (int i = 0; i < actionList.Count; i++)
					{
						_ActionListCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actionList[i]));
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

	private IWuWaGoInteractStateAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoInteractStateAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoInteractStateAction_SetValue());
	}

	public static IWuWaGoInteractStateAction Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoInteractStateAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoInteractStateAction
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoInteractStateAction CreateFromSetValue(IWuWaGoInteractStateAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoInteractStateAction
		{
			PocoInterface = value
		};
	}

	public IWuWaGoInteractStateAction_SetValue ToSetValue()
	{
		return new IWuWaGoInteractStateAction_SetValue
		{
			EntityState = EntityState,
			ActionList = ActionList
		};
	}
}

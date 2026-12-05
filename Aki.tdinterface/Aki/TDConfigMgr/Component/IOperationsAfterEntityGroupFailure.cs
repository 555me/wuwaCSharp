using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOperationsAfterEntityGroupFailure
{
	protected Aki.TDConfigMgr.Component.Fb.IOperationsAfterEntityGroupFailure? FbInstance;

	protected IOperationsAfterEntityGroupFailure_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public virtual bool? IsResetState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetState;
			}
			return PocoInterface?.IsResetState;
		}
		set
		{
			GetOrCreatePoco().IsResetState = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? Actions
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

	private IOperationsAfterEntityGroupFailure_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOperationsAfterEntityGroupFailure 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOperationsAfterEntityGroupFailure_SetValue());
	}

	public static IOperationsAfterEntityGroupFailure Create(Aki.TDConfigMgr.Component.Fb.IOperationsAfterEntityGroupFailure? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOperationsAfterEntityGroupFailure
		{
			FbInstance = instance
		};
	}

	public static IOperationsAfterEntityGroupFailure CreateFromSetValue(IOperationsAfterEntityGroupFailure_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOperationsAfterEntityGroupFailure
		{
			PocoInterface = value
		};
	}

	public IOperationsAfterEntityGroupFailure_SetValue ToSetValue()
	{
		return new IOperationsAfterEntityGroupFailure_SetValue
		{
			IsResetState = IsResetState,
			Actions = Actions
		};
	}
}

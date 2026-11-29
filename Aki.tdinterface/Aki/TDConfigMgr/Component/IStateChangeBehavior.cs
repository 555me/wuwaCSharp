using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStateChangeBehavior
{
	protected Aki.TDConfigMgr.Component.Fb.IStateChangeBehavior? FbInstance;

	protected IStateChangeBehavior_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionCache;

	private bool _ActionInited;

	private IDelayChangeState _DelayChangeStateCache;

	private bool _DelayChangeStateInited;

	private List<IConditionAction>? _ConditionActionCache;

	private bool _ConditionActionInited;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? Action
	{
		get
		{
			if (_ActionInited)
			{
				return _ActionCache;
			}
			_ActionInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> action = FbInstance.Action;
				if (action != null)
				{
					_ActionCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(action.Count);
					for (int i = 0; i < action.Count; i++)
					{
						_ActionCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(action[i]));
					}
				}
			}
			else
			{
				_ActionCache = PocoInterface?.Action;
			}
			return _ActionCache;
		}
		set
		{
			GetOrCreatePoco().Action = value;
			_ActionInited = false;
		}
	}

	public virtual IDelayChangeState? DelayChangeState
	{
		get
		{
			if (_DelayChangeStateInited)
			{
				return _DelayChangeStateCache;
			}
			_DelayChangeStateInited = true;
			if (FbInstance != null)
			{
				_DelayChangeStateCache = IDelayChangeState.Create(FbInstance.DelayChangeState);
			}
			else
			{
				_DelayChangeStateCache = PocoInterface?.DelayChangeState;
			}
			return _DelayChangeStateCache;
		}
		set
		{
			GetOrCreatePoco().DelayChangeState = value;
			_DelayChangeStateInited = false;
		}
	}

	public virtual bool? PendingConditionAvailable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PendingConditionAvailable;
			}
			return PocoInterface?.PendingConditionAvailable;
		}
		set
		{
			GetOrCreatePoco().PendingConditionAvailable = value;
		}
	}

	public virtual List<IConditionAction>? ConditionAction
	{
		get
		{
			if (_ConditionActionInited)
			{
				return _ConditionActionCache;
			}
			_ConditionActionInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionAction> conditionAction = FbInstance.ConditionAction;
				if (conditionAction != null)
				{
					_ConditionActionCache = new List<IConditionAction>(conditionAction.Count);
					for (int i = 0; i < conditionAction.Count; i++)
					{
						_ConditionActionCache.Add(IConditionAction.Create(conditionAction[i]));
					}
				}
			}
			else
			{
				_ConditionActionCache = PocoInterface?.ConditionAction;
			}
			return _ConditionActionCache;
		}
		set
		{
			GetOrCreatePoco().ConditionAction = value;
			_ConditionActionInited = false;
		}
	}

	private IStateChangeBehavior_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStateChangeBehavior 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStateChangeBehavior_SetValue());
	}

	public static IStateChangeBehavior Create(Aki.TDConfigMgr.Component.Fb.IStateChangeBehavior? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStateChangeBehavior
		{
			FbInstance = instance
		};
	}

	public static IStateChangeBehavior CreateFromSetValue(IStateChangeBehavior_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStateChangeBehavior
		{
			PocoInterface = value
		};
	}

	public IStateChangeBehavior_SetValue ToSetValue()
	{
		return new IStateChangeBehavior_SetValue
		{
			State = State,
			Action = Action,
			DelayChangeState = DelayChangeState,
			PendingConditionAvailable = PendingConditionAvailable,
			ConditionAction = ConditionAction
		};
	}
}

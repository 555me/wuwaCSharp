using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CallByCondition : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CallByCondition? FbInstance;

	protected CallByCondition_SetValue? PocoInterface;

	private IConditions _ConditionsCache;

	private bool _ConditionsInited;

	private List<ActionInfo>? _TrueActionsCache;

	private bool _TrueActionsInited;

	private List<ActionInfo>? _FalseActionsCache;

	private bool _FalseActionsInited;

	public virtual IConditions Conditions
	{
		get
		{
			if (_ConditionsInited)
			{
				return _ConditionsCache;
			}
			_ConditionsInited = true;
			if (FbInstance != null)
			{
				_ConditionsCache = IConditions.Create(FbInstance.Conditions);
			}
			else
			{
				_ConditionsCache = PocoInterface?.Conditions;
			}
			return _ConditionsCache;
		}
		set
		{
			GetOrCreatePoco().Conditions = value;
			_ConditionsInited = false;
		}
	}

	public virtual List<ActionInfo>? TrueActions
	{
		get
		{
			if (_TrueActionsInited)
			{
				return _TrueActionsCache;
			}
			_TrueActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> trueActions = FbInstance.TrueActions;
				if (trueActions != null)
				{
					_TrueActionsCache = new List<ActionInfo>(trueActions.Count);
					for (int i = 0; i < trueActions.Count; i++)
					{
						_TrueActionsCache.Add(ActionInfo.Create(trueActions[i]));
					}
				}
			}
			else
			{
				_TrueActionsCache = PocoInterface?.TrueActions;
			}
			return _TrueActionsCache;
		}
		set
		{
			GetOrCreatePoco().TrueActions = value;
			_TrueActionsInited = false;
		}
	}

	public virtual List<ActionInfo>? FalseActions
	{
		get
		{
			if (_FalseActionsInited)
			{
				return _FalseActionsCache;
			}
			_FalseActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> falseActions = FbInstance.FalseActions;
				if (falseActions != null)
				{
					_FalseActionsCache = new List<ActionInfo>(falseActions.Count);
					for (int i = 0; i < falseActions.Count; i++)
					{
						_FalseActionsCache.Add(ActionInfo.Create(falseActions[i]));
					}
				}
			}
			else
			{
				_FalseActionsCache = PocoInterface?.FalseActions;
			}
			return _FalseActionsCache;
		}
		set
		{
			GetOrCreatePoco().FalseActions = value;
			_FalseActionsInited = false;
		}
	}

	private CallByCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CallByCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CallByCondition_SetValue());
	}

	public static CallByCondition Create(Aki.TDConfigMgr.Action.Fb.CallByCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CallByCondition
		{
			FbInstance = instance
		};
	}

	public static CallByCondition CreateFromSetValue(CallByCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CallByCondition
		{
			PocoInterface = value
		};
	}

	public CallByCondition_SetValue ToSetValue()
	{
		return new CallByCondition_SetValue
		{
			Conditions = Conditions,
			TrueActions = TrueActions,
			FalseActions = FalseActions
		};
	}
}

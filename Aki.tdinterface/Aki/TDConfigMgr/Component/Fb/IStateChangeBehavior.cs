using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateChangeBehavior
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateChangeBehavior Instance;

	private List<ActionInfo>? _ActionCache;

	private bool _ActionInited;

	private IDelayChangeState? _DelayChangeStateCache;

	private bool _DelayChangeStateInited;

	private List<IConditionAction>? _ConditionActionCache;

	private bool _ConditionActionInited;

	public virtual string State => Instance.State;

	public virtual List<ActionInfo>? Action
	{
		get
		{
			if (_ActionInited)
			{
				return _ActionCache;
			}
			_ActionInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int actionLength = Instance.ActionLength;
			_ActionCache = new List<ActionInfo>(actionLength);
			for (int i = 0; i < actionLength; i++)
			{
				_ActionCache.Add(ActionInfo.Create(Instance.Action(i)));
			}
			return _ActionCache;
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
			_DelayChangeStateCache = IDelayChangeState.Create(Instance.DelayChangeState);
			return _DelayChangeStateCache;
		}
	}

	public virtual bool? PendingConditionAvailable
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.PendingConditionAvailable;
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
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int conditionActionLength = Instance.ConditionActionLength;
			_ConditionActionCache = new List<IConditionAction>(conditionActionLength);
			for (int i = 0; i < conditionActionLength; i++)
			{
				_ConditionActionCache.Add(IConditionAction.Create(Instance.ConditionAction(i)));
			}
			return _ConditionActionCache;
		}
	}

	public static IStateChangeBehavior Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateChangeBehavior? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateChangeBehavior
		{
			Instance = instance.Value
		};
	}
}

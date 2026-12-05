using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CallByCondition : ActionParams
{
	private ICallByCondition Instance;

	private IConditions? _ConditionsCache;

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
			_ConditionsCache = IConditions.Create(Instance.Conditions);
			return _ConditionsCache;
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
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int trueActionsLength = Instance.TrueActionsLength;
			_TrueActionsCache = new List<ActionInfo>(trueActionsLength);
			for (int i = 0; i < trueActionsLength; i++)
			{
				_TrueActionsCache.Add(ActionInfo.Create(Instance.TrueActions(i)));
			}
			return _TrueActionsCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int falseActionsLength = Instance.FalseActionsLength;
			_FalseActionsCache = new List<ActionInfo>(falseActionsLength);
			for (int i = 0; i < falseActionsLength; i++)
			{
				_FalseActionsCache.Add(ActionInfo.Create(Instance.FalseActions(i)));
			}
			return _FalseActionsCache;
		}
	}

	public static CallByCondition Create(ICallByCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CallByCondition
		{
			Instance = instance.Value
		};
	}
}

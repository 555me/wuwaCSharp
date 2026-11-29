using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IConditions
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IConditions Instance;

	private List<ICondition> _ConditionsCache;

	private bool _ConditionsInited;

	public virtual string LogicOpType => Instance.LogicOpType;

	public virtual List<ICondition> Conditions
	{
		get
		{
			if (_ConditionsInited)
			{
				return _ConditionsCache;
			}
			_ConditionsInited = true;
			int conditionsLength = Instance.ConditionsLength;
			_ConditionsCache = new List<ICondition>(conditionsLength);
			for (int i = 0; i < conditionsLength; i++)
			{
				_ConditionsCache.Add(ICondition.Create(Instance.Conditions(i)));
			}
			return _ConditionsCache;
		}
	}

	public static IConditions Create(Aki.UniverseEditor.Interface.Fbs.Action.IConditions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConditions
		{
			Instance = instance.Value
		};
	}
}

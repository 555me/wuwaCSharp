using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestFailedConditionEntityState
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestFailedConditionEntityState Instance;

	private List<IEntityStateCondition> _ConditionsCache;

	private bool _ConditionsInited;

	public virtual List<IEntityStateCondition> Conditions
	{
		get
		{
			if (_ConditionsInited)
			{
				return _ConditionsCache;
			}
			_ConditionsInited = true;
			int conditionsLength = Instance.ConditionsLength;
			_ConditionsCache = new List<IEntityStateCondition>(conditionsLength);
			for (int i = 0; i < conditionsLength; i++)
			{
				_ConditionsCache.Add(IEntityStateCondition.Create(Instance.Conditions(i)));
			}
			return _ConditionsCache;
		}
	}

	public static IQuestFailedConditionEntityState Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestFailedConditionEntityState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestFailedConditionEntityState
		{
			Instance = instance.Value
		};
	}
}

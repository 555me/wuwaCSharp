using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestFailedConditionEntityDeath
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestFailedConditionEntityDeath Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public static IQuestFailedConditionEntityDeath Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestFailedConditionEntityDeath? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestFailedConditionEntityDeath
		{
			Instance = instance.Value
		};
	}
}

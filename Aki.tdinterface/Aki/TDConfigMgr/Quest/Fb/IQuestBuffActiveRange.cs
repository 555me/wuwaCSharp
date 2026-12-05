using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestBuffActiveRange
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestBuffActiveRange Instance;

	private IQuestBuffActiveCenterRange? _QuestBuffActiveCenterRangeCache;

	private bool _QuestBuffActiveCenterRangeInited;

	private List<int>? _QuestBuffActiveRangeEntitiesCache;

	private bool _QuestBuffActiveRangeEntitiesInited;

	private List<int>? _QuestBuffActiveRangeAreaIdsCache;

	private bool _QuestBuffActiveRangeAreaIdsInited;

	public virtual IQuestBuffActiveCenterRange? QuestBuffActiveCenterRange
	{
		get
		{
			if (_QuestBuffActiveCenterRangeInited)
			{
				return _QuestBuffActiveCenterRangeCache;
			}
			_QuestBuffActiveCenterRangeInited = true;
			_QuestBuffActiveCenterRangeCache = IQuestBuffActiveCenterRange.Create(Instance.QuestBuffActiveCenterRange);
			return _QuestBuffActiveCenterRangeCache;
		}
	}

	public virtual List<int>? QuestBuffActiveRangeEntities
	{
		get
		{
			if (_QuestBuffActiveRangeEntitiesInited)
			{
				return _QuestBuffActiveRangeEntitiesCache;
			}
			_QuestBuffActiveRangeEntitiesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int questBuffActiveRangeEntitiesLength = Instance.QuestBuffActiveRangeEntitiesLength;
			_QuestBuffActiveRangeEntitiesCache = new List<int>(questBuffActiveRangeEntitiesLength);
			for (int i = 0; i < questBuffActiveRangeEntitiesLength; i++)
			{
				_QuestBuffActiveRangeEntitiesCache.Add(Instance.QuestBuffActiveRangeEntities(i));
			}
			return _QuestBuffActiveRangeEntitiesCache;
		}
	}

	public virtual List<int>? QuestBuffActiveRangeAreaIds
	{
		get
		{
			if (_QuestBuffActiveRangeAreaIdsInited)
			{
				return _QuestBuffActiveRangeAreaIdsCache;
			}
			_QuestBuffActiveRangeAreaIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int questBuffActiveRangeAreaIdsLength = Instance.QuestBuffActiveRangeAreaIdsLength;
			_QuestBuffActiveRangeAreaIdsCache = new List<int>(questBuffActiveRangeAreaIdsLength);
			for (int i = 0; i < questBuffActiveRangeAreaIdsLength; i++)
			{
				_QuestBuffActiveRangeAreaIdsCache.Add(Instance.QuestBuffActiveRangeAreaIds(i));
			}
			return _QuestBuffActiveRangeAreaIdsCache;
		}
	}

	public static IQuestBuffActiveRange Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestBuffActiveRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestBuffActiveRange
		{
			Instance = instance.Value
		};
	}
}

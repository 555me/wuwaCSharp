using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAreaQuestTracking
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAreaQuestTracking Instance;

	private List<int> _AreaIdsCache;

	private bool _AreaIdsInited;

	public virtual int QuestId => Instance.QuestId;

	public virtual int NodeId => Instance.NodeId;

	public virtual List<int> AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public static IAreaQuestTracking Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAreaQuestTracking? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAreaQuestTracking
		{
			Instance = instance.Value
		};
	}
}

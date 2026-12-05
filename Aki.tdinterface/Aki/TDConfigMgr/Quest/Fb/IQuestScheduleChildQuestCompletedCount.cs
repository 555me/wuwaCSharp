using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleChildQuestCompletedCount : IQuestScheduleType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleChildQuestCompletedCount Instance;

	private List<int> _AssociatedChildQuestIdsCache;

	private bool _AssociatedChildQuestIdsInited;

	public override EQuestScheduleType Type => (EQuestScheduleType)Instance.Type;

	public virtual List<int> AssociatedChildQuestIds
	{
		get
		{
			if (_AssociatedChildQuestIdsInited)
			{
				return _AssociatedChildQuestIdsCache;
			}
			_AssociatedChildQuestIdsInited = true;
			int associatedChildQuestIdsLength = Instance.AssociatedChildQuestIdsLength;
			_AssociatedChildQuestIdsCache = new List<int>(associatedChildQuestIdsLength);
			for (int i = 0; i < associatedChildQuestIdsLength; i++)
			{
				_AssociatedChildQuestIdsCache.Add(Instance.AssociatedChildQuestIds(i));
			}
			return _AssociatedChildQuestIdsCache;
		}
	}

	public static IQuestScheduleChildQuestCompletedCount Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleChildQuestCompletedCount? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleChildQuestCompletedCount
		{
			Instance = instance.Value
		};
	}
}

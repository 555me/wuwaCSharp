using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallEntityConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntityConfig Instance;

	private List<IRecallEntityGroup> _EntityGroupsCache;

	private bool _EntityGroupsInited;

	private List<IRecallEntry> _RecallsCache;

	private bool _RecallsInited;

	public virtual List<IRecallEntityGroup> EntityGroups
	{
		get
		{
			if (_EntityGroupsInited)
			{
				return _EntityGroupsCache;
			}
			_EntityGroupsInited = true;
			int entityGroupsLength = Instance.EntityGroupsLength;
			_EntityGroupsCache = new List<IRecallEntityGroup>(entityGroupsLength);
			for (int i = 0; i < entityGroupsLength; i++)
			{
				_EntityGroupsCache.Add(IRecallEntityGroup.Create(Instance.EntityGroups(i)));
			}
			return _EntityGroupsCache;
		}
	}

	public virtual List<IRecallEntry> Recalls
	{
		get
		{
			if (_RecallsInited)
			{
				return _RecallsCache;
			}
			_RecallsInited = true;
			int recallsLength = Instance.RecallsLength;
			_RecallsCache = new List<IRecallEntry>(recallsLength);
			for (int i = 0; i < recallsLength; i++)
			{
				_RecallsCache.Add(IRecallEntry.Create(Instance.Recalls(i)));
			}
			return _RecallsCache;
		}
	}

	public static IRecallEntityConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntityConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallEntityConfig
		{
			Instance = instance.Value
		};
	}
}

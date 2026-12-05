using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestRecallConfig : IRecallConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestRecallConfig Instance;

	private List<IRecallEntityList> _RecallEntityListCache;

	private bool _RecallEntityListInited;

	public override int RecallId => Instance.RecallId;

	public virtual List<IRecallEntityList> RecallEntityList
	{
		get
		{
			if (_RecallEntityListInited)
			{
				return _RecallEntityListCache;
			}
			_RecallEntityListInited = true;
			int recallEntityListLength = Instance.RecallEntityListLength;
			_RecallEntityListCache = new List<IRecallEntityList>(recallEntityListLength);
			for (int i = 0; i < recallEntityListLength; i++)
			{
				_RecallEntityListCache.Add(IRecallEntityList.Create(Instance.RecallEntityList(i)));
			}
			return _RecallEntityListCache;
		}
	}

	public static IQuestRecallConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestRecallConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestRecallConfig
		{
			Instance = instance.Value
		};
	}
}

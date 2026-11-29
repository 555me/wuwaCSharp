using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILevelPlayRecallConfig : IRecallConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayRecallConfig Instance;

	private List<int> _RecallEntityListCache;

	private bool _RecallEntityListInited;

	public override int RecallId => Instance.RecallId;

	public virtual List<int> RecallEntityList
	{
		get
		{
			if (_RecallEntityListInited)
			{
				return _RecallEntityListCache;
			}
			_RecallEntityListInited = true;
			int recallEntityListLength = Instance.RecallEntityListLength;
			_RecallEntityListCache = new List<int>(recallEntityListLength);
			for (int i = 0; i < recallEntityListLength; i++)
			{
				_RecallEntityListCache.Add(Instance.RecallEntityList(i));
			}
			return _RecallEntityListCache;
		}
	}

	public static ILevelPlayRecallConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILevelPlayRecallConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILevelPlayRecallConfig
		{
			Instance = instance.Value
		};
	}
}

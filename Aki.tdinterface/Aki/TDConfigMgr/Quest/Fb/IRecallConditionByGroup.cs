using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallConditionByGroup : IRecallConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionByGroup Instance;

	private List<int> _GroupIdsCache;

	private bool _GroupIdsInited;

	public override ERecallConditionType Type => (ERecallConditionType)Instance.Type;

	public override ERecallOperation Operation => (ERecallOperation)Instance.Operation;

	public virtual List<int> GroupIds
	{
		get
		{
			if (_GroupIdsInited)
			{
				return _GroupIdsCache;
			}
			_GroupIdsInited = true;
			int groupIdsLength = Instance.GroupIdsLength;
			_GroupIdsCache = new List<int>(groupIdsLength);
			for (int i = 0; i < groupIdsLength; i++)
			{
				_GroupIdsCache.Add(Instance.GroupIds(i));
			}
			return _GroupIdsCache;
		}
	}

	public static IRecallConditionByGroup Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallConditionByGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallConditionByGroup
		{
			Instance = instance.Value
		};
	}
}

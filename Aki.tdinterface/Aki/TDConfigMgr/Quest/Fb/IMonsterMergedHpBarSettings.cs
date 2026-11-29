using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IMonsterMergedHpBarSettings
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IMonsterMergedHpBarSettings Instance;

	private List<long>? _DisplayBuffIdsCache;

	private bool _DisplayBuffIdsInited;

	public virtual List<long>? DisplayBuffIds
	{
		get
		{
			if (_DisplayBuffIdsInited)
			{
				return _DisplayBuffIdsCache;
			}
			_DisplayBuffIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int displayBuffIdsLength = Instance.DisplayBuffIdsLength;
			_DisplayBuffIdsCache = new List<long>(displayBuffIdsLength);
			for (int i = 0; i < displayBuffIdsLength; i++)
			{
				_DisplayBuffIdsCache.Add(Instance.DisplayBuffIds(i));
			}
			return _DisplayBuffIdsCache;
		}
	}

	public static IMonsterMergedHpBarSettings Create(Aki.UniverseEditor.Interface.Fbs.Quest.IMonsterMergedHpBarSettings? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMonsterMergedHpBarSettings
		{
			Instance = instance.Value
		};
	}
}

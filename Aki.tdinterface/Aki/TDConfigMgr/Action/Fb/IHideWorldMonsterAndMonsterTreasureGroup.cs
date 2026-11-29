using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideWorldMonsterAndMonsterTreasureGroup : IHideGroupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldMonsterAndMonsterTreasureGroup Instance;

	private List<int> _HideRangeEntitiesCache;

	private bool _HideRangeEntitiesInited;

	public override EHideType Type => (EHideType)Instance.Type;

	public virtual List<int> HideRangeEntities
	{
		get
		{
			if (_HideRangeEntitiesInited)
			{
				return _HideRangeEntitiesCache;
			}
			_HideRangeEntitiesInited = true;
			int hideRangeEntitiesLength = Instance.HideRangeEntitiesLength;
			_HideRangeEntitiesCache = new List<int>(hideRangeEntitiesLength);
			for (int i = 0; i < hideRangeEntitiesLength; i++)
			{
				_HideRangeEntitiesCache.Add(Instance.HideRangeEntities(i));
			}
			return _HideRangeEntitiesCache;
		}
	}

	public static IHideWorldMonsterAndMonsterTreasureGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldMonsterAndMonsterTreasureGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideWorldMonsterAndMonsterTreasureGroup
		{
			Instance = instance.Value
		};
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideResurrectionConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideResurrectionConfig Instance;

	private List<int>? _RangeEntitiesCache;

	private bool _RangeEntitiesInited;

	public virtual List<int>? RangeEntities
	{
		get
		{
			if (_RangeEntitiesInited)
			{
				return _RangeEntitiesCache;
			}
			_RangeEntitiesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int rangeEntitiesLength = Instance.RangeEntitiesLength;
			_RangeEntitiesCache = new List<int>(rangeEntitiesLength);
			for (int i = 0; i < rangeEntitiesLength; i++)
			{
				_RangeEntitiesCache.Add(Instance.RangeEntities(i));
			}
			return _RangeEntitiesCache;
		}
	}

	public static IDarkTideResurrectionConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideResurrectionConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideResurrectionConfig
		{
			Instance = instance.Value
		};
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFlowerPollutionSplineConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFlowerPollutionSplineConfig Instance;

	private List<int> _SplineEntityIdsCache;

	private bool _SplineEntityIdsInited;

	public virtual List<int> SplineEntityIds
	{
		get
		{
			if (_SplineEntityIdsInited)
			{
				return _SplineEntityIdsCache;
			}
			_SplineEntityIdsInited = true;
			int splineEntityIdsLength = Instance.SplineEntityIdsLength;
			_SplineEntityIdsCache = new List<int>(splineEntityIdsLength);
			for (int i = 0; i < splineEntityIdsLength; i++)
			{
				_SplineEntityIdsCache.Add(Instance.SplineEntityIds(i));
			}
			return _SplineEntityIdsCache;
		}
	}

	public static IFlowerPollutionSplineConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IFlowerPollutionSplineConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowerPollutionSplineConfig
		{
			Instance = instance.Value
		};
	}
}

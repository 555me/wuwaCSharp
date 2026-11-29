using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFlowerPollutionPointLightConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFlowerPollutionPointLightConfig Instance;

	private List<int> _PointLightEntityIdsCache;

	private bool _PointLightEntityIdsInited;

	private List<IPointLightOperations> _PointLightConfigCache;

	private bool _PointLightConfigInited;

	public virtual List<int> PointLightEntityIds
	{
		get
		{
			if (_PointLightEntityIdsInited)
			{
				return _PointLightEntityIdsCache;
			}
			_PointLightEntityIdsInited = true;
			int pointLightEntityIdsLength = Instance.PointLightEntityIdsLength;
			_PointLightEntityIdsCache = new List<int>(pointLightEntityIdsLength);
			for (int i = 0; i < pointLightEntityIdsLength; i++)
			{
				_PointLightEntityIdsCache.Add(Instance.PointLightEntityIds(i));
			}
			return _PointLightEntityIdsCache;
		}
	}

	public virtual List<IPointLightOperations> PointLightConfig
	{
		get
		{
			if (_PointLightConfigInited)
			{
				return _PointLightConfigCache;
			}
			_PointLightConfigInited = true;
			int pointLightConfigLength = Instance.PointLightConfigLength;
			_PointLightConfigCache = new List<IPointLightOperations>(pointLightConfigLength);
			for (int i = 0; i < pointLightConfigLength; i++)
			{
				_PointLightConfigCache.Add(IPointLightOperations.Create(Instance.PointLightConfig(i)));
			}
			return _PointLightConfigCache;
		}
	}

	public static IFlowerPollutionPointLightConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IFlowerPollutionPointLightConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowerPollutionPointLightConfig
		{
			Instance = instance.Value
		};
	}
}

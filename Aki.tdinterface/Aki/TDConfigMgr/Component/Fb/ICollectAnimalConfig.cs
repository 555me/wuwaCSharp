using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICollectAnimalConfig : ISpecialAnimalTypeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICollectAnimalConfig Instance;

	private List<ICollectAnimalPartsConfig> _PartsMapCache;

	private bool _PartsMapInited;

	public override ESpecialAnimalType Type => (ESpecialAnimalType)Instance.Type;

	public virtual List<ICollectAnimalPartsConfig> PartsMap
	{
		get
		{
			if (_PartsMapInited)
			{
				return _PartsMapCache;
			}
			_PartsMapInited = true;
			int partsMapLength = Instance.PartsMapLength;
			_PartsMapCache = new List<ICollectAnimalPartsConfig>(partsMapLength);
			for (int i = 0; i < partsMapLength; i++)
			{
				_PartsMapCache.Add(ICollectAnimalPartsConfig.Create(Instance.PartsMap(i)));
			}
			return _PartsMapCache;
		}
	}

	public static ICollectAnimalConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ICollectAnimalConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICollectAnimalConfig
		{
			Instance = instance.Value
		};
	}
}

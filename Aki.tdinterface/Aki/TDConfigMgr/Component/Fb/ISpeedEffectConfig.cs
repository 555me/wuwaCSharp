using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpeedEffectConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpeedEffectConfig Instance;

	private List<long> _GameplayCueIdsCache;

	private bool _GameplayCueIdsInited;

	public virtual float MinVehicleSpeed => Instance.MinVehicleSpeed;

	public virtual float MaxVehicleSpeed => Instance.MaxVehicleSpeed;

	public virtual List<long> GameplayCueIds
	{
		get
		{
			if (_GameplayCueIdsInited)
			{
				return _GameplayCueIdsCache;
			}
			_GameplayCueIdsInited = true;
			int gameplayCueIdsLength = Instance.GameplayCueIdsLength;
			_GameplayCueIdsCache = new List<long>(gameplayCueIdsLength);
			for (int i = 0; i < gameplayCueIdsLength; i++)
			{
				_GameplayCueIdsCache.Add(Instance.GameplayCueIds(i));
			}
			return _GameplayCueIdsCache;
		}
	}

	public static ISpeedEffectConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpeedEffectConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpeedEffectConfig
		{
			Instance = instance.Value
		};
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMovementPerformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMovementPerformConfig Instance;

	private List<IVehicleMontagePlayConfig> _VehicleMontagePlayConfigsCache;

	private bool _VehicleMontagePlayConfigsInited;

	private List<ISpeedEffectConfig>? _PlayerSpeedEffectConfigsCache;

	private bool _PlayerSpeedEffectConfigsInited;

	public virtual List<IVehicleMontagePlayConfig> VehicleMontagePlayConfigs
	{
		get
		{
			if (_VehicleMontagePlayConfigsInited)
			{
				return _VehicleMontagePlayConfigsCache;
			}
			_VehicleMontagePlayConfigsInited = true;
			int vehicleMontagePlayConfigsLength = Instance.VehicleMontagePlayConfigsLength;
			_VehicleMontagePlayConfigsCache = new List<IVehicleMontagePlayConfig>(vehicleMontagePlayConfigsLength);
			for (int i = 0; i < vehicleMontagePlayConfigsLength; i++)
			{
				_VehicleMontagePlayConfigsCache.Add(IVehicleMontagePlayConfig.Create(Instance.VehicleMontagePlayConfigs(i)));
			}
			return _VehicleMontagePlayConfigsCache;
		}
	}

	public virtual List<ISpeedEffectConfig>? PlayerSpeedEffectConfigs
	{
		get
		{
			if (_PlayerSpeedEffectConfigsInited)
			{
				return _PlayerSpeedEffectConfigsCache;
			}
			_PlayerSpeedEffectConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int playerSpeedEffectConfigsLength = Instance.PlayerSpeedEffectConfigsLength;
			_PlayerSpeedEffectConfigsCache = new List<ISpeedEffectConfig>(playerSpeedEffectConfigsLength);
			for (int i = 0; i < playerSpeedEffectConfigsLength; i++)
			{
				_PlayerSpeedEffectConfigsCache.Add(ISpeedEffectConfig.Create(Instance.PlayerSpeedEffectConfigs(i)));
			}
			return _PlayerSpeedEffectConfigsCache;
		}
	}

	public static IMovementPerformConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMovementPerformConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovementPerformConfig
		{
			Instance = instance.Value
		};
	}
}

using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMovementPerformConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMovementPerformConfig? FbInstance;

	protected IMovementPerformConfig_SetValue? PocoInterface;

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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IVehicleMontagePlayConfig> vehicleMontagePlayConfigs = FbInstance.VehicleMontagePlayConfigs;
				if (vehicleMontagePlayConfigs != null)
				{
					_VehicleMontagePlayConfigsCache = new List<IVehicleMontagePlayConfig>(vehicleMontagePlayConfigs.Count);
					for (int i = 0; i < vehicleMontagePlayConfigs.Count; i++)
					{
						_VehicleMontagePlayConfigsCache.Add(IVehicleMontagePlayConfig.Create(vehicleMontagePlayConfigs[i]));
					}
				}
			}
			else
			{
				_VehicleMontagePlayConfigsCache = PocoInterface?.VehicleMontagePlayConfigs;
			}
			return _VehicleMontagePlayConfigsCache;
		}
		set
		{
			GetOrCreatePoco().VehicleMontagePlayConfigs = value;
			_VehicleMontagePlayConfigsInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISpeedEffectConfig> playerSpeedEffectConfigs = FbInstance.PlayerSpeedEffectConfigs;
				if (playerSpeedEffectConfigs != null)
				{
					_PlayerSpeedEffectConfigsCache = new List<ISpeedEffectConfig>(playerSpeedEffectConfigs.Count);
					for (int i = 0; i < playerSpeedEffectConfigs.Count; i++)
					{
						_PlayerSpeedEffectConfigsCache.Add(ISpeedEffectConfig.Create(playerSpeedEffectConfigs[i]));
					}
				}
			}
			else
			{
				_PlayerSpeedEffectConfigsCache = PocoInterface?.PlayerSpeedEffectConfigs;
			}
			return _PlayerSpeedEffectConfigsCache;
		}
		set
		{
			GetOrCreatePoco().PlayerSpeedEffectConfigs = value;
			_PlayerSpeedEffectConfigsInited = false;
		}
	}

	private IMovementPerformConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovementPerformConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovementPerformConfig_SetValue());
	}

	public static IMovementPerformConfig Create(Aki.TDConfigMgr.Component.Fb.IMovementPerformConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovementPerformConfig
		{
			FbInstance = instance
		};
	}

	public static IMovementPerformConfig CreateFromSetValue(IMovementPerformConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovementPerformConfig
		{
			PocoInterface = value
		};
	}

	public IMovementPerformConfig_SetValue ToSetValue()
	{
		return new IMovementPerformConfig_SetValue
		{
			VehicleMontagePlayConfigs = VehicleMontagePlayConfigs,
			PlayerSpeedEffectConfigs = PlayerSpeedEffectConfigs
		};
	}
}

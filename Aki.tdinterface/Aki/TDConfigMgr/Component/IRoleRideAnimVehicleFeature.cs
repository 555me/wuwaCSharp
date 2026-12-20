using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRoleRideAnimVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.IRoleRideAnimVehicleFeature? FbInstance;

	protected new IRoleRideAnimVehicleFeature_SetValue? PocoInterface;

	private List<IVehicleRoleRideAnimConfig> _RideAnimConfigsCache;

	private bool _RideAnimConfigsInited;

	public override EVehicleFeatureFlag Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVehicleFeatureFlag)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<IVehicleRoleRideAnimConfig> RideAnimConfigs
	{
		get
		{
			if (_RideAnimConfigsInited)
			{
				return _RideAnimConfigsCache;
			}
			_RideAnimConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IVehicleRoleRideAnimConfig> rideAnimConfigs = FbInstance.RideAnimConfigs;
				if (rideAnimConfigs != null)
				{
					_RideAnimConfigsCache = new List<IVehicleRoleRideAnimConfig>(rideAnimConfigs.Count);
					for (int i = 0; i < rideAnimConfigs.Count; i++)
					{
						_RideAnimConfigsCache.Add(IVehicleRoleRideAnimConfig.Create(rideAnimConfigs[i]));
					}
				}
			}
			else
			{
				_RideAnimConfigsCache = PocoInterface?.RideAnimConfigs;
			}
			return _RideAnimConfigsCache;
		}
		set
		{
			GetOrCreatePoco().RideAnimConfigs = value;
			_RideAnimConfigsInited = false;
		}
	}

	private IRoleRideAnimVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IRoleRideAnimVehicleFeature_SetValue());
	}

	public static IRoleRideAnimVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IRoleRideAnimVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleRideAnimVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IRoleRideAnimVehicleFeature CreateFromSetValue(IRoleRideAnimVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleRideAnimVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new IRoleRideAnimVehicleFeature_SetValue ToSetValue()
	{
		return new IRoleRideAnimVehicleFeature_SetValue
		{
			Type = Type,
			RideAnimConfigs = RideAnimConfigs
		};
	}
}

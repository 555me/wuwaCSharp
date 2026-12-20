using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRoleRideAnimVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRoleRideAnimVehicleFeature Instance;

	private List<IVehicleRoleRideAnimConfig> _RideAnimConfigsCache;

	private bool _RideAnimConfigsInited;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public virtual List<IVehicleRoleRideAnimConfig> RideAnimConfigs
	{
		get
		{
			if (_RideAnimConfigsInited)
			{
				return _RideAnimConfigsCache;
			}
			_RideAnimConfigsInited = true;
			int rideAnimConfigsLength = Instance.RideAnimConfigsLength;
			_RideAnimConfigsCache = new List<IVehicleRoleRideAnimConfig>(rideAnimConfigsLength);
			for (int i = 0; i < rideAnimConfigsLength; i++)
			{
				_RideAnimConfigsCache.Add(IVehicleRoleRideAnimConfig.Create(Instance.RideAnimConfigs(i)));
			}
			return _RideAnimConfigsCache;
		}
	}

	public static IRoleRideAnimVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IRoleRideAnimVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoleRideAnimVehicleFeature
		{
			Instance = instance.Value
		};
	}
}

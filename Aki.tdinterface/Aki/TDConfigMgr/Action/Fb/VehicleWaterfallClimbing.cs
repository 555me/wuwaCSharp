using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehicleWaterfallClimbing : ActionParams
{
	private IVehicleWaterfallClimbing Instance;

	private IVehicleWaterfallClimbGravityConfig? _ChangeGravityCache;

	private bool _ChangeGravityInited;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual IVehicleWaterfallClimbGravityConfig? ChangeGravity
	{
		get
		{
			if (_ChangeGravityInited)
			{
				return _ChangeGravityCache;
			}
			_ChangeGravityInited = true;
			_ChangeGravityCache = IVehicleWaterfallClimbGravityConfig.Create(Instance.ChangeGravity);
			return _ChangeGravityCache;
		}
	}

	public static VehicleWaterfallClimbing Create(IVehicleWaterfallClimbing? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehicleWaterfallClimbing
		{
			Instance = instance.Value
		};
	}
}

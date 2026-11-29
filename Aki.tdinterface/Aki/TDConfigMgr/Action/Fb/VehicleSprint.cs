using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehicleSprint : ActionParams
{
	private IVehicleSprint Instance;

	private Aki.TDConfigMgr.Action.ITargetVehicle _TargetVehicleCache;

	private bool _TargetVehicleInited;

	public virtual Aki.TDConfigMgr.Action.ITargetVehicle TargetVehicle
	{
		get
		{
			if (_TargetVehicleInited)
			{
				return _TargetVehicleCache;
			}
			_TargetVehicleInited = true;
			_TargetVehicleCache = ActionReadHelper.ReadVehicleSprint_TargetVehicle(Instance);
			return _TargetVehicleCache;
		}
	}

	public static VehicleSprint Create(IVehicleSprint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehicleSprint
		{
			Instance = instance.Value
		};
	}
}

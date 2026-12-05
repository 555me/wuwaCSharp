using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehicleMoveWithPathLine : ActionParams
{
	private IVehicleMoveWithPathLine Instance;

	private Aki.TDConfigMgr.Action.ITargetVehicle _TargetVehicleCache;

	private bool _TargetVehicleInited;

	private Aki.TDConfigMgr.Action.IVehicleControlType _ControlTypeCache;

	private bool _ControlTypeInited;

	public virtual Aki.TDConfigMgr.Action.ITargetVehicle TargetVehicle
	{
		get
		{
			if (_TargetVehicleInited)
			{
				return _TargetVehicleCache;
			}
			_TargetVehicleInited = true;
			_TargetVehicleCache = ActionReadHelper.ReadVehicleMoveWithPathLine_TargetVehicle(Instance);
			return _TargetVehicleCache;
		}
	}

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual Aki.TDConfigMgr.Action.IVehicleControlType ControlType
	{
		get
		{
			if (_ControlTypeInited)
			{
				return _ControlTypeCache;
			}
			_ControlTypeInited = true;
			_ControlTypeCache = ActionReadHelper.ReadVehicleMoveWithPathLine_ControlType(Instance);
			return _ControlTypeCache;
		}
	}

	public static VehicleMoveWithPathLine Create(IVehicleMoveWithPathLine? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehicleMoveWithPathLine
		{
			Instance = instance.Value
		};
	}
}

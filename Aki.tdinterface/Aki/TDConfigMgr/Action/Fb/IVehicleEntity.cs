using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleEntity : ITargetEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEntity Instance;

	private Aki.TDConfigMgr.Action.ITargetVehicle _VehicleCache;

	private bool _VehicleInited;

	public override ETargetEntityType Type => (ETargetEntityType)Instance.Type;

	public virtual Aki.TDConfigMgr.Action.ITargetVehicle Vehicle
	{
		get
		{
			if (_VehicleInited)
			{
				return _VehicleCache;
			}
			_VehicleInited = true;
			_VehicleCache = ActionReadHelper.ReadIVehicleEntity_Vehicle(Instance);
			return _VehicleCache;
		}
	}

	public static IVehicleEntity Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEntity? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleEntity
		{
			Instance = instance.Value
		};
	}
}

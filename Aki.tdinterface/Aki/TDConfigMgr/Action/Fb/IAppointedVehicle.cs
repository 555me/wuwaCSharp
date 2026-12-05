using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAppointedVehicle : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAppointedVehicle Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public virtual int VehicleId => Instance.VehicleId;

	public static IAppointedVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.IAppointedVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAppointedVehicle
		{
			Instance = instance.Value
		};
	}
}

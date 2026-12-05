namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAppointedVehicleT
{
	public ETargetVehicle Type { get; set; }

	public int VehicleId { get; set; }

	public IAppointedVehicleT()
	{
		Type = ETargetVehicle.Current;
		VehicleId = 0;
	}
}

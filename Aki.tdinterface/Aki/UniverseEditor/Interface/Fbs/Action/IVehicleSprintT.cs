namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleSprintT
{
	public TTargetVehicleUnion TargetVehicle { get; set; }

	public IVehicleSprintT()
	{
		TargetVehicle = null;
	}
}

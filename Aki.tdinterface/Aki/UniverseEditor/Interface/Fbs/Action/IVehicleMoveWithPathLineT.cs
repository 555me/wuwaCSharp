namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleMoveWithPathLineT
{
	public TTargetVehicleUnion TargetVehicle { get; set; }

	public int SplineEntityId { get; set; }

	public TVehicleControlTypeUnion ControlType { get; set; }

	public IVehicleMoveWithPathLineT()
	{
		TargetVehicle = null;
		SplineEntityId = 0;
		ControlType = null;
	}
}

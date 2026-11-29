namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleNewSplineStopTargetT
{
	public ENewSplineMoveTargetType Type { get; set; }

	public TTargetVehicleUnion TargetVehicle { get; set; }

	public IVehicleNewSplineStopTargetT()
	{
		Type = ENewSplineMoveTargetType.Player;
		TargetVehicle = null;
	}
}

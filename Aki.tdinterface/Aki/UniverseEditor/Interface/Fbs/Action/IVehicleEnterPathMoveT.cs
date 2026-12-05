namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleEnterPathMoveT
{
	public EVehicleControlType Type { get; set; }

	public IVehicleCruisingParamsT ControlParams { get; set; }

	public TSplineMovePatternUnion Pattern { get; set; }

	public IVehicleEnterPathMoveT()
	{
		Type = EVehicleControlType.EnterPathMoving;
		ControlParams = null;
		Pattern = null;
	}
}

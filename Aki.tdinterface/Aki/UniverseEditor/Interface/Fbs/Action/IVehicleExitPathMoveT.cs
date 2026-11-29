namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleExitPathMoveT
{
	public EVehicleControlType Type { get; set; }

	public TCloseSplineMovePatternUnion Pattern { get; set; }

	public IVehicleExitPathMoveT()
	{
		Type = EVehicleControlType.EnterPathMoving;
		Pattern = null;
	}
}

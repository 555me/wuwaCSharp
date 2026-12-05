namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcFloorSplineT
{
	public int SplineEntityId { get; set; }

	public int Floor { get; set; }

	public IPasserbyNpcMoveStateT MoveState { get; set; }

	public IPasserbyNpcFloorSplineT()
	{
		SplineEntityId = 0;
		Floor = 0;
		MoveState = null;
	}
}

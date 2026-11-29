namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSplineT
{
	public int SplineEntityId { get; set; }

	public int SpawnWeight { get; set; }

	public bool IsLoop { get; set; }

	public IPasserbyNpcMoveStateT MoveState { get; set; }

	public bool IsIkEnabled { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcSplineT()
	{
		SplineEntityId = 0;
		SpawnWeight = 0;
		IsLoop = false;
		MoveState = null;
		IsIkEnabled = false;
		NullMask = 0;
	}
}

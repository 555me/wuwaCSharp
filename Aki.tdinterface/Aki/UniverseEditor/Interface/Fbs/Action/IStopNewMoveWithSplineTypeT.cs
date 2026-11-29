namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineTypeT
{
	public EStopNewMoveWithSplineType Type { get; set; }

	public IStopNewMoveWithSplineTypeT()
	{
		Type = EStopNewMoveWithSplineType.StopAtCurrentPos;
	}
}

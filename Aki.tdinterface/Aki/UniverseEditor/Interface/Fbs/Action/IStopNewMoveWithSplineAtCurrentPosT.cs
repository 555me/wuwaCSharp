namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineAtCurrentPosT
{
	public EStopNewMoveWithSplineType Type { get; set; }

	public IStopNewMoveWithSplineAtCurrentPosT()
	{
		Type = EStopNewMoveWithSplineType.StopAtCurrentPos;
	}
}

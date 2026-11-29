namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineAtStartPointT
{
	public EStopNewMoveWithSplineType Type { get; set; }

	public IStopNewMoveWithSplineAtStartPointT()
	{
		Type = EStopNewMoveWithSplineType.StopAtCurrentPos;
	}
}

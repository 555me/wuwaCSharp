namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineAtEndPointT
{
	public EStopNewMoveWithSplineType Type { get; set; }

	public IStopNewMoveWithSplineAtEndPointT()
	{
		Type = EStopNewMoveWithSplineType.StopAtCurrentPos;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopNewMoveWithSplineAtTargetPointT
{
	public EStopNewMoveWithSplineType Type { get; set; }

	public int PointId { get; set; }

	public IStopNewMoveWithSplineAtTargetPointT()
	{
		Type = EStopNewMoveWithSplineType.StopAtCurrentPos;
		PointId = 0;
	}
}

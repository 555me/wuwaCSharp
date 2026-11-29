namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineWayPointT
{
	public int Spline { get; set; }

	public int PointId { get; set; }

	public ISplineWayPointT()
	{
		Spline = 0;
		PointId = 0;
	}
}

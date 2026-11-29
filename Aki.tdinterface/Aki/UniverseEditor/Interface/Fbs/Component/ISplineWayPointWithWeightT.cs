namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISplineWayPointWithWeightT
{
	public int Spline { get; set; }

	public int PointId { get; set; }

	public int Weight { get; set; }

	public ISplineWayPointWithWeightT()
	{
		Spline = 0;
		PointId = 0;
		Weight = 0;
	}
}

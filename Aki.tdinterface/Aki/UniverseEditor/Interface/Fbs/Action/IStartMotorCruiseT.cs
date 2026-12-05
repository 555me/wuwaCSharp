namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStartMotorCruiseT
{
	public ISplineWayPointT StartPoint { get; set; }

	public ISplineWayPointT EndPoint { get; set; }

	public bool AllowSkip { get; set; }

	public IStartMotorCruiseT()
	{
		StartPoint = null;
		EndPoint = null;
		AllowSkip = false;
	}
}

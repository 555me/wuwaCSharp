namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStartRoadNetworkNavigationT
{
	public ISceneItemRoadNetworkNavigationT Target { get; set; }

	public ISplineWayPointT Start { get; set; }

	public ISplineWayPointT End { get; set; }

	public IStartRoadNetworkNavigationT()
	{
		Target = null;
		Start = null;
		End = null;
	}
}

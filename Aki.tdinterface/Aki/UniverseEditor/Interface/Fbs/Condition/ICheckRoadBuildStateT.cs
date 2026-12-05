namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRoadBuildStateT
{
	public ECheckSystemStateType Type { get; set; }

	public int RoadId { get; set; }

	public bool IsBuilt { get; set; }

	public ICheckRoadBuildStateT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		RoadId = 0;
		IsBuilt = false;
	}
}

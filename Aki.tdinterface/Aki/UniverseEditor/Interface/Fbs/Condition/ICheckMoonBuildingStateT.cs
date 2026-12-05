namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckMoonBuildingStateT
{
	public ECheckSystemStateType Type { get; set; }

	public int BuildingId { get; set; }

	public bool IsBuilt { get; set; }

	public ICheckMoonBuildingStateT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		BuildingId = 0;
		IsBuilt = false;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckVillageInfrTreeBuildStateT
{
	public ECheckSystemStateType Type { get; set; }

	public int Id { get; set; }

	public bool IsBuilt { get; set; }

	public ICheckVillageInfrTreeBuildStateT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Id = 0;
		IsBuilt = false;
	}
}

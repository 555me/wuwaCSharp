namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckVillageInfrLevelT
{
	public ECheckSystemStateType Type { get; set; }

	public int Level { get; set; }

	public ICheckVillageInfrLevelT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Level = 0;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVillageInfrVillageLevelT
{
	public EVillageInfrBuildType Type { get; set; }

	public int Level { get; set; }

	public IVillageInfrVillageLevelT()
	{
		Type = EVillageInfrBuildType.Village;
		Level = 0;
	}
}

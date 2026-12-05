namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVillageInfrBuildOptionT
{
	public EVillageInfrBuildType Type { get; set; }

	public IVillageInfrBuildOptionT()
	{
		Type = EVillageInfrBuildType.Village;
	}
}

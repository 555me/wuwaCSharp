namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVillageInfrTreeProcessT
{
	public EVillageInfrBuildType Type { get; set; }

	public int Id { get; set; }

	public IVillageInfrTreeProcessT()
	{
		Type = EVillageInfrBuildType.Village;
		Id = 0;
	}
}

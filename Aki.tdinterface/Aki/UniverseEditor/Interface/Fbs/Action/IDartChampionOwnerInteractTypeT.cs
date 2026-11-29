namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDartChampionOwnerInteractTypeT
{
	public EDartInteractType Type { get; set; }

	public int CompetitorId { get; set; }

	public IDartChampionOwnerInteractTypeT()
	{
		Type = EDartInteractType.Machine;
		CompetitorId = 0;
	}
}

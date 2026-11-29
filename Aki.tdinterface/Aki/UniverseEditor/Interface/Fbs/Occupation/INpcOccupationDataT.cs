namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class INpcOccupationDataT
{
	public EOccupationType Type { get; set; }

	public INpcOccupationDataT()
	{
		Type = EOccupationType.Npc;
	}
}

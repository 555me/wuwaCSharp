namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IAreaOccupationDataT
{
	public EOccupationType Type { get; set; }

	public int LevelId { get; set; }

	public int IdentifyEntityId { get; set; }

	public IAreaOccupationDataT()
	{
		Type = EOccupationType.Npc;
		LevelId = 0;
		IdentifyEntityId = 0;
	}
}

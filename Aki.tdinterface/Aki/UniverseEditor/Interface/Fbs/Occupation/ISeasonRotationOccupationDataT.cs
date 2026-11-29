namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class ISeasonRotationOccupationDataT
{
	public EOccupationType Type { get; set; }

	public ISeasonRotationOccupationDataT()
	{
		Type = EOccupationType.Npc;
	}
}

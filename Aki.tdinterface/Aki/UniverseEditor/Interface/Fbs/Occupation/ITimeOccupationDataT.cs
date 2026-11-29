namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class ITimeOccupationDataT
{
	public EOccupationType Type { get; set; }

	public ITimeOccupationDataT()
	{
		Type = EOccupationType.Npc;
	}
}

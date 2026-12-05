namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IClosedSegmentOccupationDataT
{
	public EOccupationType Type { get; set; }

	public IClosedSegmentOccupationDataT()
	{
		Type = EOccupationType.Npc;
	}
}

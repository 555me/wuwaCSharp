namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IScreenResourceOccupationDataT
{
	public EOccupationType Type { get; set; }

	public IScreenResourceOccupationDataT()
	{
		Type = EOccupationType.Npc;
	}
}

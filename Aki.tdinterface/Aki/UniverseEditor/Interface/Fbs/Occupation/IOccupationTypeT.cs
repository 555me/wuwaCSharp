namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IOccupationTypeT
{
	public EOccupationType Type { get; set; }

	public IOccupationTypeT()
	{
		Type = EOccupationType.Npc;
	}
}

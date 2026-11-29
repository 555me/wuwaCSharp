namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IOccupationConfigT
{
	public string Id { get; set; }

	public EOccupationType OccupationType { get; set; }

	public string NameStringKey { get; set; }

	public string Name { get; set; }

	public TOccupationDataUnion OccupationData { get; set; }

	public IOccupationConfigT()
	{
		Id = null;
		OccupationType = EOccupationType.Npc;
		NameStringKey = null;
		Name = null;
		OccupationData = null;
	}
}

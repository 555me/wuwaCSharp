namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCsvTeleportTransitionDataT
{
	public int Id { get; set; }

	public ITeleportTransitionType_UnionUnion Data { get; set; }

	public TCsvTeleportTransitionDataT()
	{
		Id = 0;
		Data = null;
	}
}

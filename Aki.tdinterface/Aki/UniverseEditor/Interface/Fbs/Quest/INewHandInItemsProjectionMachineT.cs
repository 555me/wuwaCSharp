namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class INewHandInItemsProjectionMachineT
{
	public ENewHandInItemsType Type { get; set; }

	public int EntityId { get; set; }

	public int ItemId { get; set; }

	public INewHandInItemsProjectionMachineT()
	{
		Type = ENewHandInItemsType.ProjectionMachine;
		EntityId = 0;
		ItemId = 0;
	}
}

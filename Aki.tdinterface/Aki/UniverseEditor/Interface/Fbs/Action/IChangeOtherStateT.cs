namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeOtherStateT
{
	public int EntityId { get; set; }

	public IPlayFlowT State { get; set; }

	public IChangeOtherStateT()
	{
		EntityId = 0;
		State = null;
	}
}

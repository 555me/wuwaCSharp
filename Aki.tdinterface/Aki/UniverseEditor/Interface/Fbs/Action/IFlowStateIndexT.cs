namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowStateIndexT
{
	public string FlowListName { get; set; }

	public int FlowId { get; set; }

	public int StateId { get; set; }

	public IFlowStateIndexT()
	{
		FlowListName = null;
		FlowId = 0;
		StateId = 0;
	}
}

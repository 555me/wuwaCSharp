namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowIndexT
{
	public string FlowListName { get; set; }

	public int FlowId { get; set; }

	public IFlowIndexT()
	{
		FlowListName = null;
		FlowId = 0;
	}
}

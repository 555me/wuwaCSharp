namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayFlowT
{
	public string FlowListName { get; set; }

	public int FlowId { get; set; }

	public int StateId { get; set; }

	public string FlowGuid { get; set; }

	public IPlayFlowT()
	{
		FlowListName = null;
		FlowId = 0;
		StateId = 0;
		FlowGuid = null;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantFlowConfigT
{
	public string FlowListName { get; set; }

	public int FlowId { get; set; }

	public int StateId { get; set; }

	public IGiantFlowConfigT()
	{
		FlowListName = null;
		FlowId = 0;
		StateId = 0;
	}
}

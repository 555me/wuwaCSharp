namespace CSharpScript.Game.Module.Plot;

public class PlotFlowStateItem
{
	public int PbDataId;

	public string FlowListName;

	public int FlowId;

	public int StateId;

	public PlotFlowStateItem(int pbDataId, string flowListName, int flowId, int stateId)
	{
		PbDataId = pbDataId;
		FlowListName = flowListName;
		FlowId = flowId;
		StateId = stateId;
	}
}

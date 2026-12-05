namespace CSharpScript.Game.Module.Plot;

public class PlotFlow
{
	public string? FlowListName;

	public int? FlowId;

	public int? StateId;

	public PlotFlow(string? flowListName, int? flowId, int? stateId)
	{
		FlowListName = flowListName;
		FlowId = flowId;
		StateId = stateId;
	}
}

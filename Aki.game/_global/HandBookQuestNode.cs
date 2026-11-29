public class HandBookQuestNode
{
	public string TidText;

	public string? FlowListName;

	public int FlowId;

	public int StateId;

	public HandBookQuestNode(string tidText = "", string? flowListName = null, int flowId = 0, int stateId = 0)
	{
		TidText = tidText;
		FlowListName = flowListName;
		FlowId = flowId;
		StateId = stateId;
	}
}

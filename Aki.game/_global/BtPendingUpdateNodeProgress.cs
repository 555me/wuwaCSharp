using Aki.Protocol;

public class BtPendingUpdateNodeProgress : BehaviorTreePendingProcess
{
	public required int NodeId;

	public required ChildQuestNodeProgress? NodeInfo;
}

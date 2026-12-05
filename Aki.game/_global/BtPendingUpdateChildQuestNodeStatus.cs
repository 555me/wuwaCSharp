using Aki.Protocol;

public class BtPendingUpdateChildQuestNodeStatus : BehaviorTreePendingProcess
{
	public required int NodeId;

	public required ChildQuestNodeStatus NodeStatus;

	public required ENodeStatusUpdateReason Reason;
}

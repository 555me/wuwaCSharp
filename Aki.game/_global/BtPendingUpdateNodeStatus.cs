using Aki.Protocol;

public class BtPendingUpdateNodeStatus : BehaviorTreePendingProcess
{
	public required ENodeStatusUpdateReason Reason;

	public required int NodeId;

	public required NodeStatus NodeStatus;
}

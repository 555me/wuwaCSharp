using Aki.Protocol;

public class BtPendingDoAction : BehaviorTreePendingProcess
{
	public required GameCtxPb Context;

	public required int NodeId;

	public required int PlayerId;

	public required int SessionId;

	public required int StartIndex;

	public required int EndIndex;

	public required bool NeedFinishReq;
}

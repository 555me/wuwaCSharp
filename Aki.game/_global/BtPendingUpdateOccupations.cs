using System.Collections.Generic;
using Aki.Protocol;

public class BtPendingUpdateOccupations : BehaviorTreePendingProcess
{
	public required int SuspendNodeId;

	public required int SuspendType;

	public required IReadOnlyList<OccupationPbInfo> OccupationInfo;
}

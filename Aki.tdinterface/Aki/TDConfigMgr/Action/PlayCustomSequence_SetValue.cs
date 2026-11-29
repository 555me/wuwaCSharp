using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class PlayCustomSequence_SetValue
{
	public int CustomSeqId;

	public List<int> WhoIds;

	public bool? ResetCamera;
}

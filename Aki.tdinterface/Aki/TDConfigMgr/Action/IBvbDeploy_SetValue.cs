using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IBvbDeploy_SetValue
{
	public EBvbPlayerOperationType Type;

	public int? HandCardIndex;

	public int? BoardPosIndex;

	public List<int>? BoardPosIndexList;
}

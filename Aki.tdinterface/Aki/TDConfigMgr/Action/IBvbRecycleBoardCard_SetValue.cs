using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IBvbRecycleBoardCard_SetValue
{
	public EBvbPlayerOperationType Type;

	public int? BoardPosIndex;

	public List<int>? BoardPosIndexList;
}

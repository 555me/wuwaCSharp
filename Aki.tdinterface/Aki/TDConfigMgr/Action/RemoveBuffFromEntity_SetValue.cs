using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class RemoveBuffFromEntity_SetValue
{
	public int? EntityId;

	public List<int>? EntityIds;

	public List<long> BuffIds;
}

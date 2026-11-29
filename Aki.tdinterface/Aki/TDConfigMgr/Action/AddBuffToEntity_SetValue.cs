using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class AddBuffToEntity_SetValue
{
	public int? EntityId;

	public List<int>? EntityIds;

	public List<long> BuffIds;

	public List<long>? PersistOnOfflineBuffIds;
}

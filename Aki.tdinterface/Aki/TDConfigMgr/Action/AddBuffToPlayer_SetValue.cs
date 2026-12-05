using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class AddBuffToPlayer_SetValue
{
	public List<long> BuffIds;

	public List<long>? PersistOnDestroyBuffIds;
}

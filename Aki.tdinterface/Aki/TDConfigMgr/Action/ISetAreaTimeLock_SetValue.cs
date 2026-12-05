using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetAreaTimeLock_SetValue
{
	public ESetAreaTime Type;

	public List<int> AreaIds;

	public IFixedTime LockTime;
}

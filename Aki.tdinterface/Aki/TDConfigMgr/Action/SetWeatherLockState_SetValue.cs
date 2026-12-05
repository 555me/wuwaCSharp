using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class SetWeatherLockState_SetValue
{
	public ELockState LockState;

	public List<int>? AreaIds;
}

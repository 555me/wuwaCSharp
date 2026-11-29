using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IAllRefreshContent_SetValue
{
	public ERefreshContent Type;

	public List<int> EntityIds;

	public bool? EdEnableSyncCamp;
}

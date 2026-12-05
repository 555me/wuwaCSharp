using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class RefreshGroupComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<int> EntityIds;

	public IRefreshContent RefreshContent;

	public IRefreshRule RefreshRule;

	public IStateChangeConfig? StateChangeConfig;
}

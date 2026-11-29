using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IRefreshGroup_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int RefreshInterval;

	public bool DelayRefresh;

	public List<int> EntityIdList;

	public ICylinder IsUesCylinder;
}

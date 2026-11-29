using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class WuWaGoComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IWuWaGoEntityBase WuWaGoEntity;

	public List<int>? OpenAddClientTags;
}

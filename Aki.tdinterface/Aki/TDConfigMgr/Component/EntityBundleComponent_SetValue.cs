using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class EntityBundleComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int BundleId;

	public List<IEntityBundleChildInfo> ChildInfos;
}

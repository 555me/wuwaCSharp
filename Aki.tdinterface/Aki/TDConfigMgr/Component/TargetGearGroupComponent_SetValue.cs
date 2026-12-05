using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class TargetGearGroupComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public string Type;

	public List<ITargetGearGroupConfig> GroupConfigs;
}

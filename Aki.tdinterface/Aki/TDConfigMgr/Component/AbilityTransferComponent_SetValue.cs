using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class AbilityTransferComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<IAbilityTransferStateConfig> StateConfigs;
}

using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class TriggerUe5Component_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int MaxTriggerTimes;

	public bool IsNotLoad;

	public ITriggerActions TriggerActions;
}

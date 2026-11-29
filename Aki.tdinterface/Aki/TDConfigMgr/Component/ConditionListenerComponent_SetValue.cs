using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ConditionListenerComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<ICondtionListener> Listeners;
}

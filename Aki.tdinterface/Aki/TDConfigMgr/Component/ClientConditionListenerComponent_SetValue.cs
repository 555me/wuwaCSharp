using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ClientConditionListenerComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<IClientConditionListener> Listeners;
}

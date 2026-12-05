using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IDestroyCfg_SetValue
{
	public List<ITeleControlDestroyCondition> Conditions;

	public bool? StopPhysicAfterDestroyed;
}

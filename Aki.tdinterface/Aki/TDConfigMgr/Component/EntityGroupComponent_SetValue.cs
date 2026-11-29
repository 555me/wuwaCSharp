using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class EntityGroupComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<int> EntityIds;

	public List<IEntityStateTrigger> StateTriggers;

	public IFinishStateTrigger FinishState;

	public IFailureStateTrigger? FailureState;
}

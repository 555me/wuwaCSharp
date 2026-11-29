using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IStateChangeBehavior_SetValue
{
	public string State;

	public List<ActionInfo>? Action;

	public IDelayChangeState? DelayChangeState;

	public bool? PendingConditionAvailable;

	public List<IConditionAction>? ConditionAction;
}

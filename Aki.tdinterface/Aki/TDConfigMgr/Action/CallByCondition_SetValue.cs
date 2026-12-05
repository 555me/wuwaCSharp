using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class CallByCondition_SetValue
{
	public IConditions Conditions;

	public List<ActionInfo>? TrueActions;

	public List<ActionInfo>? FalseActions;
}

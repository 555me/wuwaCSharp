using System.Collections.Generic;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class CfgLazyConditionGroup
{
	public List<CfgLazyConditionBase> ConditionGroup = new List<CfgLazyConditionBase>();

	public string ConditionFormula = string.Empty;

	public int PayloadId;
}

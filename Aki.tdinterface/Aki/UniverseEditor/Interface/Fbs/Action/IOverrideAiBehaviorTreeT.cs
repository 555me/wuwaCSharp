using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOverrideAiBehaviorTreeT
{
	public string Key { get; set; }

	public List<int> EntityIds { get; set; }

	public int BehaviorTree { get; set; }

	public ICommonBtOverrideT CommonBtOverride { get; set; }

	public IConditionGroupT RemoveCondition { get; set; }

	public IOverrideAiBehaviorTreeT()
	{
		Key = null;
		EntityIds = null;
		BehaviorTree = 0;
		CommonBtOverride = null;
		RemoveCondition = null;
	}
}

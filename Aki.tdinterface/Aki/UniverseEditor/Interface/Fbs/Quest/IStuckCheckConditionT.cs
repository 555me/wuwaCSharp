using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IStuckCheckConditionT
{
	public List<int> RangeEntities { get; set; }

	public float TriggerInterval { get; set; }

	public int MaxTriggerTimes { get; set; }

	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IStuckCheckConditionT()
	{
		RangeEntities = null;
		TriggerInterval = 0f;
		MaxTriggerTimes = 0;
		Condition = null;
		Actions = null;
	}
}

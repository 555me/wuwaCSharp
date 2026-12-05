using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggeredConfigT
{
	public IConditionGroupT Condition { get; set; }

	public int MaxTriggerTimes { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public bool OnlineDisableTip { get; set; }

	public byte NullMask { get; set; }

	public ITriggeredConfigT()
	{
		Condition = null;
		MaxTriggerTimes = 0;
		Actions = null;
		OnlineDisableTip = false;
		NullMask = 0;
	}
}

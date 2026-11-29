using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITriggerExitConfigT
{
	public int ExtraRange { get; set; }

	public int MaxTriggerTimes { get; set; }

	public IConditionGroupT Condition { get; set; }

	public int MatchTypeCount { get; set; }

	public bool ExitByNotEnterCondition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public bool DisableExecuteActionsWhenDestroy { get; set; }

	public byte NullMask { get; set; }

	public ITriggerExitConfigT()
	{
		ExtraRange = 0;
		MaxTriggerTimes = 0;
		Condition = null;
		MatchTypeCount = 0;
		ExitByNotEnterCondition = false;
		Actions = null;
		DisableExecuteActionsWhenDestroy = false;
		NullMask = 0;
	}
}

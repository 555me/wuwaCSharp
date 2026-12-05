using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICondtionListenerT
{
	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public bool PendingConditionAvailable { get; set; }

	public List<IConditionActionT> ConditionAction { get; set; }

	public byte NullMask { get; set; }

	public ICondtionListenerT()
	{
		Condition = null;
		Actions = null;
		PendingConditionAvailable = false;
		ConditionAction = null;
		NullMask = 0;
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateChangeBehaviorT
{
	public string State { get; set; }

	public List<IActionInfoT> Action { get; set; }

	public IDelayChangeStateT DelayChangeState { get; set; }

	public bool PendingConditionAvailable { get; set; }

	public List<IConditionActionT> ConditionAction { get; set; }

	public byte NullMask { get; set; }

	public IStateChangeBehaviorT()
	{
		State = null;
		Action = null;
		DelayChangeState = null;
		PendingConditionAvailable = false;
		ConditionAction = null;
		NullMask = 0;
	}
}

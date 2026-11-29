using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IClientConditionListenerT
{
	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public string SendSelfEvent { get; set; }

	public bool OnlyTriggerWhenConditionBecomesTrue { get; set; }

	public byte NullMask { get; set; }

	public IClientConditionListenerT()
	{
		Condition = null;
		Actions = null;
		SendSelfEvent = null;
		OnlyTriggerWhenConditionBecomesTrue = false;
		NullMask = 0;
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionActionT
{
	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Action { get; set; }

	public IConditionActionT()
	{
		Condition = null;
		Action = null;
	}
}

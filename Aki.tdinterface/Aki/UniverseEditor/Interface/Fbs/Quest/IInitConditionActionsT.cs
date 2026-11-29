using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInitConditionActionsT
{
	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Action { get; set; }

	public IInitConditionActionsT()
	{
		Condition = null;
		Action = null;
	}
}

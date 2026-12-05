using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IElementalMatchActionsT
{
	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IElementalMatchActionsT()
	{
		Condition = null;
		Actions = null;
		NullMask = 0;
	}
}

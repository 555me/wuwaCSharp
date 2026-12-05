using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActionByConditionT
{
	public IConditionGroupT Condition { get; set; }

	public List<IActionInfoT> ActiveActions { get; set; }

	public IActionByConditionT()
	{
		Condition = null;
		ActiveActions = null;
	}
}

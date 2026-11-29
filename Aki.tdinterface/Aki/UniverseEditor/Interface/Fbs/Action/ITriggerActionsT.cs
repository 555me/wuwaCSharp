using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerActionsT
{
	public List<IActionInfoT> Actions { get; set; }

	public ITriggerActionsT()
	{
		Actions = null;
	}
}

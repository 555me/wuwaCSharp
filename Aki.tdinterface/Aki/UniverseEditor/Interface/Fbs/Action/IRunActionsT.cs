using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRunActionsT
{
	public List<IActionInfoT> ActionList { get; set; }

	public IRunActionsT()
	{
		ActionList = null;
	}
}

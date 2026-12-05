using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IGlobalFixActionsT
{
	public List<IActionInfoT> ActionList { get; set; }

	public IGlobalFixActionsT()
	{
		ActionList = null;
	}
}

using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IExecuteActionListT
{
	public EGmCommand Type { get; set; }

	public List<IActionInfoT> ActionList { get; set; }

	public IExecuteActionListT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		ActionList = null;
	}
}

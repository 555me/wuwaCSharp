using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformerRangeBoundaryActionTriggerT
{
	public int Range { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IPerformerRangeBoundaryActionTriggerT()
	{
		Range = 0;
		Actions = null;
	}
}

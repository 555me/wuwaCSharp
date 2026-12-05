using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICallByConditionT
{
	public IConditionsT Conditions { get; set; }

	public List<IActionInfoT> TrueActions { get; set; }

	public List<IActionInfoT> FalseActions { get; set; }

	public byte NullMask { get; set; }

	public ICallByConditionT()
	{
		Conditions = null;
		TrueActions = null;
		FalseActions = null;
		NullMask = 0;
	}
}

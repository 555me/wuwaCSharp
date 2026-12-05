using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOperationsAfterEntityGroupFailureT
{
	public bool IsResetState { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IOperationsAfterEntityGroupFailureT()
	{
		IsResetState = false;
		Actions = null;
		NullMask = 0;
	}
}

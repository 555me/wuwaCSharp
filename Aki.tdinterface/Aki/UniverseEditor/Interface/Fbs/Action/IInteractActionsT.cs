using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractActionsT
{
	public EInteractOption Type { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IInteractActionsT()
	{
		Type = EInteractOption.Flow;
		Actions = null;
	}
}

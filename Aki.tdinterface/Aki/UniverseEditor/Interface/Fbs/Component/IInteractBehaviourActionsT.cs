using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractBehaviourActionsT
{
	public ELevelAIBehaviourType Type { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IInteractBehaviourActionsT()
	{
		Type = ELevelAIBehaviourType.Spline;
		Actions = null;
	}
}

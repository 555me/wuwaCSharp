using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillEavesdropT
{
	public EExploreSkillInteractType Type { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IVectorInfoT InteractOffset { get; set; }

	public IExploreSkillEavesdropT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		Actions = null;
		InteractOffset = null;
	}
}

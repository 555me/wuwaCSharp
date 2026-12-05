using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillCustomT
{
	public EExploreSkillInteractType Type { get; set; }

	public int LockConfigId { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IVectorInfoT InteractOffset { get; set; }

	public IExploreSkillCustomT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		LockConfigId = 0;
		Actions = null;
		InteractOffset = null;
	}
}

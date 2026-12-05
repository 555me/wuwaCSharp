using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillPullGiantT
{
	public EExploreSkillInteractType Type { get; set; }

	public float PullTime { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IExploreSkillPullGiantT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		PullTime = 0f;
		Actions = null;
	}
}

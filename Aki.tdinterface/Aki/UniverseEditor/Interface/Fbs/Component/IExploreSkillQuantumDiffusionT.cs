using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillQuantumDiffusionT
{
	public EExploreSkillInteractType Type { get; set; }

	public bool NeedFollowShooter { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IExploreSkillQuantumDiffusionT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		NeedFollowShooter = false;
		Actions = null;
		NullMask = 0;
	}
}

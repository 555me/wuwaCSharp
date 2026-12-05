using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterSummonInteractPointT
{
	public EExploreSkillInteractType Type { get; set; }

	public float Range { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public IMonsterSummonInteractPointT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		Range = 0f;
		Actions = null;
		NullMask = 0;
	}
}

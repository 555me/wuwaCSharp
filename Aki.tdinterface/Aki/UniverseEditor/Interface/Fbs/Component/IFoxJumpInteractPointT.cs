using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFoxJumpInteractPointT
{
	public EExploreSkillInteractType Type { get; set; }

	public int LockConfigId { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public TFoxJumpInteractPointRelationTypeUnion PositionConfig { get; set; }

	public IFoxJumpInteractPointT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		LockConfigId = 0;
		Actions = null;
		PositionConfig = null;
	}
}

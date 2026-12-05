using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillMechascoutDragT
{
	public EExploreSkillInteractType Type { get; set; }

	public TMechascoutDragTypeUnion DragType { get; set; }

	public List<int> TriggerPointList { get; set; }

	public List<IActionInfoT> FinishedActions { get; set; }

	public byte NullMask { get; set; }

	public IExploreSkillMechascoutDragT()
	{
		Type = EExploreSkillInteractType.PullGiant;
		DragType = null;
		TriggerPointList = null;
		FinishedActions = null;
		NullMask = 0;
	}
}

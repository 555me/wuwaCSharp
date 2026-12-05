using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillMechascoutDrag_SetValue
{
	public EExploreSkillInteractType Type;

	public IMechascoutDragTypeBase DragType;

	public List<int> TriggerPointList;

	public List<ActionInfo>? FinishedActions;
}

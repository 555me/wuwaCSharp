using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhotoConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public ITakePhotoTimeConditionT TimeCondition { get; set; }

	public ITakePhotoPosConditionT PosCondition { get; set; }

	public List<IPhotoTargetT> PhotoTargets { get; set; }

	public ITakePhotoConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		TimeCondition = null;
		PosCondition = null;
		PhotoTargets = null;
	}
}

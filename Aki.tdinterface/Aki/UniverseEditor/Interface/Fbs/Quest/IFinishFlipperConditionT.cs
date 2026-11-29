using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishFlipperConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IFlipperConditionStepFightT Step { get; set; }

	public IFinishFlipperConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Step = null;
	}
}

using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishRhythmSpaceshipConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public IRhythmSpaceshipConditionStepInteractT Step { get; set; }

	public IFinishRhythmSpaceshipConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Step = null;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRhythmSpaceshipConditionStepBaseT
{
	public ERhythmSpaceshipConditionStep Type { get; set; }

	public IRhythmSpaceshipConditionStepBaseT()
	{
		Type = ERhythmSpaceshipConditionStep.Interact;
	}
}
